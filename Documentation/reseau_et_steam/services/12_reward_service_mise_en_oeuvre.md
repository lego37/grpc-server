# 12 — RewardService : mise en œuvre (LOT-34)

**Rôle** : décrire l'**implémentation** du contrat de
[`11_reward_service.md`](11_reward_service.md) dans FrontEmu
(`serveur/frontemu/reward_service.py`). C'était le service manquant : FrontEmu
renvoyait la progression du login sans jamais appliquer le résultat d'une
partie (XP, victoires, quêtes, notes).

**Niveau** : prouvé (assets + contrats) sauf la **formule Elo** (reconstruction
explicite, documentée §5).

---

## 1. Assets et sources

| Donnée | Source | Extraction |
|---|---|---|
| Quêtes (65) | `QuestTable.asset` → `QuestDefinition` | `_quests_from_assets.py` → `_quests_real.json` |
| Planning journalier (21 entrées) | `DailyQuestsManagementConfigDefinition.asset` | idem → `_dailyquests_schedule.json` |
| Planning **hebdomadaire** (3 semaines) | `WeeklyQuestsManagementConfigDefinition.asset` | idem → `_weeklyquests_schedule.json` |
| XP | récompense de quête `REWARD_TYPE_STAT`, stat 2 (`TOTAL_XP_EARNED`) | `_quests_real.json` |
| Battle pass | `CBT2{Free,Paid}BattlePassDefinition` | `_battlepass_from_assets.py` |
| Proving Grounds | `ProvingGroundsDefinition` | `_provinggrounds_from_assets.py` |
| Login quotidien | `DailyLoginRewardTrackDefinition` | `_dailylogin_from_assets.py` |

**L'XP n'a qu'une source prouvée : les récompenses de quêtes.** Aucun asset ne
définit d'XP par partie ; le contrat `11` §5.4 dit explicitement qu'il n'y a
« aucune formule de MMR » et laisse le calcul au serveur.

---

## 2. État persistant

`serveur/frontemu/reward_state.json` (par `steam_id`) :

```json
{ "76561198090297144": {
    "mmr": null, "games_played": 0, "games_won": 0, "streak": 0,
    "season_xp": 0, "granted_games": [],
    "daily_quests": { "<jour UTC>": { "25": true } },
    "login_day": 1, "login_last_day": 20300 } }
```

- `granted_games` : clés `(game_handle|checksum|frame)` pour l'**idempotence**.
- `daily_quests` : quêtes accordées par jour UTC (rotation par
  `daily_quest_ids`, index `(jour - premier) % 21`, groupe A/B 0).
- `login_day` / `login_last_day` : jour courant de la piste (1..7), avance
  quand la date UTC change.

---

## 3. Entrées appliquées au login

`apply_reward_login(cfg, lr, pd, ident)` (appelée par `build_login_response`) :

1. **Notes** : `player_ratings` depuis `mmr/games_played/games_won/streak`
   (ligue déduite par `league_for_rating`).
2. **XP de saison** : `current_season.stat_source` = stat 2 (`TOTAL_XP_EARNED`)
   → `fill_battle_pass` accorde les paliers franchis.
3. **Quêtes journalières** : `lr.daily_quests` +
   `pd.progression.daily_quests` (`QuestRuntimeState` réels : config +
   état + `granted_reward`).
4. **Quêtes hebdomadaires** : `lr.current_season.weekly_quests`
   (`WeeklyQuestsRuntimeState`) + `pd.progression.current_season.weekly_quests`
   (`WeeklyQuestsProgression` : semaine réelle + `QuestStateAndStatSource` avec
   `state` **et** `stat_source` — les deux sont déréférencés par
   `SeasonRuntime.UpdateState` `0x183E27E30`).
5. **Login quotidien** : items de la piste à `GRANTED` jusqu'au jour courant.
6. **Historique** : `account_data.game_history.recent_games` depuis les 20
   dernières parties persistées (`fill_game_history`).

`service_event_notification` est poussé après le login (quêtes du jour +
progression + `ServiceEventInformation` : prochains minuit/lundi UTC).

---

## 4. Fin de partie — `apply_end_of_game(cfg, eo, ident)`

Mesure : le client n'envoie **NI** `players` **NI** `winning_alliance_id` **NI**
`game_mode` **NI** `update_rating` (dump `resultats/*.json`). Il envoie
`final_checksum`, `frame_game_ended`, `game_stats`, `game_analytics_stats`,
`client_stats`.

