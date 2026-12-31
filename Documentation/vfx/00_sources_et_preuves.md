# 00 — Sources, outils et preuves

**Rôle** : dire d'où vient chaque affirmation VFX, comment la revérifier, et
pourquoi les montages/ébauches existants ne sont pas des sources.

---

## 1. Les sources

| # | Source | Chemin | Contenu | Limite |
|---:|---|---|---|---|
| S1 | Code managé décompilé | `work\DiffableCs\RGame\Uncapped\` | événements, managers, systèmes | corps souvent vides |
| S2 | Assets Unity | `unity\ripped_2026_2_0_0\ExportedProject\Assets\` | prefabs, `.vfx`, matériaux, events | export aplati |
| S3 | Désassemblage natif | `GameAssembly.dll`, `names_index.tsv`, `il2cpp.json` | vrai corps des méthodes | RVAs parfois aliasés |
| S4 | Catalogue Addressables | `serveur\analysis\_catalog_guid_addr.tsv`, `assets_map.json` | adresse ↔ GUID ↔ bundle | 1 098 entrées VFX |
| S5 | Scènes | `RGame1v1.unity`, `RGame2v2.unity`, `RGameMenuScene.unity`, ... | composants `VisualEffect` | export 2026 |
| S6 | Données d'événements | `EventCollectionTable.asset`, `*-Events-*.asset` | `UnitStateEvent`, `VisualEffectEventConfig` | YAML sérialisé |

---

## 2. Outils

Tous dans `E:\Battle Aces (Beta)\work\serveur\analysis\`.

| Outil | Usage |
|---|---|
| `il2cpp_disasm.py` | désassemblage natif annoté |
| `asm_tool dump` | IL managé (`RGame.dll` de `cpp2il_il_recovery`) |
| `_il2cpp_type_refs.py` | qui référence un `TypeInfo` |
| `_catalog_guid_addr.tsv` | catalogue Addressables |
| `assets_map.json` | asset → bundle |
| `_check_ui_links.py` | liens relatifs |

### 2.1 Adresse native

`VA = 0x180000000 + RVA`. Exemple : `VisualEffectManager.PlayGlobalVisualEffect`
RVA `3c0e4b0` → VA `0x183C0E4B0`.

### 2.2 Piège des noms

Une même VA peut être partagée par plusieurs méthodes (*identical code
folding*). Vérifier le nom **et** le corps ; pour les setters triviaux, l'IL
tranche (voir [`../warpath/00_sources_et_preuves.md`](../warpath/00_sources_et_preuves.md) §2.3).

---

## 3. Preuves des faits majeurs

| Fait | Preuve | Où |
|---|---|---|
| 1 098 entrées VFX | `_catalog_guid_addr.tsv` (filtre `/VFX/`) | S4 |
| 123 graphes `.vfx` | extension des entrées | S4 |
| `VisualEffectManager` | `VisualEffectManager.cs` + `0x183C100F0`/`0x183C0DCC0` | S1/S3 |
| création des managers | `RGameSingleton..ctor` `0x183DEA900` | S3 |
| `InstancedVFXSystem` | `InstancedVFXSystem.cs` + `0x183C28130` | S1/S3 |
| `TracerSystem` | `TracerSystem.cs` + `0x183C5E090` | S1/S3 |
| `SpraySystem` | `SpraySystem.cs` + `0x183C4DDC0` | S1/S3 |
| `EmoteSystem` | `EmoteSystem.cs` + `0x183C22D20` | S1/S3 |
| `EventCollectionTable` 34 assets | YAML (34 `EventConfigAsset`) | S6 |
| scènes 173 `VisualEffect` | `!u!2083052967` par scène | S5 |
| `TracerEffectEventConfig.CreateEventHandle` = `NotImplementedException` | `0x183E98A00` | S3 |
| `MaterialPropertyEffectComponent` | `MaterialPropertyEffectComponent.cs` | S1 |

---

## 4. Ne pas faire confiance aux ébauches

| Idée reçue | Réalité |
|---|---|
| « un VFX = un prefab » | un VFX est une **référence** dans un `EventConfigAsset` |
| « `VisualEffectManager` crée les VFX » | il **pool** et **joue** ; le déclencheur est `EventRunner` |
| « les tracers sont des boucles » | `CreateEventHandle` lève `NotImplementedException` ; `Trigger` seulement |
| « `EventCollection` = un prefab » | c'est une **table** → `EventConfigAsset` Addressable |
| « les VFX UI sont des particules » | ce sont des `VisualEffect` + shaders `UI Particle *` |
| « les scènes de menu contiennent les VFX de jeu » | les VFX de map sont dans `RGame1v1/2v2/...` |
| « le catalogue est l'export » | le catalogue donne l'adresse **et** le bundle |

---

## 5. Vérifications rapides

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'

# inventaire
Select-String -Path '_catalog_guid_addr.tsv' -Pattern '/VFX/' | Measure-Object

# managers
python -u il2cpp_disasm.py 0x183C0DCC0 0x183C0E4B0 0x183C28130 0x183C5E090

# events
python -u il2cpp_disasm.py 0x183BE5670 0x183BE5720 0x183E98A00

# assets
Select-String -Path '_catalog_guid_addr.tsv' -Pattern 'EventCollectionTable|HQ-Events-Default'
```

---

## 6. Documents liés

- [README.md](README.md) — index.
- [01_cartographie_stack.md](01_cartographie_stack.md) — composants.
- [`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md) — shaders UI.
- [`../HDRP/06_hdrp_et_rendu.md`](../HDRP/06_hdrp_et_rendu.md) — rendu HDRP.