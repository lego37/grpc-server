# 12 — Recettes de reproduction

**Rôle** : recettes complètes, copiables, pour refaire les briques du deck. Chaque recette indique les prérequis, le code et la vérification.

Les recettes sont des **reconstructions** : elles ne prétendent pas être le code retail, mais respectent les contrats prouvés (slots 8+4, JSON `_units`/`_activeAbilities`, layers 5/10, etc.).

---

## Recette 1 — Modèle et sauvegarde

### Prérequis

- savoir où est le TOML (voir [04](04_persistance_et_comptes.md)).

### Code

```csharp
[Serializable] public struct IdRef { public uint _id; }

[Serializable]
public sealed class DeckData
{
    public string _name = "";
    public IdRef[] _units = new IdRef[8];
    public IdRef[] _activeAbilities = new IdRef[4];
}

[Serializable]
public sealed class DeckStorage
{
    public DeckData SelectedDeck;
    public List<DeckData> Decks = new();
}

public static class DeckIo
{
    public static DeckStorage Load(string tomlPath)
    {
        var doc = Toml.Parse(File.ReadAllText(tomlPath));
        if (!doc.TryGet("account", "decks", out var raw)) return new DeckStorage();
        return JsonUtility.FromJson<DeckStorage>(raw);
    }

    public static void Save(string tomlPath, DeckStorage storage)
    {
        var doc = Toml.Parse(File.ReadAllText(tomlPath));
        doc.Set("account", "decks", JsonUtility.ToJson(storage, false));
        File.WriteAllText(tomlPath, doc.ToString());
    }
}
```

### Vérification

- relire le TOML : `decks = "{\"SelectedDeck\":...}"` ;
- `JsonUtility.FromJson` doit retrouver 8 `_units` et 4 `_activeAbilities` ;
- `_id: 0` = slot vide.

---

## Recette 2 — Écran de deck minimal

### Prérequis

- `IDeckSelector` avec `SelectedDeck` et `DeckChanged` ;
- `GlobalConfig.DeckConfiguration` (8 flags) ;
- `UnitTable`/`UnitDefinition`.

### Code

```csharp
public sealed class DeckScreen : MonoBehaviour
{
    [SerializeField] DeckSlotView[] _slots = new DeckSlotView[8];
    [SerializeField] AbilitySlotView[] _abilities = new AbilitySlotView[4];
    [SerializeField] Button _play;

    IDeckSelector _selector;
    Deck Deck => _selector.SelectedDeck;

    void OnEnable()
    {
        _selector = Services.Get<IDeckSelector>();
        _selector.DeckChanged += Refresh;
        Refresh();
    }

    void OnDisable() => _selector.DeckChanged -= Refresh;

    void Refresh()
    {
        var layout = Services.Get<GlobalConfig>().DeckConfiguration.Deck;
        for (int i = 0; i < 8; i++)
            _slots[i].Bind(Deck, i, layout[i], Services.Get<UnitTable>());

        for (int i = 0; i < 4; i++)
            _abilities[i].Bind(Deck, i);

        _play.interactable = DeckUtil.IsValid(Deck, Services.Get<StaticGameData>(),
                                              Services.Get<AccountService>());
    }

    public void OnSlotClicked(int index)
    {
        var model = new SelectDeckUnitModel(index, Deck);
        Services.Get<IMenuFlowController>().TravelToScreen(
            new UILinkWithModel { PrefabKey = UiId.SelectDeckUnit, Model = model });
    }
}
```

```csharp
public sealed class DeckSlotView : MonoBehaviour
{
    [SerializeField] TMP_Text _name;
    [SerializeField] Image _icon;
    [SerializeField] GameObject _empty, _filled, _locked;

    public void Bind(Deck deck, int index, DeckSlotFlags flag, UnitTable units)
    {
        var id = deck.Units[index]._id;
        var unit = id == 0 ? null : units.GetElementByID(id)?.UnitDefinition;

        bool has = unit != null;
        _filled.SetActive(has);
        _empty.SetActive(!has);
        _locked.SetActive(has && (unit._deckSlotFlags & flag) == 0);
        _name.text = has ? unit.name : "";
        _icon.enabled = has;
    }
}
```

