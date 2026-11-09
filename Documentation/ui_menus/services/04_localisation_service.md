# 04 — Service de localisation

**Rôle** : décrire comment un texte localisé arrive dans un `TextMeshProUGUI`, comment les arguments dynamiques sont injectés, et comment le jeu choisit la locale. C'est le service qui relie les tables Unity Localization aux prefabs.

**Ce que cette fiche n'est pas** : l'audit des 29 collections (voir [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md)). Ici, on documente le **chemin runtime**, pas le contenu.

---

## 1. Les trois composants

```text
Prefab
 ├─ TextMeshProUGUI
 └─ LocalizeStringBindTMP          (RequireComponent TextMeshProUGUI)
      ├─ StringReference : LocalizedString   (table + clé)
      └─ Arg0..Arg3                          (valeurs dynamiques)

Variante Bindy :
 ├─ LocalizeStringEvent             (composant Unity Localization)
 └─ LocalizeStringArgumentBindReceiver (RequireComponent LocalizeStringEvent)
      └─ Arg1..Arg4
```

### 1.1 `LocalizeStringBindTMP`

```csharp
[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizeStringBindTMP : MonoBehaviour
{
    private TextMeshProUGUI _target;          // +0x20
    private LocalizedString _stringReference; // +0x28
    private List<Object> _locArgs;            // +0x30

    public string Arg0 { get; set; }
    public string Arg1 { get; set; }
    public string Arg2 { get; set; }
    public string Arg3 { get; set; }
    public LocalizedString StringReference { get; set; }

    private void BindArg(int argIndex, object value);
    private void GetArg(int argIndex);
    private void UpdateTargetText();
}
```

Points prouvés par le dump :

- le composant **exige** un `TextMeshProUGUI` ;
- `StringReference` a un setter (longueur IL 91) : affecter la référence déclenche une mise à jour, contrairement à un simple champ public ;
- les arguments sont stockés dans une `List<Object>`, pas dans quatre `string` ;
- les propriétés `Arg0`…`Arg3` sont les **points d'entrée Bindy** : un binding écrit `Arg1`, pas `TMP_Text.text` ;
- `UpdateTargetText()` est l'unique méthode de rendu : elle lit `StringReference` et les arguments.

### 1.2 `LocalizeStringArgumentBindReceiver`

```csharp
[RequireComponent(typeof(LocalizeStringEvent))]
public class LocalizeStringArgumentBindReceiver : MonoBehaviour
{
    private LocalizeStringEvent _localizeStringEvent; // +0x20
    private string[] _args;                           // +0x28

    [Tooltip("For editor preview debugging only. These values will not be saved.")]
    public string Arg1 { get; set; }   // +0x30
    public string Arg2 { get; set; }
    public string Arg3 { get; set; }
    public string Arg4 { get; set; }

    private void UpdateLocalizeString();
}
```

Cette variante sert aux prefabs qui utilisent le composant standard `LocalizeStringEvent` : le receiver pousse les arguments dans l'événement, qui met à jour le texte. Les propriétés sont marquées **éditeur uniquement** : elles ne sont pas sérialisées, donc un prefab qui ne passe pas par Bindy n'a pas d'arguments au runtime.

### 1.3 `LocalizationUtilities`

```csharp
public static class LocalizationUtilities
{
    public const string EnglishLocaleId = "en-US";
    public static Locale EnglishLocale { get; }        // Lazy<Locale>
    public static string[] ActiveLocales { get; }

    public static bool TryGetLocaleForSteamLanguageCode(string code, out LocaleIdentifier locale);
    public static bool TryGetSteamLanguageCodeForLocaleId(LocaleIdentifier locale, out string code);

    public static bool TryGetLocalizedStringValue(TableReference table, long id, out string value);
    public static bool TryGetLocalizedStringValue(TableReference table, TableEntryReference entry,
                                                  Locale locale, out string value);
    public static bool TryGetLocalizedStringValueEn(TableReference table, TableEntryReference entry,
                                                    out string value);
}
```

