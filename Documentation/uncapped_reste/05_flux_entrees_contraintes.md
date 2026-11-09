# 05 — Flux, points d'entrée et contraintes

**Rôle** : synthèse transversale du lot LOT-23 (sections 1.4, 1.6 et 1.7 du
[contrat](../LEDGER/00_contrat_de_documentation.md)). Faits repris de
[`01_cartographie.md`](01_cartographie.md) et des 8 fiches de service.

**Niveau** : `observé` pour la nature des types (stub `DiffableCs`) ; `prouvé`
pour les comportements listés en `01` §3. Aucune mention inférée.

---

## 1. Flux d'exécution

Ces 276 types n'ont **pas de flux propre** : ce sont des briques passives
(structs/classes/enums/attributs) appelées par les domaines propriétaires. Le
flux réel est donc celui du domaine citant :

```text
Boot (RGameInit)
  -> tables / config / services (LOT-01..22)
       -> types Uncapped restants (utilitaires, config, collections, composants)
            -> appelant (systems/, ui_menus/, RGame/, ...)
```

**Règle de lecture** : pour connaître le flux d'un type, ouvrir la fiche de
service correspondante (`services/01`–`08`) qui cite les fichiers de jeu
appelants, puis la fiche du domaine propriétaire.

---

## 1bis. Dépendances

| Type (famille) | Dépend de (assembly) | Utilisé par |
|---|---|---|
| utilitaires `RGame.Util` | `RGame.Util` | tous les domaines |
| constantes `RGame.Const` | `RGame.Const` | config, UI, gameplay |
| `VariableRegister`/`IReaderWriter` | `RGame.VariableRegister` | options, TOML, CLI |
| collections / component buffers | `RGame.Collections` | systèmes (LOT-02) |
| interfaces | `RGame.Interfaces` | services, UI |
| types `RGame` A–Z | `RGame` | systèmes, UI, réseau, replay |
| types `Assembly-CSharp` | `Assembly-CSharp` | présentation / options |

Aucun de ces types n'est un point d'entrée autonome : il est appelé par le
domaine propriétaire listé dans `01_cartographie.md` §3.

---

## 2. Points d'entrée

Les points d'entrée sont les **membres publics** de chaque type, documentés
type par type dans les fiches de service :

| Objectif | Fiche | Contenu |
|---|---|---|
| Trouver un type par assembly | [`services/01`](services/01_rgame_util.md) … [`services/04`](services/04_assembly_csharp.md) | `RGame.Util`, `RGame.Const`, `RGame.VariableRegister`, `RGame.Collections`, `RGame.Interfaces`, `Assembly-CSharp` |
| Trouver un type `RGame` par initiale | [`services/05`](services/05_rgame_a_f.md) … [`services/08`](services/08_rgame_t_z.md) | déclaration, champs + offset, signatures |
| Connaître l'usage d'un type | [`01_cartographie.md`](01_cartographie.md) §3 | fichiers citants + présence `il2cpp.json` |
| Vérifier un comportement | [`01_cartographie.md`](01_cartographie.md) §3 | liste des types effectivement désassemblés |

**Ce qui n'est pas un point d'entrée** : le nom du type. Un type `observé` n'a
pas de comportement prouvé ; ne pas en déduire une fonction.

---

## 3. Contraintes

1. **Preuve = contrat, pas comportement** : le stub `DiffableCs` prouve la
   déclaration, les champs et les signatures ; la nature est `observé`. Le
   comportement n'est `prouvé` que pour les types désassemblés (`01` §3).
2. **Namespace catch-all** : `Uncapped` agrège **7 assemblies** ; toujours
   préciser l'assembly (`RGame`, `RGame.Util`, ...) pour éviter les faux amis.
3. **Doublons** : deux `ObjectiveFramework`, deux `Replay`, `ClusterComponent` vs
   `SpatialClusterComponent` — vérifier le namespace et l'assembly.
4. **IL2CPP / stubs** : `RGame.dll` exporté = stubs ; les corps réels sont dans
   `GameAssembly.dll`.
5. **Version** : Unity `2022.3.40f1`, IL2CPP.
6. **Pas d'inférence** : ne jamais conclure un comportement depuis un nom ; le
   convertir en `observé` ou le désassembler.

---

## 4. Preuves et état

| Affirmation | Preuve |
|---|---|
| 276 types, 0 absent | `_audit_roadmap_types.py _lot23_*` → 276 |
| Répartition par assembly | [`01_cartographie.md`](01_cartographie.md) |
| État | **complet** |