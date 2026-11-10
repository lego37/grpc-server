# 13 — Pistes Proving Grounds et Daily Login (données réelles)

## Rôle

Servir les deux **pistes de progression** qui n'ont pas de proto de config
côté serveur (le client les fabrique depuis ses assets) :

- **Proving Grounds** (didacticiel) : 6 paliers, seuils 1→5 ;
- **Daily Login** : 7 jours.

Cette fiche documente aussi le bug `18446744073709551615/0 victoire(s)` observé
après un 1v1 et son correctif (piste PG réelle).

Preuves : `ProvingGroundsDefinition.asset`, `ProgressionTable.asset`,
`DailyLoginRewardTrackTable.asset`, `DailyLoginRewardTrackDefinition.asset`
(export `2022_3_40f1` = build `37822`), `ProvingGroundsRuntime.
ShowProvingGroundsPostGameUI` (`0x183DD5260`), `ProgressionRuntime.
UpdateProgressionLevel` (`0x183D2F510`), `DailyLoginRewardTrackRuntime.FromProto`
(`0x183D2C200`).

---

## 1. Proving Grounds — données réelles

`ProgressionTable.asset` : id 1 → GUID `10d3cfb6…` =
`ProvingGroundsDefinition`.

| Palier | Récompense | Type | Seuil |
|---:|---|---|---:|
| 1 | entitlement `217` (`GuardianShield`) | ENTITLEMENT | 1 |
| 2 | entitlement `74` (`Airship`) | ENTITLEMENT | 2 |
| 3 | entitlement `75` (`Bulwark`) | ENTITLEMENT | 3 |
| 4 | entitlement `96` (`Recall`) | ENTITLEMENT | 4 |
| 5 | feature `0` (`PROVING_GROUNDS_COMPLETE`) | FEATURE_UNLOCK | 5 |
| 6 | entitlement `218` (**CBT3 Unit Unlocks**) | ENTITLEMENT | 5 |

Critère : `_stat._statType = 0` = `CRITERION_STAT_TOTAL_RANKED_GAMES_WON`,
opérateur `>=`.

Extraction : `serveur/analysis/_provinggrounds_from_assets.py` →
`_provinggrounds_real.json`.

---

## 2. Le bug `18446744073709551615/0 victoire(s)` (mesuré)

`ProvingGroundsRuntime.ShowProvingGroundsPostGameUI(bool justWonMatch)`
(`0x183DD5260`) :

```text
valeur = GetStatValue(_provingGroundsStat)        // stat 0 (ou 18)
si valeur > MaxLevelProgress (+0x20)              -> true
si !justWonMatch                                  -> false
si valeur == MaxLevelProgress                     -> true
sinon                                             -> false
```

`MaxLevelProgress` est écrit par `ProgressionRuntime.UpdateProgressionLevel`
(`0x183D2F807 : mov [rbx+0x20], rax`) à partir du **dernier palier** de la
config. Avec une piste **VIDE**, `MaxLevelProgress = 0` et `valeur = 0` :
`0 == 0` → l'écran **Proving Grounds** s'affiche après **n'importe quelle**
partie, et `ProvingGroundsMatchResultVM` calcule `count - 1 = -1` →
`18446744073709551615/0 victoire(s)`.

**Correctif** : FrontEmu sert la piste réelle (6 paliers, max 5). La comparaison
devient `0 == 5` → faux ; l'écran PG ne revient pas après un 1v1. Le didacticiel
reste terminé par `feature_flags & 1` (`ProvingGroundsComplete`).

> `--pg-items 0` conserve l'ancien comportement (piste vide) pour reproduire le
> bug ; `--pg-items N` fabrique N paliers (tests).

---

## 3. Daily Login — données réelles

`DailyLoginRewardTrackTable.asset` : id 1. `DailyLoginRewardTrackDefinition` :
7 jours.

| Jour | Entitlement |
|---:|---:|
| 1 | 236 |
| 2 | 209 |
| 3 | 50 |
| 4 | 246 |
| 5 | 156 |
| 6 | 196 |
| 7 | 202 |