```text
1. cle = game_handle | checksum | frame ; si deja dans granted_games -> idempotent
2. armee locale : GameData servi (armees[].players[].player_handle)
3. gagnant      : game_analytics_stats.army_conceded (l'armee non concedee gagne)
4. games_played += 1 ; games_won += 1 si gagnant ; streak
5. statmap = stats sim de l'armee locale + stats de compte a jour (0/1)
6. pour chaque quete du jour (et de la semaine) non accordee : criteres
      satisfaits -> accorder, XP += reward (stat 2), new_reward quest_reward
7. season_xp += XP -> new_reward progression_reward pour chaque palier franchi
8. new_reward game_played_reward (historique) ; daily_login_reward si du
9. notes : Elo si mode classe (1/2) ou update_rating
10. save_state ; refresh_profile reconstruit la progression de la reponse
11. `winner_alliance` (deduit de `army_conceded`) -> `EndOfGameResponse.winning_alliance_id`
12. `mmr_before`/`mmr_after` -> `player_ratings[i].external_rating_prev/external_rating`
    + `league_prev/league` (sinon le client affiche un delta nul) :
    `LocalPlayerInfoCache.Rating/PrevRating` (`quests_social/03`)
13. `global_stat_source` porte les stats 0 (gagnees), 1 (jouees), 2 (XP) :
    sans elles `GetStatValue` vaut 0 partout et la piste Proving Grounds
    (critere stat 0) n'avance pas
```

`build_end_of_game_response(cfg, eo, ident)` :
`apply_end_of_game` puis `refresh_profile` (progression + notes à jour) +
`new_rewards` → `common_pb.EndOfGameResponse`.

> **Piège (mesuré)** : `AccountService.HandleNewRewards` (`0x183E2B4B0`) passe
> chaque `Reward` à `DispatchBIClientTelemetryFromReward` →
> `ProtocolUtil.ExtractCurrencyRewardQuantity` (`0x183DD2B50`). Ce dernier
> **lève un `NullReferenceException`** si le `Reward` est nul
> (`test rbx,rbx ; je 0x183DD2ECE` → `ThrowNullReferenceException`) et si
> `reward_type == 0` sans `entitlement` actif. Chaque `new_reward` doit donc
> porter un `Reward` **non nul** : `game_played_reward.game_played_reward.reward`
> reçoit l'XP gagnée (stat 2), `quest/progression/daily_login` portent leur
> `granted_reward`.

### 4.1 `army_conceded` (preuve)

Dump `resultats/20261110-205841_partie.json` :
`gameAnalyticsStats.armyConceded = [false, true, false, false]` et
`gameStats.armyStatTrackers` = 2 entrées → l'armée 1 a concédé, l'armée 0 gagne.

---

## 5. Notes (MMR) — reconstruction

Le contrat ne fournit **aucune** formule. On applique un **Elo** (K=32) contre
la note adverse (snapshot de la requête si présent, sinon égale) :

```text
expected = 1 / (1 + 10 ** ((opponent - cur) / 400))
new_mmr  = round(cur + 32 * (score - expected))
```

Mis à jour si le mode servi est classé (1v1/2v2) ou `update_rating`. **C'est une
reconstruction** ; le client ne vérifie pas la formule (contrat §5.4).

---

## 6. Réconciliation et événements

- `reconcile_progression_request` → `refresh_profile` (rafraîchit les rotations
  temporelles) → `ReconcileProgressionResponse` complet.
- `service_event_notification` → quêtes + progression + `ServiceEventInformation`
  (`next_daily_login_reward_unix_time_seconds`, `next_daily_quests_…`,
  `next_seasonal_quests_…` = prochains minuit / minuit+6j UTC).

---

## 7. Recette et tests

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u _quests_from_assets.py            # 65 quetes + planning 21
cd ..\frontemu
python -u smoke_reward_service.py           # 6/6
# journal attendu :
#   RewardService : mmr=1500 (joue=0, gagne=0), XP saison=0, 4 quete(s)...
#   RewardService : victoire, XP +1500 (1500 total), 5 recompense(s)
#   service_event_notification : 4 quete(s) du jour
```

| Contrôle | Résultat |
|---|---|
| `smoke_reward_service.py` | 6/6 : quêtes réelles, XP, `new_rewards`, idempotence, notes persistées, historique, `process_game`, hebdo |
| login en direct | 4 quêtes (25/6/11/60) + 5 hebdo (semaine 2), XP=0, `service_event_notification` |
| `_quests_from_assets.py` | 65 quêtes (reward XP + critères), planning 21 entrées + 3 semaines |

---

## 8. Limites

- **Formule Elo** et **valeurs de quêtes** : la formule est une reconstruction ;
  les quêtes, elles, viennent des assets.
- Le **grant** sans critère (login quotidien) est accordé une fois par jour UTC.
- Les quêtes **hebdomadaires** suivent la rotation des assets (3 semaines,
  cycle `/7 jours`) ; aucun asset de quête **saisonnière** n'est livré.

Voir aussi : [`11_reward_service.md`](11_reward_service.md) (contrat),
[`../../warpath/12_donnees_reelles_battlepass.md`](../../warpath/12_donnees_reelles_battlepass.md),
[`../../steam_stack/services/13_proving_grounds_et_daily_login.md`](../../steam_stack/services/13_proving_grounds_et_daily_login.md).