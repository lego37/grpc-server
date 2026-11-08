# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _cond_types.py                # 132 types -> _cond_types.txt
python -u _cond_extract.py > _cond_api.txt
python -u _cond_table.py                # -> _cond_table.md
python -u _cond_u8.py                   # conversions UTF-8
```

---

## 2. Prouver le combineur AND/OR

```powershell
python -u il2cpp_disasm.py 0x183BC31F0 0x183BC4140 > _dis_cond_logic.txt
```

Attendu : `GroupCondition.Evaluate` (`0x183BC31F0`) = `jmp 0x183BD1650`
(`EvaluateRequirement`) ; `NotCondition.Evaluate` (`0x183BC4140`) = `call
0x183BD1650`.

---

## 3. Prouver les conditions de label

```powershell
python -u il2cpp_disasm.py 0x183BD0D30 0x183BD12B0 > _dis_cond_labels.txt
```

Attendu : `CheckCurrentSimFrameLabelRequirement` (`0x183BD0D30`) → `call
0x183BD12B0` (`PassesSimFrameLabels`), avec
`IReadOnlySparseDataSet_Common<CachedLabelSet<UnitLabelType>>` et
`IReadOnlyComponentBuffer<CachedLabelSet<PresentationLabelType>>`.

---

## 4. Prouver le lien IA natif

```powershell
python -u il2cpp_disasm.py 0x183B972B0 > _dis_cond_labels.txt
```

Attendu : `AIManager.UpdateLabelBufferFromSim(LabelRegistryType)` →
`Simulation.TryUpdateSimLabelsBuffer` (`0x183E626D0`) → `TypeInfo:AIProgram`.

---

## 5. Prouver les exigences d'état

```powershell
python -u il2cpp_disasm.py 0x183BD9BA0 0x183BE4A60 0x183BE3F20 0x183BDA680
```

Attendu : `FromToStateRequirement.Evaluate` (`0x183BD9BA0`),
`ToStateRequirement.Evaluate` (`0x183BE4A60`),
`StateLabelRequirement.Evaluate` (`0x183BE3F20`),
`EventRequirementConditional.ResolveEventRequirement` (`0x183BDA680`).

---

## 6. Écrire une condition « au moins N unités de type X »

```csharp
[Serializable]
public sealed class AtLeastNUnits : Condition
{
    public uint ArmyId;                        // 0x18
    public IntKey<UnitType> UnitType;          // 0x1C
    public int RequiredCount;                  // 0x20

    public override bool Evaluate(EventContext context)
    {
        var sim = context.GameDependencies.Simulation;     // IGameDependenciesProvider
        int count = 0;
        // parcourir la frame courante (IReadOnlySimFrameComponentBuffers)
        // et compter les entités vivantes de ArmyId et UnitType
        return count >= RequiredCount;
    }

    public override bool FetchContextValue(IContextValue value, EventContext ctx)
        => false;
}
```

## 7. Combiner « (A OU B) ET NON C »

```csharp
var group = new GroupCondition
{
    Conditions = new Condition[]
    {
        new SelfLabelCondition { PresentationLabelFilter = filterA },  // AND (défaut)
        new NotCondition { Condition = new Condition[] { conditionC } },
    },
};
bool ok = group.Evaluate(ctx);       // EvaluateRequirement 0x183BD1650
```

`NotCondition` inverse ; pour un OU, mettre `LogicOperator = LogicOperator.OR`
sur les conditions concernées.

## 8. Filtrer sur un label de présentation

```csharp
var filter = new PresentationLabelFilter();
filter.RequiredLabels = new[] { new IntKey<PresentationLabel>(7) };
var cond = new SelfLabelCondition { PresentationLabelFilter = filter };
bool ok = cond.Evaluate(ctx);        // SelfLabelCondition.Evaluate 0x183BC6E10
```

## 9. Résoudre une exigence depuis une table

```csharp
var cond = new EventRequirementConditional
{
    EventRequirementFromTable = new IntKey<EventRequirementElement>(12),
};
var element = cond.ResolveEventRequirement();   // 0x183BDA680
bool meet = element.MeetRequirement(ctx);       // IEventRequirementMonitor
```

## 10. Pousser les labels au moteur IA

```csharp
var simulation = ...;
var labelType = LabelRegistryType.UnitLabel;   // ou autre
aiManager.UpdateLabelBufferFromSim(labelType); // 0x183B972B0
```

## 11. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _cond_types.txt   # 132, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py                                       # odd_fences 0
```

---

## 12. Voir aussi

- [`04_points_entree_et_extensions.md`](04_points_entree_et_extensions.md)
- [`08_verifications.md`](08_verifications.md)
- [`10_conditions_par_domaine.md`](10_conditions_par_domaine.md)
