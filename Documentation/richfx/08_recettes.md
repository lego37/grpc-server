# 08 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier et extraire

```powershell
python -u _richfx_types.py                       # 60 types -> _richfx_types.txt
python -u _richfx_extract.py > _richfx_api.txt
python -u _richfx_table.py                       # -> _richfx_table.md
```

## 2. Prouver le chargement de shader

```powershell
python -u il2cpp_disasm.py 0x1807EA150 0x1807F3450 > _dis_richfx.txt
```

Attendu : `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")`
(`0x1849C8130`) ; `Shader.Find("Hidden/InanEvin/RichFX/GrayScale")`
(`0x185041F50`).

## 3. Écrire un nouvel effet

```csharp
[VolumeComponentMenu("Post-processing/Custom/MyEffect")]
public sealed class MyEffect : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    public ClampedFloatParameter intensity = new(0f, 0f, 1f);
    Material m_Material;

    public override void Setup() =>
        m_Material = CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/MyEffect");

    public override void Render(CommandBuffer cmd, HDCamera cam, RTHandle src, RTHandle dst)
    {
        m_Material.SetFloat("_Intensity", intensity.value);
        HDUtils.Blit(cmd, src, dst, m_Material, 0);
    }

    public override bool IsActive() => intensity.value > 0f;
    public override void Cleanup() => CoreUtils.Destroy(m_Material);
}
```

Puis ajouter le shader `Hidden/InanEvin/RichFX/MyEffect` (ShaderGraph/HLSL) et
un `Volume` qui référence l'effet.

## 4. Configurer un effet par asset

1. créer un `VolumeProfile` ;
2. y ajouter le composant d'effet ;
3. régler les paramètres (`threshold`, `intensity`, `tint`, ...) ;
4. affecter le profil à un `Volume` (global ou local).

## 5. Effet combiné

Créer un `Volume` contenant plusieurs effets (ex. `DirectionalBlur` +
`RGBSplit` + `Scanlines`) ; l'ordre est géré par le pipeline HDRP selon
`injectionPoint`.

## 6. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _richfx_types.txt   # 60, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py
```

---

## 7. Voir aussi

- [`10_verifications.md`](10_verifications.md)
- [`02_bloom_et_streaks.md`](02_bloom_et_streaks.md)