Le **grant quotidien** est côté serveur (il n'existe aucun message de « claim »
côté client) : on sert l'état `REWARD_STATE_NONE` avec la récompense réelle
(affichage), sans accorder.

**Bug latent corrigé** : `PlayerProgression.daily_login_reward_track.key`
était laissé à `track_id = 0` (le code tentait `season_id`/`progression_id`,
champs inexistants sur `DailyLoginRewardTrackKey`, et l'exception était
avalée), alors que la config servie porte `id = 1`. `DailyLoginRewardTrackRuntime.
FromProto` (`0x183D2C200`) associe l'état à la config par cette clé → on sert
`track_id = 1`.

Extraction : `serveur/analysis/_dailylogin_from_assets.py` →
`_dailylogin_real.json`.

---

## 4. Intégration `front_emu`

| Élément | Où |
|---|---|
| `load_pg_real()` / `_pg_fill_real()` | `front_emu.py` (piste PG) |
| `load_dailylogin_real()` / `_dailylogin_fill_state()` | `front_emu.py` (daily login) |
| `fill_global_stats` / `fill_progression_runtime_stats` | ajoutent la stat `0` (`TOTAL_RANKED_GAMES_WON`) en plus de 18/19/20 |
| `--pg-items` | `-1` = réel (défaut) ; `0` = vide ; `N` = fabriqué |

Le profil (`ProfileData.progression`) est rempli par `fill_player_progression`,
donc la réponse `end_of_game_response.progression` porte **les mêmes** items
(6 PG + 7 daily login + 9/11 battle pass). La construction de cette réponse est
isolée dans `build_end_of_game_response(cfg, eo)` (testable sans GameSession) et
appelée par `process_game`.

---

## 5. Contraintes et pièges

- `MaxLevelProgress` **doit** être > 0 : une piste de progression vide rend le
  runtime « complet » et déclenche les écrans de récompense parasites.
- Le client déréférence `Reward.Items[0]` dans `ProvingGroundsMatchResultVM` :
  une récompense `FEATURE_UNLOCK` laisse ce tableau vide → `IndexOutOfRange`.
  Les paliers 1–4 et 6 sont des entitlements ; le palier 5 est la feature.
- `DailyLoginRewardTrackKey` n'a **qu'un** champ `track_id` (pas de
  `season_id`/`progression_id`).
- Les seuils PG ne sont pas strictement croissants (5 et 6 valent 5) : c'est
  l'asset réel.

---

## 6. Recette et vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _provinggrounds_from_assets.py     # 6 paliers
python -u _dailylogin_from_assets.py         # 7 jours

cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
python -u smoke_proving_grounds.py           # 3/3
# journal FrontEmu attendu :
#   niveaux Proving Grounds REELS : 6 palier(s) ...
#   daily login : 7 jour(s) reels servis (track_id=1)
```

| Contrôle | Résultat |
|---|---|
| `smoke_proving_grounds.py` | 4/4 (piste 6 paliers, max 5, daily login track_id=1/7 jours, `end_of_game_response` PG=6/BP=9+11/daily=7) |
| login en direct | `niveaux Proving Grounds REELS : 6 palier(s)` ; `daily login : 7 jour(s)` ; `Login successful!` |
| `--pg-items 0` | piste vide (reproduit le bug, garde-fou) |

---

## 7. Limites

- Le **grant** quotidien (quel jour accorder) n'est pas dans les assets : on
  sert l'état sans accorder de récompense.
- Les paliers PG sont indexés sur `TOTAL_RANKED_GAMES_WON` (stat 0) ; la valeur
  servie reste 0 tant que le serveur ne calcule pas les victoires classées.
  `--pg-wins N` force aussi la stat 0 (en plus de 18/19/20).

Voir aussi : [`05_monnaie.md`](05_monnaie.md), [`12_boutique.md`](12_boutique.md),
[`../../warpath/12_donnees_reelles_battlepass.md`](../../warpath/12_donnees_reelles_battlepass.md).