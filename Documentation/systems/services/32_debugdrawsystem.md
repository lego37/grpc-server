# 32 — `DebugDrawSystem` (non enregistré)

**Identité** : `Uncapped.Systems.DebugDrawSystem`, `RGame`,
`DiffableCs/RGame/Uncapped/Systems/DebugDrawSystem.cs`.
**Niveau** : **prouvé** (méthodes et absence de site de construction).

**Interfaces** : `IGameplaySystem`, `IJobUpdate`.

**Adresses** : constructeur `0x183C1A110`, `RequestPopupText` `0x183C1A870`,
`Reset` `0x183C1A3E0`, `Dispose` `0x183C1A320`,
`DebugDrawPopupText` `0x183C1A430` (`[Conditional]`),
`UpdateSteps` `0x186AF170` (**vide**), `MaxSteps` `0x1806F7190`.

**État** : **complet**.

---

## 1. Rôle et frontière

Il permet de **demander des textes de debug** (popups 3D) via
`DebugDrawPopupTextSignal`. Le dessin effectif est conditionné aux builds
éditeur/développement.

Il **possède** : `_popupTextData`.
Il **ne possède pas** : le dessin natif (`SimDebugData`, `DrawingManager`), les
commandes de debug de la simulation.

---

## 2. Cartographie

| Offset | Champ | Type |
|---:|---|---|
| `+0x10` | `_popupTextData` | `PopupTextData` |

`PopupTextData` : `List<...>` de textes/positions, avec une durée de vie.

---

## 3. Flux d'exécution

```text
DebugDrawSystem(deps):                  // 0x183C1A110
    _popupTextData = new PopupTextData()

RequestPopupText(DebugDrawPopupTextSignal signal):   // 0x183C1A870
    _popupTextData.Add(signal)

IJobUpdate.UpdateSteps(step, lastStep): // 0x186AF170 = VIDE
    // aucun travail par frame

[Conditional("UNITY_EDITOR")][Conditional("DEVELOPMENT_BUILD")]
DebugDrawPopupText():                   // 0x183C1A430
    // dessine les textes, supprimé en retail
```

> **Fait prouvé** : `UpdateSteps` est un **corps vide** partagé
> (`0x186AF170`). Le système n'a donc **aucun effet par frame** ; il ne sert
> qu'à stocker les demandes, et le dessin est compilé hors du retail.

### 3.1 `Reset` — `0x183C1A3E0`

Vide `_popupTextData`.

### 3.2 `Dispose` — `0x183C1A320`

Libère les données de popup.

---

## 4. Dépendances

`PopupTextData`, `DebugDrawPopupTextSignal`.

---

## 5. Points d'entrée

| Objectif | Point |
|---|---|
| demander un popup | `PostSignal(new DebugDrawPopupTextSignal { ... })` |
| activer le dessin | build dev/éditeur uniquement |
| vider | `Reset` |

---

## 6. Contraintes

- **Non enregistré** : `InitSystems` ne le construit pas ; sans instanciation
  manuelle, `RequestPopupText` n'existe pas.
- **`UpdateSteps` vide** : ce n'est pas un système de rendu par frame.
- **Retail** : `DebugDrawPopupText` est supprimé par `[Conditional]`.

---

## 7. Exemples techniques

```csharp
signalRouter.PostSignal(new DebugDrawPopupTextSignal { Text = "x", Position = p });
```

---

## 8. Recettes

**Observer** : impossible en retail (méthode supprimée). En build dev,
instancier le système manuellement et appeler `DebugDrawPopupText` depuis un
hook de rendu.

**Reproduire** : file de textes + durée de vie, dessin via `DrawingManager`.

---

## 9. Preuves et état

| Affirmation | Niveau | Preuve |
|---|---|---|
| non enregistré | prouvé | `InitSystems` (aucun `TypeInfo`) |
| `UpdateSteps` vide | prouvé | `0x186AF170` |
| dessin conditionnel | prouvé | attributs `[Conditional]` |
| aucun site de construction | prouvé (négatif) | `_il2cpp_type_refs.py --all DebugDrawSystem` : aucun `TypeInfo` référencé ; `InitSystems` ne le construit pas |

**État** : complet.