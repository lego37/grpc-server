# 06 — Recettes reproductibles

**Rôle** : commandes et procédures exactes. Départ :
`E:\Battle Aces (Beta)\work\serveur\analysis`.

---

## 1. Inventorier

```powershell
python -u _asm_types.py                         # 13 types -> _asm_types.txt
python -u il2cpp_disasm.py 0x1807CE4A0 0x1807CE680 0x1807CFA50 0x1807CEEC0 > _dis_asm.txt
```

## 2. Prouver le post-process colorblind

```powershell
python -u il2cpp_disasm.py 0x1807CE4A0 0x1807CE680
```

Attendu : `Shader.Find("HDRPSamples/ColorblindFilter")`, message d'erreur,
`SetFloat("_Intensity")`, `EnableKeyword("_TYPE_*")`.

## 3. Reproduire le post-process

```csharp
[VolumeComponentMenu("Post-processing/Custom/Colorblindness")]
public sealed class Colorblindness : CustomPostProcessVolumeComponent, IPostProcessComponent
{
    public ClampedFloatParameter intensity = new(0.5f, 0f, 1f);
    public colorblindness_Types_Parameter Type = new(colorblindness_Types.Protanopia);

    Material _mat;
    public override void Setup()
    {
        var sh = Shader.Find("HDRPSamples/ColorblindFilter");
        if (sh == null) { Debug.LogError("...unable to load."); return; }
        _mat = new Material(sh);
    }
    public override void Render(CommandBuffer cmd, HDCamera cam, RTHandle src, RTHandle dst)
    {
        _mat.SetFloat("_Intensity", intensity.value);
        // EnableKeyword selon Type
        HDUtils.Blit(cmd, src, dst, _mat);
    }
    public override bool IsActive() => _mat != null && intensity.value > 0f;
    public override void Cleanup() => CoreUtils.Destroy(_mat);
}
```

## 4. Reproduire un script de scène

```csharp
public class CustomizeHighlightColor : MonoBehaviour
{
    public Color selectionColor;
    void Start() => SetColor();
    void OnValidate() => SetColor();
    void SetColor() { /* appliquer selectionColor */ }
}
```

## 5. Vérifications

```powershell
python -u _audit_roadmap_types.py --types-file _asm_types.txt   # 13, 0 absent
python -u _check_ui_links.py --root 'E:\Battle Aces (Beta)\work\Documentation'
python -u _check_fences.py
```

---

## 6. Voir aussi

- [`08_verifications.md`](08_verifications.md)
- [`02_colorblindness.md`](02_colorblindness.md)