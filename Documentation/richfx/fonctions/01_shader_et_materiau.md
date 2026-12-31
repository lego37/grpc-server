# fonctions/01 — Chargement du shader et du matériau

**Rôle** : prouver comment un effet RichFX obtient son matériau.
**État** : **complet**.

---

## 1. Deux chemins prouvés

| Effet | Chaîne | Preuve |
|---|---|---|
| `BloomStreak` | `CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/BloomStreak")` | `0x1807EA150` |
| `GrayScale` | `Shader.Find("Hidden/InanEvin/RichFX/GrayScale")` (`0x185041F50`) + `new Material(shader)` (`0x185047720`) | `0x1807F3450` |

Motif de nom : `Hidden/InanEvin/RichFX/<Effet>`.

## 2. Cycle de vie

```text
Setup()  -> charge le shader et crée le matériau
Render() -> règle les propriétés (SetFloat/SetColor/SetTexture) puis blit
IsActive() -> vrai si le paramètre pilote > 0
Cleanup()  -> CoreUtils.Destroy(m_Material)
```

## 3. Réimplémentation

```csharp
public override void Setup()
    => m_Material = CoreUtils.CreateEngineMaterial("Hidden/InanEvin/RichFX/MyEffect");

public override void Render(CommandBuffer cmd, HDCamera cam, RTHandle src, RTHandle dst)
{
    m_Material.SetFloat(ShaderIDs.Intensity, intensity.value);
    HDUtils.Blit(cmd, src, dst, m_Material, 0);
}

public override bool IsActive() => intensity.value > 0f;
public override void Cleanup() => CoreUtils.Destroy(m_Material);
```

## 4. Preuves

| Affirmation | Niveau | Preuve |
|---|---|---|
| `CreateEngineMaterial` (BloomStreak) | prouvé | `0x1807EA150` |
| `Shader.Find` + `new Material` (GrayScale) | prouvé | `0x1807F3450` |

**État** : complet.

---

## 5. Voir aussi

- [`../01_cartographie.md`](../01_cartographie.md)
- [`../services/01_bloom_et_streaks.md`](../services/01_bloom_et_streaks.md)