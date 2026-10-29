# 08 — Échecs, pièges et fausses pistes

Dernière mise à jour : 28/10/2026.

Statut : **à jour** — ce fichier recense les approches qui n'ont pas fonctionné
sur le build retail 37822, pour éviter de les répéter. Les preuves négatives
sont conservées dans [`preuves/2026-10-28/`](preuves/2026-10-28/).

## Vue d'ensemble

| Sujet | Symptôme | Cause | À faire |
| --- | --- | --- | --- |
| Clavier synthétique | F1/F2/F3/Échap sans effet | nouvel Input System, événements synthétiques ignorés | cliquer à la souris |
| Sondes Frida d'UI | `access violation`, `system error`, crash | appels IL2CPP instables depuis Frida | ne pas hooker `GameObject.SetActive` |
| Boutique | aucun bouton `SHOP` | `ShopButtonContainer` livré inactif + données Steam absentes | documenter, ne pas forcer |
| `Detailed Stats (F1)` | le clic ouvre un filtre | c'est un en-tête, pas un bouton | cliquer ailleurs |
| Onglet cosmétique | `BANNER` paraît actif | survol du curseur, pas sélection | lire le contenu affiché |
| `lancer_replay.bat` | refuse de démarrer | un client tourne déjà | `-Force` ou fermer le client |
| `-replayfiles` | aucun replay chargé | options parsées mais non appliquées | passer par `lancer_replay.bat` |
| QG qui ne se pose pas | non reproduit | — | ne pas le documenter comme un fait |

## 1. Le clavier synthétique ne marche pas

### Constat

Les raccourcis sont bien déclarés dans
`serveur/analysis/keybindings.txt` :

```text
ShowOptions        f1
ShowOptionsMenu    f2
Concede            f3
RestartCurrentGame f3
CancelButton       escape
ToggleReplayUI     l
```

Mais aucune des méthodes testées n'a produit d'effet dans le client retail du
28/10 :

- `python autotest.py key F1` ;
- `python autotest.py keys F1,F3` ;
- `python autotest.py key F1 post` (envoi direct de `WM_KEYDOWN`/`WM_KEYUP`) ;
- scan codes et séquences avec relâchement ;
- `key ESC`, `key F2`, `key F3`.

Les captures `1v1_troisieme_f1_20261028.png`, `1v1_quatrieme_esc_20261028.png`
et `1v1_apres_f1_f3_20261028.png` montrent le HUD de partie inchangé : le menu
en jeu ne s'ouvre pas. Le panneau `OPTIONS (F2)` / `CONCEDE (F3)` n'a été
obtenu qu'en **cliquant l'icône du HUD**.

### Cause

Le jeu utilise le **nouvel Input System** d'Unity. Les événements `SendInput`
et les messages `WM_KEYDOWN` sont ignorés, même avec la fenêtre au premier
plan. Ce n'est pas un problème de focus : `autotest.py focus` était appelé
avant chaque essai.

### Nuance historique

Le 24/10, `key SPACE post` avait fait apparaître la barre de renseignements du
didacticiel 2. Ce n'est pas une règle générale : sur le 1v1 du 28/10, la même
méthode n'a rien produit. Ne pas construire une procédure sur le clavier
synthétique ; toujours prévoir un clic souris de secours.

### Conséquence pratique

- Menu principal : clics sur `SEASON 0`, `UNIT DECK`, `COSMETICS`, `1 v 1`.
- En partie : clic sur l'icône de menu à `(0.9594, 0.6767)`, puis clic sur
  `CONCEDE` à `(0.950, 0.628)`.
- Débrief : clic sur `CONTINUE` à `(0.5, 0.887)`.
- Replay : clic sur les boutons du panneau, pas sur `L`.

## 2. Les sondes Frida d'UI ont échoué, puis fait crasher le client

### Objectif

Activer `ShopButtonContainer` à l'exécution pour observer l'écran de boutique,
sans modifier les fichiers du jeu.

### `ba_shop_activate.js` — échec des appels IL2CPP

| Appel | Résultat |
| --- | --- |
| `Resources.FindObjectsOfTypeAll(typeof(GameObject))` | `access violation accessing 0xa` |
| `Object.FindObjectsOfType(typeof(GameObject))` | `access violation accessing 0x2a` |
| ajout de `il2cpp_type_get_object` | même `access violation accessing 0x2a` |
| `GameObject.Find("MainMenu")`, `"Canvas"`, `"UIRoot"`, autres noms | `null` |
| ajout de `il2cpp_thread_attach` | `system error` / violations d'accès |

Les surcharges `FindObjectsOfType(type, includeInactive)` et
`FindObjectsByType(type, sortMode)` échouent aussi. Le problème n'est donc pas
seulement le passage d'un `System.Type` : les appels IL2CPP de ce build ne sont
pas fiables depuis un thread Frida.

