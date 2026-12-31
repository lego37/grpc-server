# 11 — Dépendances et points d'entrée (IA, navigation, collisions)

**But** : répondre à deux questions pour ce domaine — *de quoi dépend quoi* et
*où intervenir* pour modifier ou étendre le comportement — avec les symboles,
adresses et conséquences. Les détails d'algorithme restent dans les fiches
[01](01_architecture_ia.md) à [10](10_annexe_enums.md) et
[`fonctions/`](fonctions/README.md).

**Niveau** : **prouvé** (exports, adresses, ordre des systèmes, format des
messages) ; les points marqués *limite* renvoient à
[09_etat_et_limites.md](09_etat_et_limites.md).

---

## 1. Graphe de dépendances

```text
                     ┌──────────────────────────────┐
                     │  GameAssembly.dll (IL2CPP)   │
                     │  RGame : FSM, GameData, AI   │
                     └───────┬──────────────┬───────┘
                             │ P/Invoke     │ protobuf / flatbuffer
                             ▼              ▼
        ┌────────────────────────┐   ┌─────────────────────────────┐
        │   Simulation.dll       │   │  aiprogram.dll              │
        │   monde ECS, 41 syst.  │◄──┤  7 systèmes IA (SimFrame →  │
        │   SimStep / SimProcess │   │  SimCommand)                │
        └───────┬────────────────┘   └──────────┬──────────────────┘
                │                               │ (utilitaires flous)
                │                               ▼
                │                    ┌──────────────────────┐
                │                    │  fuzzylogicai.dll    │
                │                    │  (non chargée en jeu)│
                │                    └──────────────────────┘
                ▼
        ┌───────────────────────────────────────────────┐
        │ données d'entrée : MapMeta (.cells),          │
        │ UnitDefinition → EntityConfig, GlobalConfig   │
        └───────────────────────────────────────────────┘
```

| Module | Fournit au domaine | Consommé par | Preuve |
|---|---|---|---|
| `Simulation.dll` | monde déterministe, 41 systèmes, `SimStep`, `SimProcessMsg`, `SimGetMapFrame`, `SimGetSimFrameBuffer` | client (`GameAssembly.dll`) | [01 §3](01_architecture_ia.md), [`../HDRP/12_exports_simulation.md`](../HDRP/12_exports_simulation.md) |
| `aiprogram.dll` | 7 systèmes IA, `AIInit`/`AICreateWorld`/`AIStep`/`GetAIInputAction`/`AIUpdateRule` | `Simulation.dll` via `InputActions` | [`fonctions/13_ai_native.md`](fonctions/13_ai_native.md) |
| `fuzzylogicai.dll` | utilitaires d'inférence floue | **non chargée en partie** : la logique est dans `aiprogram` | [`02_moteur_fuzzy.md`](02_moteur_fuzzy.md), [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) §1.3 |
| `GameAssembly.dll` | construit `GameData`, pousse `SimFrame`, lit `MapFrame` | les deux DLL natives | [01 §4](01_architecture_ia.md) |
| `MapMeta` + `PathfindTexture` | cellules de navigation (`.cells` généré) + `CellSize` Q32.32 | `SystemPathfind`, `SystemPathing`, collisions | [`04_pathfinding.md`](04_pathfinding.md) §2 |
| `UnitDefinition` | stats, `Footprint`, flags, `EntityConfig` | tous les systèmes de mouvement/combat | [`../HDRP/04`](../HDRP/04_unites_et_donnees.md), [`../HDRP/13`](../HDRP/13_unites_addressables.md) |

### 1.1 Ce que le domaine **ne** dépend pas

- **Pas de `UnityEngine.Transform`** dans la simulation : positions en Q32.32
  ([`fonctions/00_math_fixed.md`](fonctions/00_math_fixed.md)). La présentation
  lit le résultat, elle ne le produit pas.
- **Pas de `fuzzylogicai.dll`** à l'exécution : l'inférence floue effective est
  compilée dans `aiprogram.dll`.
- **Pas de réseau** : l'IA ne dialogue pas avec le front ; elle produit des
  `InputAction` locaux ([`06_flux_commandes_et_authoring.md`](06_flux_commandes_et_authoring.md) §3).

---

## 2. Ordre de dépendance à l'exécution

```text
AIInit                      (tables globales IA)
  └─ AICreateWorld(mapFrame)                ← MapFrame de Simulation.dll
       └─ par tick :
            AIUpdateSimFrame(SimFrame)      ← observation
            AIStep(gameTimeMS)              → 7 systèmes
            GetAIInputAction(armyId)        → InputActions
                 └─ SimProcessMsg(buffer)   → composants de simulation
                      └─ SimStep(dt = 0.025) → 41 systèmes
```

**Règle** : `AIStep` avant `GetAIInputAction` ; `AIUpdateSimFrame` avant
`AIStep`. Appeler `GetAIInputAction` sans `AICreateWorld` crashe
([`fonctions/13`](fonctions/13_ai_native.md) §5).

---

## 3. Points d'entrée

Chaque ligne indique **où intervenir**, **ce que ça change** et **le risque**.

