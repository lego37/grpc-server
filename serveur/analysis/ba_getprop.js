/*
 * ba_getprop.js - logge (nom, valeur) de Facepunch InventoryDef.GetProperty.
 *
 * `InventoryDef.GetProperty(string)` = 0x180A94EE0.
 * System.String IL2CPP : longueur int32 a +0x10, caracteres UTF-16 a +0x14.
 * S'attache des que GameAssembly.dll est mappe pour capter le chargement
 * initial des definitions.
 */

'use strict';

const RVA = 0xa94ee0;
const KEEP = { tags: 1, type: 1, price_category: 1, exchange: 1, name: 1,
               bundle: 1, generator_content: 1 };

var n = 0;
var installed = false;

function readStr(ptr) {
  try { return ptr.isNull() ? null : ptr.add(0x14).readUtf16String(); }
  catch (e) { return '<err>'; }
}

function install() {
  if (installed) return true;
  let ga;
  try { ga = Process.getModuleByName('GameAssembly.dll'); }
  catch (e) { return false; }
  try {
    Interceptor.attach(ga.base.add(RVA), {
      onEnter(args) {
        this.name = readStr(args[1]);
      },
      onLeave(ret) {
        if (!this.name || !KEEP[this.name]) return;
        if (n++ > 4000) return;
        send({ ev: 'PROP', name: this.name, value: readStr(ret) });
      },
    });
    installed = true;
    send({ ev: 'READY', base: ga.base.toString() });
    return true;
  } catch (e) {
    send({ ev: 'ERR', msg: String(e) });
    return false;
  }
}

if (!install()) {
  var tries = 0;
  var timer = setInterval(function () {
    tries++;
    if (install() || tries > 200) clearInterval(timer);
  }, 150);
}