Un `GameObject.Find` qui retourne `null` ne prouve pas que l'objet n'existe
pas : l'objet peut être inactif, et la création de chaîne IL2CPP peut elle-même
échouer. C'est une **preuve négative**, pas une carte du menu.

### `ba_shop_hook.js` — crash au détachement

Pour éviter les `Find*`, la sonde a hooké `GameObject.SetActive` et tenté de
parcourir la hiérarchie depuis l'objet reçu :

- le hook s'installe (`methodPointer=0x7ffcabe6a5a0`) ;
- les appels IL2CPP **à l'intérieur du hook** échouent en `system error` ;
- le traitement différé sur le thread JS échoue aussi ;
- au détachement, le client **crashe** dans `frida-agent.dll` :
  exception `0xc0000409`, offset `0xfa389d`, PID `46528`.

C'est ce crash, et non le jeu, qui a mis fin à la session du 28/10.

### Règle

- **Ne plus hooker `GameObject.SetActive` sur le retail.**
- Ne pas relancer `ba_shop_activate.js` ni `ba_shop_hook.js`.
- Les scripts sont conservés comme preuves négatives dans
  [`../serveur/analysis/_archive/2026-10-28/`](../serveur/analysis/_archive/2026-10-28/).
- Les journaux sont dans `preuves/2026-10-28/frida_shop_*.log`.

## 3. La boutique n'est pas un bug d'affichage

Le bouton `SHOP` est absent parce que `ShopButtonContainer` est livré avec
`m_IsActive: 0` dans `MainMenu.prefab`. Ce n'est pas un asset manquant :
l'écran `ShopScreen` et `Assets/ShopMainScreen.prefab` existent.

Même forcé, l'écran n'aurait **ni articles, ni prix, ni monnaie** :

- la monnaie est un objet d'inventaire Steam
  (`SteamInventory.GetTotalItemCount`) ;
- les prix viennent d'itemdefs Steam (`EntitlementConfig(InventoryDef)`) ;
- `MockShopData.asset.raw` fait 96 octets et aucun asset `Entitlement…`
  n'existe ;
- FrontEmu ne sert pas de catalogue de boutique.

Détail complet : [`05_boutique_FR.md`](05_boutique_FR.md). Ne pas patcher le
prefab ni les assets retail pour « réparer » le bouton : le problème est en
amont, dans les données.

## 4. `Detailed Stats (F1)` n'est pas un bouton

Dans le détail d'unité, le libellé `Detailed Stats (F1)` ressemble à un bouton.
En vue `COUNTERS`, cliquer dessus ouvre le **filtre de la liste** (`All Units`),
pas une fenêtre de statistiques détaillées.

Ce n'est pas un contrôle cassé : c'est un en-tête non cliquable, et le clic
traverse jusqu'au filtre situé dessous. La touche F1 réelle est de toute façon
ignorée par le clavier synthétique.

## 5. `BANNER` en surbrillance n'est pas l'onglet actif

À l'ouverture de `COSMETICS`, l'onglet `BANNER` paraît sélectionné, mais le
contenu affiché est celui des **sprays** (`Bomber Run` coché, `Wasp Rush!`,
`Mark of Legacy`). La surbrillance vient du curseur, resté à la position du
bouton `COSMETICS` du menu, qui tombe sur la ligne `BANNER`.

Toujours identifier l'onglet actif par le **contenu** et le titre, pas par un
halo de survol.

## 6. `lancer_replay.bat` refuse si un client tourne

Sans argument, le `.bat` utilise le dernier replay et s'arrête si un client
retail est déjà lancé :

```text
ERREUR : Battle Aces tourne deja (PID 4052). Ferme-le, ou relance avec -Force.
```

Deux options :

1. fermer le client à la main, puis relancer le `.bat` ;
2. utiliser `.\lancer_battle_aces.ps1 -Replay dernier -Force`, qui ferme
   proprement le client existant avant de lancer le replay.

Attention : `-Force` **termine la session retail en cours**. Le replay ferme
de toute façon le client à la fin. Ne pas l'utiliser si l'on doit conserver
l'état courant.

## 7. `-replayfiles` / `-replaysmoketest` sont inertes

Le client parse ces options mais ne les applique pas :
`RGameConfigCommandLineLoader.ReadVariables` est un stub vide. Lancer
`Battle Aces.exe -replayfiles <chemin>` ne charge aucun replay et n'écrit
aucune ligne `Load replay` dans le journal.

Le seul chemin validé est `lancer_replay.bat` /
`lancer_battle_aces.ps1 -Replay`, qui copie le `.rep` dans
`StreamingAssets\SmokeTestReplay` et applique `replay_patch.mjs`. Détail :
[`07_replay_FR.md`](07_replay_FR.md).

## 8. Le clic sur l'icône de menu en jeu doit être précis

