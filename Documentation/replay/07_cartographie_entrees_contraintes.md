# 07 — Cartographie, points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-16 (sections 1.3, 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris des fiches
`01`–`03` et des fiches liées ; aucune affirmation nouvelle.

**Niveau** : `prouvé` (désassemblage `GameAssembly.dll`).

---

## 1. Cartographie de la stack

| Couche | Composants | Détail |
|---|---|---|
| Assembly | `RGame` (`Uncapped`, `Uncapped.UI`) | 3 types nouveaux + types liés |
| Amont | `Simulation`, `Replay`, `ReplayFrameAllocator`, `LockedSpectatorCamera` | lecture déterministe |
| UI | `UIInGameReplayController`, `UIObserverContent`, `TMP_Text` | overlay in-game |
| Données | `GamePb.Replay`, `.rep`, `SimFrameComponentBuffers` | frames enregistrées |

**Types du lot** :

| Type | Rôle |
|---|---|
| `SpectatorPlaybackScalar` | mise à l'échelle d'une vitesse de lecture (linéaire/log) |
| `SpectatedPlayerOption` | record `Name`/`ArmyId` (`IEquatable`) pour la liste des joueurs |
| `UIObserverContent` | compteur de spectateurs (`TMP_Text`) |

**Types liés (non dupliqués)** : `Replay`, `ReplayFrameAllocator`,
`GamePb.Replay`, `UIInGameReplayController`, `LockedSpectatorCamera`,
`SpectatorCameraSettings`, `SpectatorPlaybackSettings`, `PlaybackContext`.
Voir [`../HDRP/10_replays.md`](../HDRP/10_replays.md),
[`../RGame/09_replay.md`](../RGame/09_replay.md),
[`../RGame/fonctions/07_replay.md`](../RGame/fonctions/07_replay.md).

---

## 2. Points d'entrée

| Objectif | Point d'entrée | Preuve |
|---|---|---|
| Changer la vitesse de lecture | `SpectatorPlaybackScalar.GetScaledValue(playbackSpeed)` `0x183DE1290` ; champ `UseTruePlaybackScalingInSloMo` (`+0x14`), `LogScalar` (`[Range(0.05,1)]`) | [`01_spectateur.md`](01_spectateur.md) |
| Configurer les 5 scalaires | `SpectatorPlaybackSettings` (`SfxPitch`, `MusicPitch`, `AnimationPlaybackSpeed`, `VfxPlaybackSpeed`, `ReplayDistortion`), bornes `Min/MaxPlaybackSpeed` | [`01_spectateur.md`](01_spectateur.md) |
| Peupler la liste des joueurs | `UIInGameReplayController.UpdateDropdown` → `SpectatedPlayerOption(Name, ArmyId)` | [`01_spectateur.md`](01_spectateur.md) |
| Suivre un joueur à la caméra | `LockedSpectatorCamera.UpdatePresentationCamera` / `PeekFrame` / `CachePresentationParameters` | [`01_spectateur.md`](01_spectateur.md) |
| Afficher le nombre de spectateurs | `UIObserverContent.UpdateSpectatorCount()` `0x183B76E60` → `TMP_Text` `"{0}"` | [`02_replay_ui.md`](02_replay_ui.md) |
| Lire/instancier un replay | voir `Replay` / `ReplayFrameAllocator` (renvois ci-dessus) | [`03_dependances_et_flux.md`](03_dependances_et_flux.md) |

---

## 3. Contraintes

1. **Déterminisme** : un replay est une suite d'**actions scriptées** rejouées
   par la simulation ; aucune commande utilisateur n'est nécessaire. La lecture
   doit rester déterministe (mêmes frames).
2. **Échelle de temps** : `UseTruePlaybackScalingInSloMo` ne s'applique qu'aux
   vitesses `< 1` ; sinon échelle logarithmique bornée `LogScalar` ∈ [0.05, 1].
3. **Overlay in-game** : `UIInGameReplayController` est un overlay, pas un écran
   de sélection (aucun `ReplayBrowser`/`LoadReplayFromFile` dans le build).
4. **UI** : `UIObserverContent` écrit dans un `TMP_Text` ; mise à jour sur le
   thread principal Unity.
5. **IL2CPP / stubs** : corps réels dans `GameAssembly.dll` ; `RGame.dll` exporté
   = stubs.
6. **Version** : Unity `2022.3.40f1`.

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 3 types, 0 absent | `_replay_types.txt` → 3 |
| Formule de scaling | `01_spectateur.md` (`0x183DE1290`) |
| Compteur de spectateurs | `02_replay_ui.md` (`0x183B76E60`) |
| État | **complet** |