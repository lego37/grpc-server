# 04 — Infrastructure générée

**Rôle** : documenter les **3 types** générés par le compilateur Unity/DOTS
présents dans **chaque assembly**. Ils ne sont pas du code de jeu et ne doivent
**pas** être édités.

Constat : `_audit_roadmap_types.py "(global)"` voit **15** `MonoScriptData` et
**51** `__StaticArrayInitTypeSize` (un par assembly) — d'où 77 occurrences pour
seulement 13 noms uniques.

---

## 1. `MonoScriptData`

`internal struct MonoScriptData` dans
`UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs`
(`[GeneratedCode("Unity.MonoScriptGenerator.MonoScriptInfoGenerator", null)]`).

| Offset | Champ | Type |
|---:|---|---|
| `0x0` | `FilePathsData` | `byte[]` |
| `0x8` | `TypesData` | `byte[]` |
| `0x10` | `TotalTypes` | int |
| `0x14` | `TotalFiles` | int |
| `0x18` | `IsEditorOnly` | bool |

Rôle : décrit les **scripts Mono** contenus dans l'assembly (chemins, types) pour
l'éditeur Unity. Généré à la compilation ; sans effet au runtime.

## 2. `__StaticArrayInitTypeSize=<N>`

`private struct __StaticArrayInitTypeSize=<N>` dans
`<PrivateImplementationDetails>.cs`.

Ce sont des **structs vides** dont la seule fonction est de représenter la
**taille** d'un tableau statique initialisé par le compilateur (`N` = taille en
octets). Un par taille distincte utilisée. Générés ; aucune logique.

## 3. `__JobReflectionRegistrationOutput__<hash>`

`[DOTSCompilerGenerated] internal class __JobReflectionRegistrationOutput__<hash>`
(Burst/Unity Jobs).

```csharp
public static void CreateJobReflectionData();
[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
public static void EarlyInit();
```

Rôle : enregistre les **données de réflexion des jobs** Burst/DOTS au
chargement des assemblies (`AfterAssembliesLoaded`). Un type par assembly
contenant des jobs (`RGame`, `ALINE`, `MagicaClothV2`, `Unity.Collections`,
`Unity.RenderPipelines.HighDefinition.Runtime`, `Unity.Splines`, ...).

---

## 4. Pourquoi un seul type suffit à la couverture

L'audit compte les **occurrences** (un par assembly), mais la documentation
nomme le type **une fois** : les 15 `MonoScriptData` et les 51
`__StaticArrayInitTypeSize` sont **le même type** répété. Documenter le nom
couvre toutes les occurrences (matching mot entier).

## 5. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `MonoScriptData` champs | prouvé | `UnitySourceGeneratedAssemblyMonoScriptTypes_v1.cs` |
| structs vides `__StaticArrayInitTypeSize=N` | prouvé | `_PrivateImplementationDetails_.cs` |
| `__JobReflectionRegistrationOutput` (`EarlyInit`) | prouvé | `RGame/__JobReflectionRegistrationOutput__13868...cs` |
| 15 + 51 occurrences | prouvé | `_audit_roadmap_types.py "(global)"` |

**État** : complet.

---

## 6. Voir aussi

- [`services/02_fullscreen_et_infra.md`](services/02_fullscreen_et_infra.md)
- [`../LEDGER/02_erreurs_a_ne_pas_repeter.md`](../LEDGER/02_erreurs_a_ne_pas_repeter.md)