L'icône est petite, en haut à droite du HUD, à `(0.9594, 0.6767)`. Les clics
voisins `(0.952, 0.679)` et `(0.919, 0.677)` tombent dans le monde ou sur le
bord de l'écran : la caméra défile, le menu ne s'ouvre pas.

Même remarque pour `CONCEDE` : viser `(0.950, 0.628)`. Un clic à côté peut
déplacer la caméra ou sélectionner une unité.

## 9. Pièges d'`autotest.py`

### `AUTOTEST_PID` est obligatoire avec deux clients

Le client retail et le client Unity 6 reconstruit peuvent avoir tous les deux
le titre « Battle Aces ». Sans `AUTOTEST_PID`, `autotest.py` peut cibler le
mauvais processus.

```powershell
$env:AUTOTEST_PID = '32508'
python autotest.py info
```

Vérifier ensuite que `info` affiche la bonne taille de client (`1600×900`,
origine `(1, 34)` pour le retail du 28/10).

### `shot` réduit de moitié

Par défaut, `shot` produit une image de 1920×1080 pour un client 3840×2160 :
**1 pixel de capture = 2 pixels écran**. Pour mesurer, utiliser `wcrop` et
`wclick`, qui travaillent en fractions 0..1 du client.

### `wcrop` : correction du 28/10

Le bug : les fractions n'étaient pas converties en `float`, et le recadrage
prenait une mauvaise zone. Le correctif :

- conversion explicite `float(fx1)` … `float(fy2)` ;
- contrôle que les quatre fractions sont bien dans `0..1` ;
- message clair et code de retour `2` sinon.

```powershell
python autotest.py wcrop zoom.png 0.015 0.775 0.245 0.955 4
```

La commande affiche le rectangle écran et le centre en fractions ; toujours
relire ce centre avant de cliquer.

### Le premier plan peut changer

Une fenêtre Bloc-notes ou un autre client peut prendre le focus. Toujours
appeler `focus`, puis `info`, avant une séquence. Un survol involontaire peut
aussi allumer un bouton et faire croire à une sélection.

## 10. Fausses pistes et faits à ne pas surinterpréter

| Observation | Interprétation correcte |
| --- | --- |
| « Le premier QG ne se pose jamais » | **non reproduit** le 28/10 : le QG s'est posé dans toutes les parties observées |
| « F1 a ouvert MATCH RESULT » | la capture `1v1_menu_f1_post` montre un `MATCH RESULT`, pas le menu ; elle ne prouve pas un effet de F1 |
| « La boutique est absente du build » | l'écran et les prefabs existent ; seul le point d'entrée est inactif |
| « `GameObject.Find` retourne null, donc l'objet n'existe pas » | l'objet peut être inactif, ou l'appel IL2CPP échouer |
| « L'IA gagne, c'est un bug » | en inactivité, l'IA finit par détruire le QG ; la concession donne aussi la victoire à l'IA |
| « `Match XP: 0` prouve que le serveur ignore la partie » | FrontEmu répond bien avec progression et feature flags ; l'XP reste à 0 dans cet état |
| « `Unowned` vide la liste, donc l'inventaire est vide » | tous les articles listés sont considérés comme possédés/défaut ; les payants ne sont pas dans cet état |
| « Le menu est flou / les textes sont de la maquette » | constat du 20/10 ; le retail du 28/10 affiche des articles par défaut, pas les textes de maquette |

## 11. Ce qui marche, à privilégier

- **Souris** : clics simples, coordonnées mesurées sur la capture courante.
- **`wcrop` + `wclick`** : mesure et clic en fractions, sans conversion.
- **`AUTOTEST_PID`** : cible le bon client.
- **`lancer_replay.bat`** : replay local, patch 1×, fermeture automatique.
- **FrontEmu** : laisser le serveur original tranquille ; les améliorations
  vont dans `serveur/frontemu_correction_test/`.

## Preuves négatives

| Fichier | Montre |
| --- | --- |
| `1v1_troisieme_f1_20261028.png` | F1 sans effet, HUD inchangé |
| `1v1_quatrieme_esc_20261028.png` | Échap sans effet |
| `1v1_apres_f1_f3_20261028.png` | après F1/F3, toujours en partie |
| `frida_shop_activate.log` | violations d'accès IL2CPP |
| `frida_shop_hook.log` | hook posé, appels internes en échec |
| `frida_shop_hook2.log`, `frida_shop_hook3.log` | échecs puis crash |
| `frida_ui_methods.log` | méthodes `Find*` disponibles |
| `frida_ui_find_test.log` | surcharges testées, échecs |
| `frida_ui_find_names.log` | `GameObject.Find` sur noms courants, `null` |
| `etat_apres_hook_20261028.png` | état après l'échec |
| `replay_vitesse_20261028.png` | clic sous le panneau sans effet, encore `1x` |
