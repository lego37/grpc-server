'use strict';
/*
 * gf_agent.js (v2) - agent Frida dedie aux DRAPEAUX du graphe de coins.
 *
 * Cible : Simulation.dll, build 37822, base d'analyse 0x180000000.
 *   0x1354D0 relaxation A*  |  0x13CFD0 init etat  |  0x13D1C0 builder graphe
 *
 * NB : on n'utilise PAS la cle "rows" (le pilote la transforme en paires).
 * Cles emises : GFBEGIN, GFHIST_EDGES, E (aretes), N (noeuds),
 *               GFHIST_STATES, S1/S2/S3 (instants d'etats), GFDONE.
 */

var RVA = { relax: 0x1354D0, init: 0x13CFD0, builder: 0x13D1C0 };
var MAX_EDGES = 12000;
var MAX_NODES = 3000;
var SNAP_AT = [1, 100, 1000, 5000, 20000];

var relaxCalls = 0;
var expected = false;
var snapIdx = 0;

function mod(name) {
  try { var m = Process.findModuleByName(name); return m ? m.base : null; }
  catch (e) { return null; }
}
function rel(p) {
  try { var m = Process.findModuleByAddress(p); return m ? (m.name + '+0x' + p.sub(m.base).toString(16)) : String(p); }
  catch (e) { return String(p); }
}
function u8(p) { try { return p.readU8(); } catch (e) { return null; } }
function u32(p) { try { return p.readU32(); } catch (e) { return null; } }
function u64h(p) { try { return '0x' + p.readU64().toString(16); } catch (e) { return null; } }
function u64n(p) { try { return p.readU64().toNumber(); } catch (e) { return null; } }
function u32h(p) { try { return '0x' + p.readU32().toString(16); } catch (e) { return null; } }

function histAdd(h, k) { if (k === null || k === undefined) return; var s = String(k >>> 0); h[s] = (h[s] || 0) + 1; }
function histTop(h, n) { var a = []; for (var k in h) a.push([k, h[k]]); a.sort(function (x, y) { return y[1] - x[1]; }); return a.slice(0, n); }

function histAddI(h, k) { if (k === null || k === undefined) return; h[k] = (h[k] || 0) + 1; }
function histTopI(h, n) { var a = []; for (var k in h) a.push([Number(k), h[k]]); a.sort(function (x, y) { return y[1] - x[1]; }); return a.slice(0, n); }

function dumpEdges(ctx, view) {
  var vb = u64h(view), ve = u64h(view.add(8));
  if (!vb || !ve) return;
  var eb = ptr(vb), ee = ptr(ve);
  if (ee.compare(eb) <= 0) return;
  var ec = ee.sub(eb).toInt32() / 0x28;
  var flags = {};
  var E = [];
  var limit = ec < MAX_EDGES ? ec : MAX_EDGES;
  for (var i = 0; i < limit; i++) {
    var e = eb.add(i * 0x28);
    var f = u32(e.add(0x20));
    histAdd(flags, f);
    E.push([u32(e), u32(e.add(4)), u64h(e.add(8)), u64h(e.add(0x10)), u64h(e.add(0x18)), f, u8(e.add(0x24)), u8(e.add(0x25))]);
  }
  send({ ev: 'GFHIST_EDGES', total: ec, sampled: limit, flags: histTop(flags, 40) });
  send({ ev: 'E', n: limit, cols: 'src,dst,cost,thr,val,flags,f24,f25', E: E });
}

function dumpNodes(ctx) {
  var slot = u64h(ctx.add(0x18));      // param_1[3] = pointeur vers le pointeur du tableau
  var nb = slot ? u64h(ptr(slot)) : null; // base reelle du tableau de noeuds
  if (!nb) { send({ ev: 'GFERR', step: 'nodes', msg: 'no node array' }); return; }
  var p = ptr(nb);
  var N = [];
  for (var i = 0; i < MAX_NODES; i++) {
    var n = p.add(i * 0x30);
    var x = u64h(n), y = u64h(n.add(8));
    if (x === null || y === null) break;
    N.push([x, y, u64h(n.add(0x10)), u64h(n.add(0x18)), u64h(n.add(0x20)), u64h(n.add(0x28))]);
    if (x === '0' && y === '0' && i > 8) { /* heuristique : on continue quand meme */ }
  }
  send({ ev: 'N', n: N.length, cols: 'x,y,n1x,n1y,n2x,n2y', N: N });
}

