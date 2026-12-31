# 00 — Sources, outils et preuves

**Rôle** : dire d'où vient chaque affirmation Steam, comment la revérifier, et
pourquoi les montages existants ne sont pas une source.

---

## 1. Les sources

| # | Source | Chemin | Contenu | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `work\DiffableCs\RGame\` + `RGame\Facepunch.Steamworks.Win64\` | wrappers RGame + API Facepunch | corps souvent vides |
| S2 | Build livré non modifié | `E:\Battle Aces (Beta)\default\` | `steam_api64.dll` Valve, absence de `steam_appid.txt` | pas de PDB |
| S3 | Désassemblage natif | `GameAssembly.dll`, `names_index.tsv`, `il2cpp.json` | vrai corps des méthodes | RVAs parfois aliasés |
| S4 | Protos générés | `RGame.Generated` | `PlayerSeasonalProgression`, `Progression*`, `CommonPb.Reward` | pas de logique |
| S5 | Journaux réels | `%USERPROFILE%\AppData\LocalLow\Uncapped Games\Battle Aces\Player.log`, `serveur\frontemu\` | identité, ticket, inventaire | dépend de la session |
| S6 | Montage de test | `E:\Battle Aces (Beta)\relay\` (shim), `SmartSteamEmu` | amis, App ID forcé | **artefact, pas retail** |

---

## 2. Outils

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis\`.

| Outil | Usage |
|---|---|
| `asm_tool dump` | IL managé (Cecil) |
| `il2cpp_disasm.py` | désassemblage natif annoté |
| `_il2cpp_type_refs.py` | qui référence un `TypeInfo` |
| `_check_ui_links.py` | liens relatifs des docs |
| `unity_bindy_dump.py` | liaisons Bindy |

Sondes (non versionnées) : `sig.py`, `splitdis.py`.

### 2.1 Adresse native

`VA = 0x180000000 + RVA`. Exemple : `SteamInventory.Init` RVA `3e7e6f0` → VA
`0x183E7E6F0`.

### 2.2 Piège des RVAs aliasés

`names_index.tsv` contient des entrées avec des RVAs **faux** (méthodes
génériques partagées ou HDRP). Exemple : `BattlePassRuntime.Init` RVA `845f80`
pointe en réalité `DecalSystem.set_Handle`. **Toujours vérifier** que
`il2cpp_disasm.py <VA>` affiche le bon nom avant de citer une adresse.

---

## 3. Preuves des faits majeurs

| Fait | Preuve | Où |
|---|---|---|
| binding Facepunch | assembly `Facepunch.Steamworks.Win64` | S1 |
| DLL Valve livrée | `default\steam_api64.dll` 298 384 o | S2 |
| App ID `2820350` | `RGameConsts.SteamApplicationId` | S1 |
| abonnements d'`Init` | `SteamInventory.Init` (`0x183E7E6F0`) | S3 |
| pump | `SteamInventory.RunCallbacks` (`0x183E7FCA0`) | S3 |
| login ticket | `FrontServerIntegration.SteamLoginAsync` | S1/S3 |
| inventaire | `OnSteamInventoryUpdated` (`0x183E80F10`), `UpdateInventoryFromSteam` (`0x183E85C60`) | S3 |
| générateurs | `RunSteamGenerator` (`0x183E8A060`) | S3 |
| craft | `CraftItems` (`0x183E84D10`) | S3 |
| doublons | `ConvertDuplicatesToCurrency` (`0x183E88B00`) | S3 |
| achat | `StartPurchase` (`0x183E85710`) | S3 |
| micro-txn | `OnSteamMicroTxnAuthorizationResponse` (`0x183E82560`) | S3 |
| remote storage | `UncappedSteamRemoteStorageSync` | S1 |
| rich presence | `SteamRichPresence` | S1 |
| amis | `UncappedSteamFriends` | S1 |
| watermark | `SteamUtil.ToWatermark` | S1 |

---

## 4. Ne pas faire confiance aux montages existants

| Montage / idée reçue | Réalité | Preuve |
|---|---|---|
| App ID `480` est celui du jeu | c'est un forçage du shim ; le retail est `2820350` | S2/S3 |
| le shim fait le matchmaking | il ne expose que des exports plats | S6 |
| CreamAPI est actif | c'est un reste ; la DLL chargée est le shim | S6 |
| SmartSteamEmu = Steam | il fournit une identité factice et **aucun ticket** | S6 |
| FrontEmu valide le ticket | il le journalise seulement | S5 |
| `frontemu` est l'implémentation de référence | c'est un **test incomplet** | S6 |
| le login debug prouve le chemin réel | il court-circuite tout | S5 |
| l'inventaire est local | il vient de Steam | S1 |

**Règle** : toute affirmation Steam doit être retrouvée dans S1–S6 (le build
`default` prime sur le dossier de travail).

---

## 5. Vérifications rapides

```powershell
# DLL livrée
Get-Item 'E:\Battle Aces (Beta)\default\steam_api64.dll' | Select Length,LastWriteTime
Get-ChildItem 'E:\Battle Aces (Beta)\default' -Filter 'steam_appid.txt'

# App ID
Select-String -Path 'E:\Battle Aces (Beta)\work\DiffableCs\RGame\Uncapped\RGameConsts.cs' -Pattern 'SteamApplicationId'

# abonnements
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u il2cpp_disasm.py 0x183E7E6F0 | Select-String 'add_'
```

---

## 6. Documents liés

- [README.md](README.md) — index.
- [`../reseau_et_steam/06_steam_et_relais.md`](../reseau_et_steam/06_steam_et_relais.md) — shim, SmartSteamEmu.
- [`../../serveur/steam_emu/README_FR.md`](../../serveur/steam_emu/README_FR.md) — émulateur.