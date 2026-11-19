# Replay et spectateur

**But** : documenter la **pile replay/spectateur** du client retail `37822`,
en complétant la documentation existante : les **3 types** qui n'étaient pas
couverts (`SpectatorPlaybackScalar`, `SpectatedPlayerOption`,
`UIObserverContent`) et l'articulation de toute la chaîne.

**Périmètre** :

- **types nouveaux** (3) : `SpectatorPlaybackScalar`, `SpectatedPlayerOption`
  (classe imbriquée de `UIInGameReplayController`), `UIObserverContent` ;
- **types liés déjà documentés ailleurs** (rappel, non dupliqués) :
  `Replay`, `ReplayFrameAllocator`, `GamePb.Replay`,
  `UIInGameReplayController`, `LockedSpectatorCamera`,
  `SpectatorCameraSettings`, `SpectatorPlaybackSettings`, `PlaybackContext`.

**Renvois essentiels** (ne pas dupliquer) :

- format `.rep`, création, stockage, décodage :
  [`../HDRP/10_replays.md`](../HDRP/10_replays.md) ;
- classe `Replay` managée, machine à états, overlay :
  [`../RGame/09_replay.md`](../RGame/09_replay.md) ;
- fonctions de replay : [`../RGame/fonctions/07_replay.md`](../RGame/fonctions/07_replay.md).

**Avertissement de méthode** : `RGame.dll` exporté a des **corps IL vides**.
Toute affirmation de comportement vient du désassemblage de
`GameAssembly.dll`, de `il2cpp.json` ou des dumps managés. Voir
[`00_sources_et_preuves.md`](00_sources_et_preuves.md).

**Faits structurants** :

1. `SpectatorPlaybackScalar.GetScaledValue(playbackSpeed)` (`0x183DE1290`) :
   si `UseTruePlaybackScalingInSloMo` (`+0x14`) est vrai **et** la vitesse
   < 1, applique une mise à l'échelle **linéaire 1:1** ; sinon applique
   l'échelle **logarithmique** bornée par `LogScalar` (`[Range(0.05,1)]`).
2. `SpectatorPlaybackSettings` assemble 5 `SpectatorPlaybackScalar`
   (`SfxPitch`, `MusicPitch`, `AnimationPlaybackSpeed`, `VfxPlaybackSpeed`,
   `ReplayDistortion`) entre `MinPlaybackSpeed` et `MaxPlaybackSpeed`.
3. `SpectatedPlayerOption` est un **record** (`Name`, `ArmyId`, `IEquatable`)
   qui alimente la liste déroulante des joueurs spectatés
   (`UIInGameReplayController.UpdateDropdown`, `LiveState`).
4. `UIObserverContent.UpdateSpectatorCount()` (`0x183B76E60`) formate `"{0}"`
   avec le nombre de spectateurs et l'écrit dans un `TMP_Text`.
5. `LockedSpectatorCamera` suit une armée spectatée dans le replay
   (`UpdatePresentationCamera`, `PeekFrame`, `CachePresentationParameters`).

---

## 1. Index des fiches

| Fiche | Rôle | État |
|---|---|---|
| [00_sources_et_preuves.md](00_sources_et_preuves.md) | sources, outils, conventions | **complet** |
| [01_spectateur.md](01_spectateur.md) | scalar de lecture, sélection, caméra | **complet** |
| [02_replay_ui.md](02_replay_ui.md) | overlay replay + compteur de spectateurs | **complet** |
| [03_dependances_et_flux.md](03_dependances_et_flux.md) | dépendances et flux | **complet** |
| [04_recettes.md](04_recettes.md) | recettes reproductibles | **complet** |
| [05_pieges_et_limites.md](05_pieges_et_limites.md) | pièges et limites | **complet** |
| [06_verifications.md](06_verifications.md) | commandes et résultats | **complet** |
| [07_cartographie_entrees_contraintes.md](07_cartographie_entrees_contraintes.md) | cartographie, points d'entrée, contraintes | **complet** |
| [services/README.md](services/README.md) | index des 2 fiches de service | **complet** |
| [fonctions/README.md](fonctions/README.md) | index des 2 fiches de fonctions | **complet** |

---

## 2. Résumé en une page

```text
LECTURE (playback)
  SpectatorPlaybackSettings
    MinPlaybackSpeed / MaxPlaybackSpeed / 5 x SpectatorPlaybackScalar
  SpectatorPlaybackScalar.GetScaledValue(speed)   0x183DE1290
    - UseTruePlaybackScalingInSloMo && speed < 1 -> linéaire 1:1
    - sinon                                     -> log (LogScalar 0.05..1)

SÉLECTION DU JOUEUR SPECTATÉ
  UIInGameReplayController.UpdateDropdown
    -> SpectatedPlayerOption(Name, ArmyId) (record IEquatable)
  LiveState : Invalid=0, Live=1, ConsideredLive=2, Behind=3

CAMÉRA SPECTATEUR
  LockedSpectatorCamera
    SpectatorCameraSettings : SecondsToLookAhead, Min/MaxSecondsToTween,
                              ScreenDisplacementCutThreshold
    CachePresentationParameters ; UpdatePresentationCamera ; PeekFrame

UI
  UIInGameReplayController (overlay replay, déjà documenté)
  UIObserverContent.UpdateSpectatorCount  0x183B76E60 -> TMP_Text "{0}"

DONNÉES
  Replay / ReplayFrameAllocator / GamePb.Replay (voir RGame/09 + HDRP/10)
```

---

## 3. Avancement

| Livrable | État |
|---|---|
| Index + 8 fiches transverses | **complet** |
| 2 fiches de service (3 types) | **complet** |
| 2 fiches de fonctions | **complet** |
| Audit de couverture (3 types, 0 absent) | **complet** |

---

## 4. Conventions

- `VA = 0x180000000 + RVA`.
- **prouvé / observé / inféré / reconstruction** : aucune affirmation inférée.
- Les offsets (`+0x10`) sont ceux du dump managé (`Field offset`).