function dumpStates(ctx, tag) {
  var heap = u64h(ctx.add(0x28));
  if (!heap) return;
  var hp = ptr(heap);
  var sb = u64h(hp), se = u64h(hp.add(8));
  if (!sb || !se) return;
  var s0 = ptr(sb), s1 = ptr(se);
  if (s1.compare(s0) <= 0) return;
  var sc = s1.sub(s0).toInt32() / 0x28;
  var f24 = {}, f25 = {};
  var S = [];
  for (var j = 0; j < sc; j++) {
    var s = s0.add(j * 0x28);
    var a = u8(s.add(0x24)), b = u8(s.add(0x25));
    histAddI(f24, a); histAddI(f25, b);
    S.push([u32(s), u32(s.add(4)), u64h(s.add(8)), u64h(s.add(0x10)), u64h(s.add(0x18)), u32(s.add(0x20)), a, b]);
  }
  send({ ev: 'GFHIST_STATES', tag: tag, total: sc, f24: histTopI(f24, 20), f25: histTopI(f25, 20) });
  send({ ev: 'S' + tag, n: S.length, cols: 'id,parent,g,h,val,node,f24,f25', S: S });
}

function onRelax(args) {
  relaxCalls++;
  try {
    if (args[0].isNull() || args[1].isNull()) return;
    var ctx = args[0], view = args[1];
    if (!expected) {
      expected = true;
      var curPtrSlot = u64h(ctx.add(8));
      var curIdx = curPtrSlot ? u32(ptr(curPtrSlot)) : null;
      send({ ev: 'GFBEGIN', container: u64h(ctx), curIdx: curIdx, heap: u64h(ctx.add(0x28)), edgeBegin: u64h(view), edgeEnd: u64h(view.add(8)) });
      dumpEdges(ctx, view);
      dumpNodes(ctx);
    }
    if (snapIdx < SNAP_AT.length && relaxCalls >= SNAP_AT[snapIdx]) {
      var tag = SNAP_AT[snapIdx];
      snapIdx++;
      dumpStates(ctx, tag);
    }
  } catch (e) { send({ ev: 'GFERR', step: 'relax', msg: String(e) }); }
}

function install() {
  var base = mod('Simulation.dll');
  if (!base) return false;
  try {
    Interceptor.attach(base.add(RVA.relax), { onEnter: onRelax });
    send({ ev: 'GFHOOK', fn: 'relax', at: rel(base.add(RVA.relax)) });
  } catch (e) { send({ ev: 'GFHOOKERR', fn: 'relax', msg: String(e) }); }
  try {
    Interceptor.attach(base.add(RVA.init), { onEnter: function () {} });
    send({ ev: 'GFHOOK', fn: 'init', at: rel(base.add(RVA.init)) });
  } catch (e) { send({ ev: 'GFHOOKERR', fn: 'init', msg: String(e) }); }
  try {
    Interceptor.attach(base.add(RVA.builder), { onEnter: function () {} });
    send({ ev: 'GFHOOK', fn: 'builder', at: rel(base.add(RVA.builder)) });
  } catch (e) { send({ ev: 'GFHOOKERR', fn: 'builder', msg: String(e) }); }
  return true;
}

var timer = setInterval(function () {
  if (install()) { clearInterval(timer); send({ ev: 'GFREADY' }); }
}, 300);

rpc.exports = {
  config: function () { return { ok: true, relaxCalls: relaxCalls, expected: expected, snapIdx: snapIdx }; },
  stats: function () { return { relaxCalls: relaxCalls, expected: expected, snapIdx: snapIdx }; },
  stop: function () { try { clearInterval(timer); } catch (e) {} }
};