| Objectif | Point d'entrée | Effet | Risque / contrainte |
|---|---|---|---|
| Ajouter un système de simulation | tableau des 41 systèmes (ordre prouvé) | participe à chaque tick | **casse le déterminisme** : les replays d'un autre ordre divergent |
| Modifier le déplacement local | `SystemLocalSteering` + 8 sous-fonctions ([`fonctions/06`](fonctions/06_local_steering.md)) | trajectoires, évitement | les seuils de collision supposent l'ordre interne |
| Modifier le pathfinding | `PathfindService`, `SystemPathfind`, `SystemPathValidation` ([`04`](04_pathfinding.md)) | chemins, coûts | dépend des cellules et de `CellSize` (Q32.32) |
| Changer la grille d'une carte | `PathfindTexture` → `MapMeta.LoadMapData` (`0x3DBF660`) | navigabilité | en-tête `(int,int,long)` ; `.height.bytes` non lu |
| Ajouter un profil IA | assets de [`03_profils_et_assets_ia.md`](03_profils_et_assets_ia.md) | règles floues, poids | un profil mal formé fait crasher `aiprogram` |
| Ajouter une unité | `UnitDefinition` + `EntityConfig` ([`../HDRP/04`](../HDRP/04_unites_et_donnees.md)) | apparition, stats | invisible si non référencée par le convertisseur |
| Ajouter un ordre | `InputAction` → `SimProcessMsg` ([`06`](06_flux_commandes_et_authoring.md) §3–4) | nouvel ordre jouable/IA | respecter les 5 variantes d'`InputAction` |
| Instrumenter sans effet | `SystemCreateDebugView` (`0x1800AA390`) | labels, cercles | **aucun effet simulation** : isolable |
| Remplacer l'IA | `ISystem::Step` + `ArmySlot::serialize` ([`fonctions/13`](fonctions/13_ai_native.md) §6) | toute la couche décision | le monde IA est un ECS **séparé** (`0x23B48`) |

### 3.1 Exemple : pousser un ordre côté client

```csharp
// Prouvé : SimProcessMsg attend le protobuf InputActions sérialisé.
var actions = new InputActions();
actions.Items.Add(new InputAction {
    Frame = frame,
    PlayerId = armyId,
    ExecuteCommand = new ExecuteCommand {
        AbilityId = abilityId,
        Position = new Vec3 { X = x, Y = 0, Z = z },
        Target = targetEntityId,
    },
});
Simulation.ProcessMsg(actions);   // -> SimProcessMsg(handle, bytes, len)
```

Voir [`06`](06_flux_commandes_et_authoring.md) §3.1 pour les cinq variantes et
§4.1 pour `EntityCommands`/`SimCommand`.

### 3.2 Exemple : boucle IA minimale

```cpp
AIInit();
AICreateWorld(buf, size, &handle, mapFrame, mapFrameSize);
for (int t = 0; t < ticks; ++t) {
    AIUpdateSimFrame(handle, armyId, simFrame, simFrameSize);
    AIStep(handle, t * 50 /* ms */);
    GetAIInputAction(handle, armyId, out, outSize);   // -> SimProcessMsg
}
```

---

## 4. Contraintes dures

| Contrainte | Valeur | Conséquence si ignorée |
|---|---|---|
| Format des positions | **Q32.32** (`fmath::Fixed`, 64 bits) | divergence, overflow silencieux |
| Pas de simulation | `dt = 0.025 s` (40 Hz) | vitesse fausse, replays désynchronisés |
| Ordre des 41 systèmes | figé par le tableau d'insertion | déterminisme rompu |
| Ordre des 7 systèmes IA | perception → flou → défuzzification → commandes | décisions incohérentes |
| Monde IA séparé | `0x23B48` octets, slots armée `0x30` à `+0x238C8` | accès croisés invalides |
| DLL natives | `Battle Aces_Data/Plugins/x86_64/`, sans import CRT | chargement impossible |
| `fuzzylogicai.dll` | **non chargée en partie** | chercher la logique au mauvais endroit |

---

## 5. Pièges de dépendance

1. **Ne pas confondre `Simulation.dll` et `aiprogram.dll`** : deux ECS distincts,
   communication unidirectionnelle.
2. **Un système ajouté change tous les replays** : l'ordre fait partie du contrat
   de déterminisme, pas d'un détail d'implémentation.
3. **`MapFrame` est un flatbuffer**, pas un tableau brut : le lire à l'offset
   « évident » donne des cellules fausses.
4. **Les assets d'IA ne sont pas des `ScriptableObject` Unity** : ce sont des
   arbres sérialisés consommés par `aiprogram`.

---

## 6. Preuves

| Affirmation | Preuve |
|---|---|
| Exports et signatures `aiprogram` | table d'exports + [`fonctions/13`](fonctions/13_ai_native.md) §1 |
| Ordre des 7 systèmes IA | `0x18007A410` → `0x18007A668` |
| Ordre des 41 systèmes de simulation | [`../systems/02_contrat_et_ordre.md`](../systems/02_contrat_et_ordre.md) §4.2 |
| `SimProcessMsg` = protobuf `InputActions` | [`06`](06_flux_commandes_et_authoring.md) §4 |
| `dt = 0.025` | [`05_collisions.md`](05_collisions.md) §horloge |
| `fuzzylogicai.dll` non chargée | [`../HDRP/02_simulation_native.md`](../HDRP/02_simulation_native.md) §1.3 |

---

## 7. Voir aussi

- [`01_architecture_ia.md`](01_architecture_ia.md) — exports, `AIManager`, boucle native
- [`06_flux_commandes_et_authoring.md`](06_flux_commandes_et_authoring.md) — `InputAction` → `SimCommand`
- [`09_etat_et_limites.md`](09_etat_et_limites.md) — ce qui reste *limite* et pourquoi
- [`fonctions/README.md`](fonctions/README.md) — une fiche par système natif