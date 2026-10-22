# Suivi QA / developpement — Battle Aces (Beta)

Journal de progression tenu a jour pour que l'avancement soit visible sur
GitHub sans dependre de la session OpenCode. Le detail des tests reste dans
`README_QA_FR.md` ; ce fichier ne contient que l'etat courant et les prochaines
etapes.

Branche de travail : `dev` (merge sur `main` au retour).
Derniere mise a jour : 22/10/2026 04:45.

## Etat

### Termine — echange de slots 2v2 (GameData)

- Cause : `prepare_lobby_game_data` affectait les joueurs aux armees dans
  l'ordre d'arrivee (`lb.peers`) au lieu de `role_slot`, alors que l'armee `i`
  porte l'alliance `i % 2` et le point de depart de la carte.
- Correctif : affectation par `role_slot`, repli sur le premier slot libre si
  le slot est absent ou en double, journalisation
  `armee i (slot s) : army_id=... alliance_id=...`.
- Validation automatique : `test_patches.py`, `smoke_lan.py`,
  `smoke_lobby_actions.py` (etape 2c, 1v1) et
  `smoke_lobby_capacity.py` (etape 5b, 2v2) passent.
- Validation en UI (21/10 23:07 -> 23:12) : serveur 10148 redemarre avec le
  code corrige, salon 2v2 4/4, drag de `lego37` du slot 0 vers le slot 1,
  puis clic sur LANCER UNE PARTIE.
  - le salon affiche Equipe 1 = Invite1 + Invite2, Equipe 2 = lego37 +
    Invite3 ;
  - le GameData servi (`gamedata_dumps/02_20261021-231238_mode2.json`)
    contient exactement : armee 0 / alliance 0 = Invite1, armee 1 /
    alliance 1 = lego37, armee 2 / alliance 0 = Invite2, armee 3 /
    alliance 1 = Invite3, avec `alliances = [[0, 2], [1, 3]]` ;
  - en jeu, `Invite1 (2)` et `Invite2 (3)` sont affiches en ennemis (rouge),
    ce qui n'etait pas le cas avec l'ancien ordre d'arrivee (l'ennemi aurait
    ete `Invite1` + `Invite3`) ;
  - captures locales : `serveur/analysis/lobby_2v2_swap_before_start.png`,
    `ingame_2v2_swap_01.png`, `ingame_2v2_swap_tab.png` (non versionnees,
    comme toutes les captures).
- Note UI : le premier clic sur LANCER UNE PARTIE n'a pas ete pris ; il faut
  ramener la fenetre au premier plan et deplacer le curseur avant de cliquer.
  Parquer la souris hors des cartes avant une capture (les infobulles masquent
  les en-tetes de joueurs).

### En cours / a faire

1. QA de la pile de demarrage (login -> menu) : verifier l'ordre et le
   contenu de chaque message, sans raccourci.
2. QA de tous les menus et cas limites (partie personnalisee 1v1/2v2,
   changement de mode, invitations, groupe, retour au menu, relance).
3. App ID : verifier l'integration de l'App ID 480 (en attendant le nouvel ID
   Steam), notamment le matchmaking.
4. Migration Unity : projet de reference en 2022.3.40f1, puis 2022.3.76f1,
   puis copie de migration vers Unity 6. Ne pas copier de volumes importants
   sur `C:` ; ne pas reconvertir les prefabs importables tels quels.
5. Ne rien supprimer des outils existants : les documenter et les archiver
   s'ils ne servent plus.

## Comment reprendre

- Serveur : `serveur/frontemu/front_emu.py` (port 10148 en usage quotidien),
  journal `serveur/frontemu/front_emu.log`.
- Invites pour un salon ouvert dans l'UI :
  `python serveur\frontemu\smoke_custom_guest.py --port 10148 --count 3 --mode 2 --hold 900`.
- Pilotage UI : `serveur/analysis/autotest.py` (`shot`, `click`, `drag`,
  `move`, `key`, `focus`), coordonnees image x2 pour l'ecran 3840x2160.
