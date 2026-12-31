# 18 — `FixedRotationSystem`

**Identité** : `Uncapped.Systems.FixedRotationSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/FixedRotationSystem.cs`.
**Niveau** : **prouvé**.

**Interfaces** : `IGameplaySystem`, `IUpdateGameSystem`.

**Adresses** : constructeur `0x183C24440`, `Add` `0x183C245A0`,
`Update` `0x183C24640`, `Reset` `0x183C24840`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il applique les **rotations fixes** (tourelles de bâtiments, pièces orientées)
aux transforms, une fois par frame de rendu.

Il **possède** : `_buildingRotationComponentBuffer`
(`List<FixedRotationComponent>`).
Il **ne possède pas** : le calcul de l'angle (composant), la simulation.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_buildingRotationComponentBuffer` | `List<FixedRotationComponent>` |

`FixedRotationComponent` (dans `Uncapped`) porte la rotation cible et le
transform.

---

## 3. Flux d'exécution

### 3.1 Constructeur — `0x183C24440`

```text
FixedRotationSystem(deps):
    _buildingRotationComponentBuffer = new List<FixedRotationComponent>()
    // abonnement via Action<FixedRotationComponent> (preuve : TypeInfo dans le ctor)
```

L'enregistrement se fait par un délégué `Action<FixedRotationComponent>` injecté
par `IGameDependenciesProvider` (le composant s'auto-enregistre).

### 3.2 `Add` — `0x183C245A0`

Ajoute le composant à la liste s'il n'y est pas déjà.

### 3.3 `Update` — `0x183C24640`

```text
Update():
    pour chaque composant de _buildingRotationComponentBuffer:
        transform.rotation = composant.Rotation   // rotation fixe
```

Aucune dépendance à la simulation : la rotation est statique.

### 3.4 `Reset` — `0x183C24840`

`Clear()` la liste (`Clear(Array, int, int)` via `jmp 0x1835C1AC0`).
Les composants doivent se ré-enregistrer.

---

## 4. Dépendances

`FixedRotationComponent`, `IGameDependenciesProvider` (délégué d'enregistrement),
`Transform`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| ajouter une pièce fixe | `FixedRotationComponent` sur le prefab |
| changer la rotation | le composant lui-même |
| réinitialiser | `Reset` puis ré-enregistrement |

---

## 6. Contraintes

- **Liste non thread-safe** : `Update` itère la liste pendant que `Add` peut la
  modifier (même thread en pratique).
- **Pas de tri** : l'ordre est l'ordre d'enregistrement.
- **Reset** : vide la liste ; sans ré-enregistrement, plus aucune rotation.

---

## 7. Exemples techniques

```csharp
// le composant s'enregistre via le délégué fourni par les dépendances
fixedRotationSystem.Add(component);
```

---

## 8. Recettes

**Observer** : une tourelle de bâtiment garde son orientation initiale malgré la
simulation.

**Reproduire** : liste de `(Transform, Quaternion)`, appliquer en `Update`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| `Update` applique la rotation | prouvé | `0x183C24640` |
| `Reset` vide la liste | prouvé | `0x183C24840` |
| enregistrement | prouvé | délégué `Action<FixedRotationComponent>` construit dans le ctor et affecté via `IGameDependenciesProvider` (slot `0x24`) ; seule méthode compatible de la classe : `Add` |

**État** : complet.