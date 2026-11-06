# 09 — VFX UI et shaders

**Rôle** : documenter les VFX et effets de l'interface : emotes 3D/2D, VFX UI,
shaders de particules UI et effets d'opacité.

Preuves : `EmoteDisplayVM.cs`, `UIEmoteDisplay.cs`, `UIFadeEffect.cs`,
catalogue (`Shaders/UI Particle *`, `Assets/RGame/Content/VFX/UI/*`),
[`../ui_menus/shaders/`](../ui_menus/shaders/README.md).

---

## 1. Emotes dans l'UI

`EmoteDisplayVM` (voir [07](07_decals_sprays_et_emotes.md)) joue un
`VisualEffectAsset` sur `_vfxPlayer` :

```csharp
private VisualEffect _vfxPlayer;        // +0x80
private VisualEffectAsset _vfx;         // +0xA0
private void UpdateVfx(AssetReferenceT<VisualEffectAsset> vfxReference);
```

Le `VisualEffectAsset` est chargé par Addressables (`AssetReferenceT`), puis
assigné au `VisualEffect` du prefab d'emote. `UIEmoteDisplay` gère deux
ensembles (`_selfAllianceEmotes`, `_enemyAllianceEmotes`) pour afficher l'emote
de chaque armée.

Assets :

- `Assets/RGame/Content/VFX/UI/VFX_UI_SparkeTest.prefab`
  (`d108fd20fed5beb43a09e64454a7f8a7`) ;
- emotes cosmétiques : `Assets/RGame/Content/.../*Emote*` (voir
  [`../cosmetiques/08_emotes_et_sprays.md`](../cosmetiques/08_emotes_et_sprays.md)).

---

## 2. Shaders `UI Particle *` (legacy)

Le build contient 9 shaders de particules UI :

| Adresse | Rôle |
|---|---|
| `Shaders/UI Particle Add` | additif |
| `Shaders/UI Particle AddMultiply` | additif × texture |
| `Shaders/UI Particle AddSmooth` | additif lissé |
| `Shaders/UI Particle Alpha Blend` | alpha classique |
| `Shaders/UI Particle Blend` | blend paramétrable |
| `Shaders/UI Particle Multiply` | multiplicatif |
| `Shaders/UI Particle MultiplyDouble` | multiplicatif ×2 |
| `Shaders/UI Particle Premultiply Blend` | prémultiplié |
| `Shaders/UI Particle VertexLit Blended` | éclairé par les sommets |

Ce sont des shaders de `ParticleSystem` (legacy) utilisés par quelques effets
UI ; le gameplay utilise `VisualEffect` (VFX Graph).

---

## 3. `UIFadeEffect`

```csharp
public class UIFadeEffect : MonoBehaviour
{
    private float _uiFadeSpeed;      // +0x20
    private CanvasGroup _canvasGroup; // +0x28
    private bool _uiVisibility;       // +0x30
    public bool UIVisibility { get; set; }
    private void UpdateUIVisibility();  // alpha du CanvasGroup
}
```

Effet d'apparition/disparition d'un panneau (pas un VFX Graph) : change
`CanvasGroup.alpha` à `_uiFadeSpeed`.

---

## 4. Shaders UI « plein écran » liés au VFX

Ces shaders sont documentés dans `ui_menus/shaders/` et réutilisés par les VFX :

| Shader | Fiche | Lien VFX |
|---|---|---|
| `SG_UIHologram` | [`../ui_menus/shaders/03_sg_ui_hologram.md`](../ui_menus/shaders/03_sg_ui_hologram.md) | bruit `_Hologram_Noise` = `scanline_distorted.png` |
| `SG_UI_Portrait` | [`../ui_menus/shaders/04_sg_ui_portrait.md`](../ui_menus/shaders/04_sg_ui_portrait.md) | portraits animés |
| `SG_UIBlur` | [`../ui_menus/shaders/02_sg_ui_blur.md`](../ui_menus/shaders/02_sg_ui_blur.md) | flou d'arrière-plan |
| `UI Glow` | [`../ui_menus/shaders/07_ui_glow.md`](../ui_menus/shaders/07_ui_glow.md) | halo |
| `SG_UIMinimap` | [`../ui_menus/shaders/05_sg_ui_minimap.md`](../ui_menus/shaders/05_sg_ui_minimap.md) | fog of war |

---

## 5. Flux UI

```text
EmoteSignal
  -> EmoteSystem.TriggerEmote
     -> UIEmoteDisplay.Show
        -> EmoteDisplayVM.Show
           -> UpdateVfx(VisualEffectAsset) -> _vfxPlayer.Play()
           -> UpdateAnimation / UpdateMaterial
```

Le VFX UI est **local** : il vit dans le prefab du VM, pas dans
`VisualEffectManager` (sauf pour les impacts d'emote).

---

## 6. Pièges

| Piège | Réalité |
|---|---|
| `UI Particle *` = VFX Graph | ce sont des shaders de `ParticleSystem` legacy |
| emote UI = texte seul | `EmoteDisplayVM` joue aussi un `VisualEffectAsset` |
| `UIFadeEffect` = VFX | c'est un fade de `CanvasGroup` |
| `VFX_UI_SparkeTest` = gameplay | c'est un prefab de test UI |
| oublier de libérer l'`AssetReference` | fuite mémoire Addressables |

## 7. Vérifications

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
Select-String -Path '_catalog_guid_addr.tsv' -Pattern 'UI Particle|/VFX/UI/'
python -u il2cpp_disasm.py 0x183C22D20
```

Voir aussi : [07_decals_sprays_et_emotes.md](07_decals_sprays_et_emotes.md),
[`../ui_menus/shaders/README.md`](../ui_menus/shaders/README.md).