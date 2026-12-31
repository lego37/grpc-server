# 05 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier

```powershell
python -u _quest_types.py                # 20 types -> _quest_types.txt
python -u _quest_extract.py > _quest_api.txt
```

## 2. Prouver le comptage de quêtes

```powershell
python -u il2cpp_disasm.py 0x183DD6750 > _dis_quest.txt
```

Attendu : `QuestUtil.GetResultCount` → `TypeInfo:IQuestFilter`
(`0x186B57F80`).

## 3. Prouver le pooling d'alerte

```powershell
python -u il2cpp_disasm.py 0x183B24450
```

Attendu : `AlertContext.Create` → `TypeInfo:GenericPool<AlertContext>`
(`0x186AED6D0`).

## 4. Prouver les abonnements de l'AlertEventCreator

```powershell
python -u il2cpp_disasm.py 0x183B220F0
```

Attendu : `add_GameCreatedEvent` (`0x183E5FA90`),
`add_SimulationShutdownEvent` (`0x183E60230`).

## 5. Compter les quêtes d'un type

```csharp
var filter = questFilterManager.GetQuestFilter(QuestFilterType.ACTIVE);
int n = QuestUtil.GetResultCount(questRuntimeStates, filter);   // 0x183DD6750
```

## 6. Créer une alerte

```csharp
var ctx = AlertContext.Create(alertEvent,
                              new Vector3(x, y, z));   // 0x183B24450 (pool)
ctx.Type = AlertType.PingAttack;
ctx.Priority = AlertPriority.ImmediatePlay;
ctx.ShouldCreateMinimapPing = true;
ctx.ShouldCreateOnScreenPing = true;
ctx.ShouldAlertInScreen = true;
```

## 7. Réagir à l'UX adaptative

```csharp
public sealed class MyUxHandler : TailoredUXResponseHandler
{
    public override void Initialize() { /* abonner _activeResponse / _inactiveResponse */ }
    public override void Release() { }
}
```

## 8. Mettre à jour les fonds

```csharp
uiPlayerFunds.UpdateFunds(armyResources);   // 0x183EAE890
```

## 9. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _quest_types.txt   # 20, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py
```

---

## 10. Voir aussi

- [`07_verifications.md`](07_verifications.md)
- [`03_donnees_joueur.md`](03_donnees_joueur.md)