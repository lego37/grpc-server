# 06 — Recettes reproductibles

Depuis `serveur/analysis`. **VA = 0x180000000 + RVA.**

## R1 — Inventorier les usages d'une bibliothèque

```powershell
python -u _integ_inventory.py
# ou pour une seule racine :
python -u _integ_inventory.py DOTween
```

Sortie TSV : `root <TAB> fichier <TAB> preuve`.

## R2 — Obtenir les adresses des méthodes d'un type

```powershell
python -u _integ_methods.py                      # types LOT-21 exacts
python -u _integ_methods.py transformers         # + transformeurs
python -u find_group.py "Bindy/Transformers"     # toutes les instanciations
```

## R3 — Désassembler un lot

```powershell
python -u _integ_vadump.py                       # écrit _integ_va_*.txt
$vas = Get-Content _integ_va_tween.txt
python -u il2cpp_disasm.py @vas > _integ_dis_tween.txt 2>&1
```

## R4 — Résumer un lot en preuves

```powershell
python -u _utils_summarize.py _integ_dis_tween.u8.txt 0x183B898B0 0x183B8A190
python -u _integ_tf_sem.py                        # transformeurs
python -u _integ_conv_report.py                   # convertisseurs
```

## R5 — Reproduire un tween UI

```csharp
var t = ScriptableObject.CreateInstance<TweenTransformScale>();
// _transform, _from, _tweenData (UITweenDataVector3) renseignés dans l'asset
t.InitEvent();                       // lit la valeur d'origine + crée getter/setter
var runner = new UITweenRunner();
int handle = 0;
if (runner.RequestTween(t, provider, ref handle)) { /* tween démarré */ }
runner.RequestBackward(ref handle);  // lecture inversée
runner.Clean();                      // Kill(false)
```

## R6 — Reproduire un binding avec transformeur

```csharp
// côté ViewModel (LOT-12)
public int Health { get => _health; set => Set(ref _health, value, nameof(Health)); }

// côté prefab : Bindable target -> propriété "Health"
// transformer = asset BooleanToFloat / IntKeyToInt / etc.
```

## R7 — Reproduire la conformité WebView

```csharp
public class KRComplianceDialogVM : ViewModel<JudgeLoginData>, IInjectMenuDependencies
{
    public CanvasWebViewPrefab CanvasWebViewPrefab;
    private void OnMessageEmitted(object sender, EventArgs<string> e)
    {
        Debug.Log("Message received from JavaScript: " + e.Value);
        var msg = JsonUtility.FromJson<KRComplianceInjectedMessage>(e.Value);
        if (msg.Type == KRComplianceInjectedMessage.CloseWebView) OnConfirm();
    }
}
```

JavaScript :

```js
window.vuplex.postMessage(JSON.stringify({ Type: "closeWebView", Code: 0 }));
```

## R8 — Reproduire le typewriter d'emote

```csharp
[SerializeField] private TAnimCore _textAnimator;   // Febucci, sur le TMP_Text
[SerializeField] private SoloAnimation _soloAnimation; // Animancer

public void Show() { _textAnimator.SetText(Dialog.GetLocalizedString()); /* + PlayAnimation */ }
public void PlayAnimation() { _soloAnimation.Time = 0; _soloAnimation.Play(Animation); }
```

## R9 — Vérifier la couverture documentaire

```powershell
python -u _audit_roadmap_types.py Uncapped.UI.Doozy.Runtime.Bindy Uncapped.UI.Doozy.Runtime.Bindy.Transformers Uncapped.OdinInspector
python -u _check_ui_links.py --root "E:\Battle Aces (Beta)\work\Documentation"
python -u "C:\Users\lego37\AppData\Local\Temp\opencode\check_fences.py"
```

## R10 — Test runtime (optionnel)

Lancer Steam + le jeu, puis un agent Frida (modèle
`serveur/analysis/ba_vtable.js`) peut instrumenter `UITweenRunner.RequestTween`
(0x183B898B0) ou `KoreanComplianceDialogVM.OnMessageEmitted` (0x183D06080) pour
confirmer les branches observées.