### Vérification

- 8 slots, 4 capacités ;
- slot verrouillé si flag incompatible ;
- bouton jouer inactif si `DeckUtil.IsValid` est faux.

---

## Recette 3 — Écran de sélection

Voir [07](07_ui_selection_unite.md) §7. Les points critiques :

- **1 colonne** pour un slot normal, **2** pour un wildcard
  (`128` → Foundry + AdvancedFoundry ; `256` → Starforge + AdvancedStarforge) ;
- `After ClearGrid` → `ForceRebuildLayoutImmediate` ;
- `EquipUnit` si vide, `SwapUnit` sinon ;
- `DeckSelector.SetDeck` après modification.

---

## Recette 4 — Unité 3D dans un slot UI

### Prérequis

- une caméra UI dont le `cullingMask` inclut le layer 5 ;
- un canvas world-space ou screen-space camera.

### Hierarchie

```text
Canvas
└─ Slot
   └─ 3DUnit (layer 5, z = -100)
      └─ UnitRoot
```

### Code

```csharp
public sealed class Slot3D : MonoBehaviour
{
    [SerializeField] Transform _unitRoot;
    [SerializeField] Render3DUnitConfig _config;

    Unit3DRenderer _renderer;
    UnitPreviewParameters _current;

    public void Init(UnitPoolManager pool, IStaticGameDataProvider data)
        => _renderer = new Unit3DRenderer(_unitRoot, _config, pool, data);

    public void Set(IntKey<UnitType> type, IntKey<CosmeticItem> armyColors)
    {
        var p = new UnitPreviewParameters { UnitType = type, ArmyColors = armyColors };
        if (p.Equals(_current)) return;
        _current = p;

        AssetMemoryExtension.LoadUnitAsset(
            type, data.StaticGameData, bucket: 1, null, armyColors,
            cache, _ => _renderer.RenderUnit(p));
    }
}
```

### Caméra

```csharp
uiCamera.cullingMask |= 1 << 5;
uiCamera.clearFlags = CameraClearFlags.Depth;
uiCamera.depth = 10;
```

### Vérification

- l'unité apparaît dans le slot, à la bonne échelle ;
- elle tourne avec la config `Rotation3DUIEnabled` ;
- elle disparaît si on retire le layer 5 du mask.

---

## Recette 5 — Hangar + RenderTexture

Voir [09](09_scene_hangar_et_preview_rt.md) §8. Points critiques :

- scène additive ;
- `UnitPreviewScene` sur un objet racine ;
- caméra mask `1 << 10`, near 30, far 80, cible RT ;
- RT 1024², format HDR, AA 4, sans mips, linéaire ;
- `LoadUnitAsset` puis `CheckDone` puis `RenderUnit`.

---

## Recette 6 — Charger une unité via Addressables

```csharp
async Task<Unit> LoadUnitAsync(IntKey<UnitType> type, Transform parent)
{
    var def = Services.Get<UnitTable>().GetElementByID(type._id).UnitDefinition;
    var handle = def.PrefabAsset.InstantiateAsync(parent);
    var go = await handle.Task;

    var unit = go.GetComponent<Unit>();
    unit.Initialize(Services.Get<StaticGameData>().GetEntityConfig(type));
    unit.SetCosmeticArmyColors(armyColors);
    unit.TriggerAnimationsForState(EntityState.Idle);
    return unit;
}
```

> Pour un rendu fidèle (sous-meshes, VFX, matériaux), utiliser `AssetMemoryExtension.LoadUnitAsset` + `UnitPoolManager` (voir [10](10_chargement_unites_3d.md)).

---

## Recette 7 — Import/export de deck

Deux options, toutes deux valides :

**A. Format retail (documenté)** — compatible avec les codes existants :

```csharp
string code = deck.ToHexString();        // "4B-19-14-49-25-C-8-B_9-1"
bool ok = other.LoadFromHexString(code); // parse + mute `other`
```

