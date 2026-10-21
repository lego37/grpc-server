"""Resume un journal du traceur Frida `analysis/ba_load.js`.

Le journal contient des lignes `[HH:MM:SS.mmm] EVT {"ev":"T",...}` (une par
evenement de hook). Ce script :

  1. decoupe le journal en SESSIONS (une par chargement de scene, cf.
     `AssetMemory.LoadSceneAsset`) : menu, 1re partie, 2e partie... ;
  2. donne pour chaque fonction son nombre d'appels, sa premiere et sa derniere
     apparition, en secondes depuis le debut de la session ;
  3. affiche une frise des evenements "jalons" (init du sim, compte a rebours,
     intro, prechauffage des prefabs, timelines) pour comparer les sessions.

Usage :
    python analysis\\trace_summary.py frontemu\\frida_load.log
    python analysis\\trace_summary.py frontemu\\frida_load.log --fns CheckForCountdown,Intro
    python analysis\\trace_summary.py frontemu\\frida_load.log --full

Les appels tres frequents (`Simulation.get_IsInPregameCountdown`) sont
comptes mais jamais detailles, pour garder une sortie lisible.
"""
import json
import os
import sys

BRUIT = {'Simulation.get_IsInPregameCountdown', 'BEAT'}


def charger(chemin, depuis=None, jusqu=None):
    evts = []
    with open(chemin, encoding='utf-8', errors='replace') as f:
        for ligne in f:
            i = ligne.find('EVT ')
            if i < 0:
                continue
            try:
                o = json.loads(ligne[i + 4:])
            except ValueError:
                continue
            if o.get('ev') != 'T':
                continue
            h = ligne[1:ligne.find(']')]          # [HH:MM:SS.mmm]
            if depuis and h < depuis:
                continue
            if jusqu and h > jusqu:
                continue
            evts.append(o)
    evts.sort(key=lambda o: o.get('t', 0))
    return evts


def sessions(evts):
    """Coupe a chaque debut de chargement de scene."""
    out = [[]]
    for o in evts:
        if o.get('fn') == 'AssetMemory.LoadSceneAsset' and o.get('ph') == 'E':
            out.append([])
        out[-1].append(o)
    return [s for s in out if s]


def resume(evts, filtre=None):
    """{ fn: [n, premier, dernier] } en ms relatifs au premier evenement."""
    t0 = evts[0]['t']
    d = {}
    for o in evts:
        fn = o['fn']
        if filtre and not any(f.lower() in fn.lower() for f in filtre):
            continue
        r = d.setdefault(fn, [0, o['t'], o['t']])
        r[0] += 1
        r[2] = o['t']
    return t0, d


def frise(evts, max_par_fn=3):
    """Evenements interessants, dans l'ordre, avec le temps relatif."""
    t0 = evts[0]['t']
    vus = {}
    for o in evts:
        fn = o['fn']
        if fn in BRUIT or o.get('ph') != 'E':
            continue
        n = vus.get(fn, 0)
        if n >= max_par_fn:
            continue
        vus[fn] = n + 1
        print("   %8.3f s  %s" % ((o['t'] - t0) / 1000.0, fn))


def main(argv):
    args = [a for a in argv[1:] if not a.startswith('--')]
    if not args:
        print(__doc__)
        return 2
    filtre = None
    depuis = jusqu = None
    for a in argv[1:]:
        if a.startswith('--fns') and '=' in a:
            filtre = a.split('=', 1)[1].split(',')
        if a.startswith('--from='):
            depuis = a.split('=', 1)[1]
        if a.startswith('--to='):
            jusqu = a.split('=', 1)[1]
    complet = '--full' in argv
    evts = charger(args[0], depuis, jusqu)
    if not evts:
        print("aucun evenement dans", args[0])
        return 1
    print("%s : %d evenements, %.1f s" %
          (os.path.basename(args[0]), len(evts),
           (evts[-1]['t'] - evts[0]['t']) / 1000.0))
    for i, s in enumerate(sessions(evts), 1):
        t0, d = resume(s, filtre)
        print("\n=== SESSION %d  (%d evenements, %.1f s) ===" %
              (i, len(s), (s[-1]['t'] - s[0]['t']) / 1000.0))
        if complet or True:
            for fn in sorted(d, key=lambda k: -d[k][0]):
                n, a, b = d[fn]
                print("   %-52s %5d appels  %8.3f s -> %8.3f s" %
                      (fn[:52], n, (a - t0) / 1000.0, (b - t0) / 1000.0))
    print("\n=== FRISES (3 premiers appels par fonction) ===")
    for i, s in enumerate(sessions(evts), 1):
        print("\n--- session %d ---" % i)
        frise(s, 3)
    return 0


if __name__ == '__main__':
    sys.exit(main(sys.argv))
