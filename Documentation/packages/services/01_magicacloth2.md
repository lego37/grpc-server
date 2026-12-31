# MagicaCloth2 (`MagicaClothV2`)

**Identité** : bibliothèque **MagicaCloth2** (`MagicaClothV2.dll`, 89 classes
`MonoScript`, 10 729 méthodes `MagicaCloth2` dans `GameAssembly.dll`) —
**prouvé** (assets).
**Sources** : `unity/ripped_2022_3_40f1/ExportedProject/Assets/Plugins/MagicaClothV2.dll` ;
bundles `7109ff76…` (Kraken) et `778345ca…` (RecallShocker) ; `_lot22_magica.txt`.

## 1. Rôle et frontière

Simuler un **tissu** (vêtement, cape, câbles) sur les unités, en **simulation
GPU/CPU Burst** indépendante du `Cloth` d'Unity. La bibliothèque **possède** la
simulation, les contraintes et les colliders de tissu ; elle **ne possède pas**
le rendu (SkinnedMeshRenderer) ni le gameplay.

Le jeu l'utilise **sans une seule ligne de C#** : tout est configuré dans les
prefabs d'unités.

## 2. Cartographie

### 2.1 Classes posées (5 classes / 21 instances)

| Classe | Instances | Rôle |
|---|---:|---|
| `MagicaCloth` | 5 | simule un `SkinnedMeshRenderer` (ou une ligne de bones) |
| `MagicaSettings` | 5 | réglages globaux de simulation (lissage, mise à jour) |
| `MagicaCapsuleCollider` | 5 | collider capsule attaché à un bone |
| `MagicaSphereCollider` | 3 | collider sphère |
| `MagicaWindZone` | 3 | vent (direction/force) appliqué au tissu |

`GameObject` observés : `Magica Cloth`, `Magica Settings`, `Magica Wind Zone`,
`Magica Capsule Collider (crystal_R / mCrystal_M / crystal_L)`,
`Magica Sphere Collider (Root_M)`.

### 2.2 Emplacements

| Bundle | `AssetBundle.name` | Unités |
|---|---|---|
| `7109ff765ba1e87e7028140b1bca99c6.bundle` | `d3048c00c54852b168f9d5b9aec6e08e.bundle` (74 assets) | **Kraken** |
| `778345ca1f1c553d31efe497853950ef.bundle` | `bdd045e80f25807cb9c7fc67a63c79c2.bundle` (121 assets) | **RecallShocker** |

Prefabs concernés : `Assets/RGame/Content/Units/Combat Units/Kraken/Kraken_Prefab.prefab`,
`Assets/RGame/Content/Units/Combat Units/RecallShocker/RecallShocker_Prefab.prefab`.

### 2.3 Configuration sérialisée (prouvée depuis l'asset)

`MagicaCloth.serializeData` (`ClothSerializeData`), extrait de
`Kraken_Prefab.prefab` :

| Champ | Valeur |
|---|---|
| `clothType` | `1` (Mesh Cloth) |
| `rootBones` | 2+ `PPtr` vers des bones |
| `connectionMode` | `0` |
| `rotationalInterpolation` / `rootRotation` | `0.5` / `0.5` |
| `updateMode` | `0` |
| `gravity` / `gravityDirection` | `0.0` / `(0, -1, 0)` |
| `damping.value` | `0.05` |
| `radius.value` | `0.02` |
| `inertiaConstraint.worldInertia` | `1.0` |
| `inertiaConstraint.movementSpeedLimit` | `5.0` (actif) |
| `inertiaConstraint.rotationSpeedLimit` | `720.0` (actif) |
| `inertiaConstraint.teleportDistance` / `teleportRotation` | `0.5` / `90.0` |
| `tetherConstraint.distanceCompression` | `0.8` |
| `stablizationTimeAfterReset` | `0.1` |
| `cullingSettings.cameraCullingMode` | `30` |
| `normalAxis` | `1` |

`serializeData2` porte les profils de collision/simulation avancés.

## 3. Flux d'exécution

