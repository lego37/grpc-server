# 03 — `Init`, `GetSystem<T>`, `SetTimeScale`

**Rôle** : comportement des trois méthodes d'accès de `RGameInstance`.
**Niveau** : **prouvé**.

---

## 1. `Init` — `0x183DE1390`

```csharp
public void Init(UnitManager unitManager, Simulation simulation,
                 ServiceManager serverManager)
{
    UnitManager   = unitManager;              // +0x20
    Simulation    = simulation;               // +0x10
    ServerManager = serverManager;            // +0x18
    _simFrames    = simulation.SimFrames;     // +0x80 ← [simulation+0x148]
}
```

**Preuves** : stores `[r11+0x10/0x18/0x20]`, lecture `[rax+0x148]`.

**Piège** : `_simFrames` est un **snapshot de référence** ; si `Simulation`
recrée sa collection, `_simFrames` devient périmé.

---

## 2. `GetSystem<T>` — `0x181583420`

```csharp
T ISystemAccessor.GetSystem<T>()
{
    foreach (IGameplaySystem s in _gameplaySystems)   // +0x88
        if (s is T t) return t;
    return default;
}
```

**Preuves** : `TypeInfo:Func<IGameplaySystem, bool>` et le prédicat
`<>c__57<T>.<GetSystem>b__57_0` (test `is T`), parcours de `[rsi+0x88]`.

**Piège** : renvoie la **première** implémentation. Deux systèmes qui
implémentent la même interface de requête rendent le second inaccessible par ce
chemin.

---

## 3. `SetTimeScale` — `0x183DE3A00`

```csharp
public void SetTimeScale(float scale)
{
    _presentationTime.TimeScale = scale;      // +0xB0 → +0x10
}
```

Corps complet (prouvé) :

```asm
0x183DE3A00  sub rsp, 0x28
0x183DE3A04  mov rax, [rcx+0xB0]
0x183DE3A0B  test rax, rax
0x183DE3A0E  je  0x183DE3A1A
0x183DE3A10  movss [rax+0x10], xmm1
0x183DE3A15  add rsp, 0x28
0x183DE3A19  ret
0x183DE3A1A  call 0x1805E46F0      ; NullReferenceException
```

**Aucune propagation** : `TimeSystem` ne reçoit rien. Pour propager, il faut
publier `GameSpeedChangedSignal`.

---

## 4. `HandleApplicationQuit` — `0x183DE2C00`

```csharp
public void HandleApplicationQuit()
{
    ServiceManager.HandleApplicationQuit();       // 0x183E57B60
    Simulation.StopSimThread();                   // 0x183E61140
    Simulation.DestroySimulationWorld();          // 0x183E64D00
    HDRenderPipeline.PreRenderDecal -= ...;       // 0x184AAC9A0
    RenderTexture.Release();                      // 0x1850939C0 (Dispose)
    VariableRegister.Instance.OnChanged -= ...;   // ×2
}
```

**Preuve** : `stop sim thread`, `destroy simulation world`, retrait
`PreRenderDecal`, `remove_OnChanged`.

---

## 5. `LoadPlayerAssets` / `UnloadPlayerAssets`

`LoadPlayerAssets(SimPlayer)` (`0x183DE2DF0`) charge les assets cosmétiques du
joueur : sprite, `CosmeticItemAssetReference`, `CosmeticEmoteAssetReference`,
`CosmeticItemAssetReferenceAnimation`, portrait material
(`TryGetPortraitEmotionMaterialAssetReference`), puis
`UnitManager.PrewarmUnitPool(player)`.

`UnloadPlayerAssets` (`0x183DE3520`) fait l'inverse.

**Preuves** : `TryGetSpriteAssetReference`, `PrewarmUnitPool`
(`0x183C06270`), `TypeInfo` cosmétiques.

---

## 6. Vérifications

```powershell
python -u il2cpp_disasm.py 0x183DE1390 0x181583420 0x183DE3A00 0x183DE2C00
```

---

## 7. Voir aussi

- [`../02_contrat_et_ordre.md`](../02_contrat_et_ordre.md)
- [`../03_dependances_et_services.md`](../03_dependances_et_services.md)