Voir la spécification complète dans
[`fonctions/03_serialisation_et_hex.md`](fonctions/03_serialisation_et_hex.md).

**B. Format versionné maison** — si vous voulez un format auto-descriptif :

```csharp
[Serializable]
public sealed class DeckCode
{
    public int version = 1;
    public uint[] units = new uint[8];
    public uint[] abilities = new uint[4];
}

public static string Encode(DeckData deck)
{
    var code = new DeckCode {
        units = deck._units.Select(u => u._id).ToArray(),
        abilities = deck._activeAbilities.Select(a => a._id).ToArray(),
    };
    return Convert.ToBase64String(
        System.Text.Encoding.UTF8.GetBytes(JsonUtility.ToJson(code)));
}

public static bool TryDecode(string text, out DeckCode code)
{
    try { code = JsonUtility.FromJson<DeckCode>(
              System.Text.Encoding.UTF8.GetString(Convert.FromBase64String(text)));
          return code != null && code.version == 1; }
    catch { code = null; return false; }
}
```

---

## Recette 8 — Diagnostic d'un écran vide

```text
1. Le deck est-il chargé ?            LocalDeckStorage.Load() non nul
2. SelectedDeck non vide ?            ClientDeckSelector.SelectedDeck
3. EditDeckScreen instancié ?         UIPoolManager.TakeByKey(3, 5)
4. EditDeckVM.Initialize appelé ?     UIObject.Initialize → IInitializeHandler
5. Les slots ont-ils un modèle ?      DeckVM.RefreshViewModel (8+4)
6. Le flag du slot est-il bon ?       GlobalConfig.DeckConfiguration.Deck[i]
7. L'unité est-elle débloquée ?       AccountService / EntitlementKey
8. Le 3DUnit est-il sur layer 5 ?     GameObject.layer
9. La caméra UI voit-elle le layer ?  m_CullingMask & 32
10. L'asset 3D est-il chargé ?        GetLoadedUnitAsset(unitType) != null
```

---

## Recette 9 — Diagnostic d'une unité 3D invisible

```text
1. UIUnit3DRenderer présent ?         composant sur 3DUnit
2. _unitRoot assigné ?                champ sérialisé
3. _renderConfig injecté ?            ClientGlobalConfig.UIRender3DUnitConfig
4. layer = 5 ?                        Render3DUnitConfig.Layer
5. caméra mask inclut 5 ?             32
6. z = -100 ?                         localPosition
7. LoadUnitAsset terminé ?            UnitLoadedResultCache.UnitFullyLoaded
8. UnitPoolManager a le prefab ?      GetLoadedUnitAsset
9. ShowUnit a tourné ?                ShowUnitAtEndOfFrame
10. pas de CleanupUnit après ?        ordre des appels
```

---

## Recette 10 — Diagnostic d'un aperçu Hangar vide

```text
1. HangarScene.asset.SceneAddress valide ?       GUID d5b7d7b2…
2. Addressables.LoadSceneAsync a réussi ?       handle.Status
3. UnitPreviewScene trouvé dans la scène ?      GetRootComponentFromScene
4. InjectAndCreate appelé ?                     menuDeps/gameDeps
5. Render Camera cullingMask = 1024 ?           1 << 10
6. targetTexture = UnitPreviewRT ?              GUID 86f2a700…
7. LoadUnitAsset terminé ?                      CheckDone
8. RenderUnit appelé ?                          TryShowContent
9. RawImage.texture = RT ?                      prefab
```

---

## 11. Voir aussi

- Modèle : [03_modele_de_donnees.md](03_modele_de_donnees.md)
- Persistance : [04_persistance_et_comptes.md](04_persistance_et_comptes.md)
- 3D UI : [08_apercu_3d_dans_ui.md](08_apercu_3d_dans_ui.md)
- Hangar : [09_scene_hangar_et_preview_rt.md](09_scene_hangar_et_preview_rt.md)
- Chargement : [10_chargement_unites_3d.md](10_chargement_unites_3d.md)
- Pièges : [13_pieges_et_limites.md](13_pieges_et_limites.md)