- `EnglishLocale` est un `Lazy<Locale>` construit au premier accès : ne pas l'appeler avant l'initialisation de `LocalizationSettings`.
- `TryGetLocalizedStringValue(TableReference, long id, ...)` accepte l'`m_Id` **numérique** d'une entrée, pas la clé textuelle. C'est le chemin utilisé quand on ne connaît que l'id sérialisé.
- `TryGetLocalizedStringValueEn` force `en-US` : c'est le repli quand la locale courante n'a pas la traduction.
- `ActiveLocales` liste les locales réellement proposées ; elle ne contient pas forcément les 16 locales des assets.

### 1.4 `LocalizationExtension`

```csharp
public static class LocalizationExtension
{
    public static void BindValueToArg(List<Object> args, int bindToIndex, object value);
    public static void EnsureArgSize(List<Object> args, int bindToIndex);
}
```

`EnsureArgSize` agrandit la liste jusqu'à l'index demandé ; `BindValueToArg` écrit la valeur. C'est ce qui permet à `Arg3` d'être bindé alors que `Arg0`–`Arg2` sont vides : les trous sont remplis par `null`, pas par une chaîne vide.

---

## 2. Séquence runtime

### 2.1 Affichage initial

```text
Prefab instancié
  → Awake de LocalizeStringBindTMP
      ├─ _target = GetComponent<TextMeshProUGUI>()
      ├─ _locArgs = new List<Object>()
      └─ UpdateTargetText()

UpdateTargetText()
  ├─ _stringReference.GetLocalizedString()      (ou TryGetLocalizedStringValue)
  ├─ Smart.Format(format, Arg0, Arg1, Arg2, Arg3)
  └─ _target.text = résultat
```

### 2.2 Injection par ViewModel

```text
ViewModel.ProfileID change
  → Bindy binding
  → LocalizeStringBindTMP.Arg1 = valeur
  → setter Arg1
      ├─ EnsureArgSize(_locArgs, 1)
      ├─ BindValueToArg(_locArgs, 1, value)
      └─ UpdateTargetText()
```

C'est pour cela qu'un binding Bindy cible `Arg1` et non `text` : le format contient `{0}` ou `{1}`, et la valeur est injectée sans reconstruire la phrase.

### 2.3 Changement de locale

| Composant | Réaction |
|---|---|
| `LocalizeStringBindTMP` | **pas d'abonnement visible** dans le dump ; il faut réassigner `StringReference` ou rappeler `UpdateTargetText` |
| `LocalizeStringEvent` + receiver | l'événement Unity Localization se réabonne et met à jour le texte |

**Prouvé (négatif)** : la classe `LocalizeStringBindTMP` n'expose ni `OnEnable`/`OnDisable` ni abonnement à `LocalizationSettings.SelectedLocaleChanged` (seul `UpdateTargetText` met à jour le texte). Si on change de locale à chaud, les textes déjà affichés peuvent rester dans l'ancienne langue jusqu'à la prochaine ouverture d'écran. Une reconstruction doit ajouter cet abonnement explicitement.

---

## 3. Données de localisation

| Élément | Valeur |
|---|---|
| package | Unity Localization, GUID `76ad3cbe9d98d83f7de53e0a92768023` |
| `SharedTableData` | `m_Script.fileID` `-299433217` |
| `StringTable` | `m_Script.fileID` `-622809992` |
| collections | 29 |
| locales | 16 (`de-DE`, `en-US`, `es-419`, `es-ES`, `fr-FR`, `it-IT`, `ja-JP`, `ko-KR`, `nl-BE`, `pl-PL`, `pt-BR`, `pt-PT`, `ru-RU`, `sv-SE`, `zh-CN`, `zh-HK`) |
| locales complètes | 9 (`de`, `en`, `es-419`, `es-ES`, `fr`, `ja`, `ko`, `pt-BR`, `zh-CN`) |
| repli | `en-US` |

Les tables utilisées par les menus (`Menu`, `GlobalUI`, `OptionsMenu`, `PlayMain`, `EditDeck`, `Shop`, `Battlepass`) et leurs GUID de collection sont dans [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md) §5.3.

**Piège de nom** : le nom d'une collection est `m_TableCollectionName`, pas le nom du dossier. `DeckSlotsLocalization/` contient `EditDeck`, et `EditDeckLocalization/` contient `DeckSlots`.

**Piège d'id** : les `m_Id` sont générés par `DistributedUIDGenerator`. Ce ne sont pas des hashes et ils ne sont pas inversibles en clé. Pour retrouver une entrée, utiliser `m_Key` ou l'`m_Id` sérialisé, jamais une supposition.

