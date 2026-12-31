# 16 — Validation multijoueur (LOT-27)

**Rôle** : prouver, par des tests reproductibles, que le backend émulé
([`15_backend_emulation.md`](15_backend_emulation.md) + `front_emu.py`) sert
correctement **plusieurs joueurs simultanés** : identités distinctes, groupe
(party), salons de partie personnalisée (1v1 et 2v2), actions de salon
(changer de camp, transférer l'hôte, exclure), capacité, lancement de partie,
et services backend.

**Identité** : `serveur/frontemu/` (Python 3.11). Niveau de preuve :
`prouvé` pour les messages et les transitions observées par les tests ;
`reconstruction` pour la logique du backend retail (non livré).

**Statut** : **terminé (2026-11-09)** — les six suites passent, résultats
mesurés ci-dessous. La limite d'environnement (deux **vraies** instances Unity
avec deux comptes Steam) est documentée au §7 ; le backend, lui, est validé
avec 2 à 4 identités distinctes, y compris un hôte Unity réel.

---

## 1. Pourquoi des identités distinctes

Deux clients sur la même machine partagent la même installation et le même
émulateur Steam : ils annoncent le **même** `steam_id`. Or le client s'identifie
dans la partie en comparant son `PlayerHandle` (du login) aux joueurs des
armées du `GameData`. Sans identités distinctes, les deux clients se croient
**joueur 1** (un seul camp joue, l'autre devient spectateur de fait).

`front_emu.identity_for(cfg, peer, wanted_id=None, wanted_name=None)`
(`front_emu.py`, l. 1665) rend l'identité **unique** par connexion :

```python
# extrait de front_emu.identity_for
used = set(o.steam_id for o in FRONTS.values() if o is not s and o.steam_id)
base_id, base_name = wanted_id or cfg.steam_id, wanted_name or cfg.player_name
sid, name, k = base_id, base_name, 0
while sid in used:              # 2e client -> id+1, "Nom (2)" ; 3e -> id+2 ...
    k += 1
    sid = base_id + k
    name = "%s (%d)" % (base_name, k + 1)
```

Mesuré : `1111` → `1112` (nom `Joueur (2)`), puis `1113`… Les logs FrontEmu
affichent `[MEME steam_id que N autre(s) client(s) : identite decalee]`.

## 2. Suites de validation (fichiers + rôle)

| Suite | Fichier | Ce qu'elle prouve | Port interne |
|---|---|---|---|
| Backend 8 services | `smoke_backend_services.py` | les 8 servicers répondent (Account, Data, External, GameManager, Matchmaking, Party, Reward EndOfGame + Reconcile) | éphémère |
| LAN 2 clients | `smoke_lan.py` | 2 clients : login, salons, `create_lobby`, `ready`, `start_game`, **même `create_game_response`**, `GameData` à 2 armées | 10198 |
| Party 3 joueurs | `smoke_party.py` | invitation A→B, A→C, groupes de 2 puis 3, `PartyDisbandedNotification`, notification à la déconnexion du chef | 10195 |
| Salon | `smoke_lobby.py` | `create_lobby_response` **non vide** (sinon `NullReferenceException` côté client) | 10199 |
| Actions de salon | `smoke_lobby_actions.py` | `update_member` (rôle/slot), `promote_host`, `kick_member`, ré-invitation, isolement 1v1↔2v2 | 10199 |
| Capacité de salon | `smoke_lobby_capacity.py` | 1v1 plafonné à 2, 2v2 plafonné à 4, promotion de l'hôte restant, dissolution + `DISBANDED` | 10196 |

## 3. Résultats mesurés (2026-11-09)

```text
smoke_backend_services.py   RESULTAT : 9/9 services verifies
smoke_lan.py                TEST LAN : OK
                            client1 (1111) et client2 (1112) recoivent le meme
                            create_game_response 'lan-game-1' 127.0.0.1:10198 ;
                            GameData : armee 0 = 'Joueur (2)' (1112) alliance 0,
                            armee 1 = 'Joueur' (1111) alliance 1
smoke_party.py              TEST PARTY : OK
                            groupe A+B (2 membres), A+B+C (3 membres),
                            B et C notifies (front_receiver correct), A non ;
                            B notifie apres la deconnexion du chef
smoke_lobby.py              TEST SALON : OK
                            CreateLobbyResponse statut=1, membre='Hote',
                            droits_hote=[0..6], 4 reponses dont update_lobby_state
smoke_lobby_actions.py      TEST ACTIONS SALON : OK
                            role_slot=1 pour l'invite ; echange hote<->invite
                            slots [1,0] ; exclusion refusee au non-hote ; hote
                            transfere ; exclu notifie (KICKED) ; 2v2 n'affecte
                            plus l'ancien 1v1
smoke_lobby_capacity.py     TEST CAPACITE SALON : OK
                            1v1 plafonne a 2 ; B promu hote apres le depart de A ;
                            dissolution + DISBANDED ; 2v2 plafonne a 4 ;
                            armees 0/2=alliance 0, 1/3=alliance 1
```

## 4. Recettes

Serveur interne (chaque suite démarre son propre FrontEmu éphémère) :

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
$py = 'C:\Users\lego37\AppData\Local\Programs\Python\Python311\python.exe'
& $py -u smoke_backend_services.py     # 9/9
& $py -u smoke_lan.py                  # TEST LAN : OK
& $py -u smoke_party.py                # TEST PARTY : OK
& $py -u smoke_lobby.py                # TEST SALON : OK
& $py -u smoke_lobby_actions.py        # TEST ACTIONS SALON : OK
& $py -u smoke_lobby_capacity.py       # TEST CAPACITE SALON : OK
```

Contre un FrontEmu **déjà lancé** (ex. `lancer_battle_aces.ps1 -Force`,
port 10148), ajouter `--externe` aux suites salon/party/LAN.

Hôte **Unity réel** + invités simulés (partie personnalisée) :

```powershell
# 1) lancer le jeu (FrontEmu sur 10148)
cd 'E:\Battle Aces (Beta)\work\serveur\frontemu'
powershell -NoProfile -ExecutionPolicy Bypass -File lancer_battle_aces.ps1 -Force
# 2) dans l'UI : PARTIE PERSONNALISEE -> creer un salon 2v2
# 3) trois invites rejoignent le salon de l'hote, se declarent prets
& $py -u smoke_custom_guest.py --port 10148 --count 3 --mode 2 --hold 90
# 4) l'hote clique LANCER UNE PARTIE
```

`smoke_custom_guest.py` se connecte au FrontEmu avec le même `steam_id` que
l'hôte, se fait décaler par `identity_for`, rejoint le salon existant et se
déclare prêt. Les invités n'ouvrent pas de canal `GameConnection` : leurs
armées restent inactives, mais le **salon et le lancement** sont validés de bout
en bout avec un vrai client Unity comme hôte.

## 5. Points d'entrée pour étendre

| Objectif | Où |
|---|---|
| Démarrer un FrontEmu multi-clients | `front_emu.py --port 10148 --bind 0.0.0.0` |
| Forcer une identité (test) | `identity_for(..., wanted_id=, wanted_name=)` |
| Ajouter une règle de salon | `front_emu.py`, section « SALONS (partie personnalisee) » |
| Ajouter un service backend | `backend_services.py`, ajouter un `*Servicer` + `add_to_server` |
| Rejouer les tests | suites §2 (aucune dépendance au jeu lancé pour `--interne`) |

## 6. Dépendances et contraintes

- Les suites `--interne` démarrent un serveur éphémère : **pas besoin** que le
  jeu tourne ; elles n'écrivent que des logs.
- Les ports 10195/10196/10198/10199 sont réservés aux suites ; 10148 au jeu.
- `smoke_custom_guest.py` exige un FrontEmu **externe** et un salon déjà ouvert
  dans l'UI.
- La progression/le rating sont **reconstruits** (backend retail absent) : les
  valeurs (mmr 1500, progression vide) sont celles de `BackendState`.

## 7. Limites (prouvées)

| Limite | Pourquoi | Conséquence |
|---|---|---|
| Deux **vraies** instances Unity avec deux comptes Steam | un seul compte Steam disponible dans l'environnement ; deux instances Unity d'un même build partagent le même `steam_api64`/dossier utilisateur | validé à la place par 2–4 clients gRPC distincts **et** un hôte Unity réel (`smoke_custom_guest`) ; le backend ne dépend pas du nombre d'instances |
| Invités `smoke_custom_guest` sans `GameConnection` | le script ne lance pas de client de jeu | salon/lancement prouvés ; la **simulation** à 2 joueurs humains n'est pas exercée (dépend de `GameService`, voir [`02_game.md`](02_game.md)) |
| Matchmaking réel (MMR/région/latence) | règles absentes du contrat protobuf | file et `create_game_notification` prouvés ; les **règles** restent une reconstruction |

Voir aussi [`../../LEDGER/04_points_ouverts.md`](../../LEDGER/04_points_ouverts.md).