```
[Asset] Kraken_Prefab.prefab contient :
   MagicaSettings (global) + MagicaCloth (tissu) + MagicaCapsuleCollider /
   MagicaSphereCollider (colliders de bones) + MagicaWindZone (vent)

[Runtime] MagicaManager (singleton de la lib) :
   OnEnable d'un MagicaCloth -> enregistre le SkinnedMeshRenderer + les bones
   Update (selon MagicaSettings.updateMode) -> ClothProcess -> simulation
   MagicaWindZone -> pousse WorldWindDirection dans la simulation
```

`MagicaSettings` définit la cadence (par frame / par intervalle) et le
`UpdateMode` global ; c'est lui qui décide si la simulation tourne sur le thread
principal ou en job Burst.

## 4. Dépendances

| Fonction | Module | Attend | Produit |
|---|---|---|---|
| `MagicaCloth.Update` | `MagicaCloth2` | `SkinnedMeshRenderer`, bones, colliders | sommets déformés |
| `MagicaCapsuleCollider` / `MagicaSphereCollider` | `MagicaCloth2` | `Transform` d'un bone | collision |
| `MagicaWindZone` | `MagicaCloth2` | — | `WorldWindDirection` |
| `MagicaSettings` | `MagicaCloth2` | — | cadence/lissage globaux |
| (rendu) | `UnityEngine.SkinnedMeshRenderer` | mesh animé | mesh affiché |

**Aucune** dépendance depuis `RGame.dll` : le package ne dialogue pas avec le
gameplay.

## 5. Points d'entrée

| Objectif | Où |
|---|---|
| habiller une nouvelle unité | ajouter les 5 composants au prefab `X_Prefab.prefab`, référencer le `SkinnedMeshRenderer` dans `MagicaCloth.serializeData.sourceRenderers` / `rootBones` |
| régler globalement | `MagicaSettings` (un par prefab) |
| ajouter un collider | `MagicaCapsuleCollider` / `MagicaSphereCollider` sur un bone |
| piloter par code | possible mais **non fait** dans ce build : `MagicaCloth` expose `SerializeData`, `Build()`, `ResetCloth()` |

## 6. Contraintes

- **Aucune référence C#** : le tissu ne peut pas être activé/désactivé par la
  logique de jeu ; il suit le prefab.
- Les `sourceRenderers` observés sont **vides** sur le `MagicaCloth` du dessus
  (le tissu agit alors sur les `rootBones` chaînés) — vérifier le rendu cible
  avant de modifier.
- Coût GPU/CPU : le tissu n'est justifié que sur 2 unités (Kraken, RecallShocker).
- Dépend de `Unity.Burst`/`Unity.Collections` (jobs).

## 7. Exemples techniques

```csharp
// Reproduire sur un prefab (Unity) — aucun code de jeu requis
var go = new GameObject("Magica Cloth");
var cloth = go.AddComponent<MagicaCloth>();      // MagicaCloth2.MagicaCloth
var data = cloth.SerializeData;
data.clothType = ClothProcess.ClothType.MeshCloth;
data.sourceRenderers.Add(theSkinnedMeshRenderer);
data.rootBones.Add(rootBoneTransform);
data.gravityDirection = Vector3.down;
data.damping.value = 0.05f;
data.radius.value    = 0.02f;
data.inertiaConstraint.worldInertia = 1f;
go.AddComponent<MagicaWindZone>();
go.AddComponent<MagicaSettings>();

// Forcer une reconstruction après modification :
cloth.BuildCloth();
```

## 8. Recettes

```powershell
python -u _lot22_locations.py MagicaClothV2
python -u _lot22_magica_dump.py     # config serialisee
python -u _bundle...                # voir 07_recettes.md R3
```

## 9. Preuves et état

| affirmation | niveau | preuve |
|---|---|---|
| 5 classes / 21 instances posées | **prouvé** | `_audit_prefab_scripts.json` → `attached` |
| emplacements Kraken / RecallShocker | **prouvé** | `_lot22_bundles_clean.txt` (`m_Container`) |
| config `serializeData` de `MagicaCloth` | **prouvé** | `_lot22_magica.txt` (lecture UnityPy) |
| 0 référence C# | **prouvé** | `_lot22_asm_refs.py MagicaClothV2` → 0 |
| assembly compilée | **observé** | `find_group.py MagicaCloth2` → 10 729 méthodes |

**État** : complet.
