/*
 * ba_rarity.js - trace la recherche de rarete dans EntitlementConfig(InventoryDef).
 *
 * Hooke le ctor (0x3E74AF0) et, pendant son execution, `String.IndexOfOrdinal`
 * (0x1834A7880) : logge (source, valeur, ignoreCase, resultat).
 * Permet de voir si "Common" est cherche dans `tags` et ce que renvoie
 * l'Index.
 */

'use strict';

const CTOR = 0x3e74af0;
const INDEXOF = 0x34a7880;   /* VA 0x1834A7880 - 0x180000000 */

var installed = false;
var inCtor = 0;
var n = 0;

function s(ptr) {
  try { return ptr.isNull() ? null : ptr.add(0x14).readUtf16String(); }
  catch (e) { return '<err>'; }
}

function install() {
  if (installed) return true;
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { return false; }
  const B = ga.base;
  try {
    Interceptor.attach(B.add(CTOR), {
      onEnter() { inCtor++; },
      onLeave() { inCtor--; },
    });
    Interceptor.attach(B.add(INDEXOF), {
      onEnter(args) {
        this.on = inCtor > 0;
        if (!this.on || n > 300) return;
        this.a = s(args[0]);
        this.b = s(args[1]);
        this.ic = args[4].toInt32() & 1;
      },
      onLeave(ret) {
        if (!this.on || n > 300) return;
        n++;
        send({ ev: 'IDX', src: this.a, val: this.b,
               ignoreCase: this.ic, ret: ret.toInt32() });
      },
    });
    installed = true;
    send({ ev: 'READY' });
    return true;
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
    return false;
  }
}

if (!install()) {
  var t = 0;
  var timer = setInterval(function () {
    if (install() || ++t > 200) clearInterval(timer);
  }, 150);
}