---

## 4. Recette de reconstruction

### 4.1 Composant TMP

```csharp
[RequireComponent(typeof(TMP_Text))]
public sealed class LocalizedTmpText : MonoBehaviour
{
    [SerializeField] private LocalizedString reference;
    [SerializeField] private List<object> args = new();

    TMP_Text _text;

    public LocalizedString Reference
    {
        get => reference;
        set { reference = value; Refresh(); }
    }

    void Awake() => _text = GetComponent<TMP_Text>();

    void OnEnable()
    {
        LocalizationSettings.SelectedLocaleChanged += OnLocaleChanged;
        Refresh();
    }

    void OnDisable() => LocalizationSettings.SelectedLocaleChanged -= OnLocaleChanged;

    void OnLocaleChanged(Locale _) => Refresh();

    public void SetArg(int index, object value)
    {
        while (args.Count <= index) args.Add(null);
        args[index] = value;
        Refresh();
    }

    public void Refresh()
    {
        if (_text == null) _text = GetComponent<TMP_Text>();
        if (reference.IsEmpty) { _text.text = string.Empty; return; }

        var format = reference.GetLocalizedString();
        _text.text = args.Count == 0 ? format : Smart.Format(format, args.ToArray());
    }
}
```

### 4.2 Repli explicite

```csharp
public static string Resolve(LocalizedString s)
{
    if (s.IsEmpty) return string.Empty;

    var value = s.GetLocalizedString();
    if (!string.IsNullOrEmpty(value)) return value;

    // repli anglais
    return LocalizationUtilities.TryGetLocalizedStringValueEn(
        s.TableReference, s.TableEntryReference, out var en) ? en : s.TableEntryReference.Key;
}
```

### 4.3 Validation éditeur

1. Toute `LocalizedString` non vide doit avoir une table **et** une clé.
2. La clé doit exister dans `SharedTableData`.
3. `en-US` doit être non vide (sinon le repli échoue).
4. Un `LocalizeStringBindTMP` sans `TextMeshProUGUI` doit être une erreur d'import.
5. Les `ArgN` utilisés dans le format doivent être couverts par un binding.

---

## 5. Points de panne

| Symptôme | Cause | Correctif |
|---|---|---|
| texte vide | `StringReference` vide ou clé absente | vérifier table + clé |
| texte = `{0}` littéral | argument non injecté | binder `Arg0` |
| texte = clé brute | locale sans traduction et pas de repli | forcer `en-US` |
| changement de langue sans effet | pas d'abonnement à `SelectedLocaleChanged` | ajouter l'abonnement |
| `NullReferenceException` au démarrage | `EnglishLocale` accédé avant l'init | attendre `GetInitializationOperation` |
| arguments décalés | `EnsureArgSize` non appelé | utiliser `BindValueToArg` |
| texte tronqué | `TMP_Text` en `overflow: Truncate` | augmenter la taille ou `autoSize` |

---

## 6. Vérification

1. Un prefab avec `LocalizeStringBindTMP` doit afficher la valeur `en-US` sans binding.
2. Écrire dans `Arg1` doit changer le texte **sans** toucher `text`.
3. Changer `LocalizationSettings.SelectedLocale` doit rafraîchir un `LocalizeStringEvent` ; vérifier si le composant custom le fait aussi.
4. `TryGetLocalizedStringValueEn` doit retourner `false` pour une clé inexistante, pas lever d'exception.
5. Les 5 textes glow de `LoadingScreen` (`GameModeText`, `FlairPlanetText`, `LoadingTipText`, `LoadingText`, `WaitingForPlayersText`) doivent conserver leur matériau et leur style après localisation.

---

## Liens

- Données et localisation (audit des 29 collections) : [`../07_donnees_et_localisation.md`](../07_donnees_et_localisation.md)
- ViewModels et Bindy : [`../06_viewmodels_bindy.md`](../06_viewmodels_bindy.md)
- Bootstrap : [01_bootstrap_et_ordre_de_chargement.md](01_bootstrap_et_ordre_de_chargement.md)
- TMP SDF (shader) : [`../shaders/08_tmp_sdf.md`](../shaders/08_tmp_sdf.md)
