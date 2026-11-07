# fonctions/05 — Ajouter un signal (recette complète)

**Rôle** : procédure exacte pour créer un nouveau signal dans une reconstruction
ou un mod, sans toucher au routeur.

**État** : **complet**.

---

## 1. Décider le type

| Question | Règle |
|---|---|
| struct ou class ? | `struct` par défaut (valeur, pas d'identité) ; `class` seulement si le signal doit être nul ou avoir une identité (ex. `CinematicFinishedSignal`) |
| champs ? | uniquement des données ; pas de logique |
| taille ? | au-delà de ~16 octets, le passage se fait par pointeur (ABI x64) ; ce n'est pas un problème, mais évite les très gros structs |
| `readonly` ? | oui (fidèle aux 40 types `[IsReadOnly]`) |
| générique ? | possible (`UIObjectRequestSignal<T>`) mais le producteur doit connaître `T` |

---

## 2. Déclarer le type

```csharp
namespace Uncapped.Signals;

public readonly struct MyFeatureSignal
{
    public readonly uint EntityId;
    public readonly int Value;

    public MyFeatureSignal(uint entityId, int value)
    {
        EntityId = entityId;
        Value = value;
    }
}
```

**Aucun attribut, aucun enregistrement, aucun ID.** Le nom du type est la clé.

---

## 3. Poster

```csharp
// dans le producteur (système, manager, caster, VM...)
_signalRouter.PostSignal(new MyFeatureSignal(entityId, value));
```

Le routeur crée la `HandlerCollection<MyFeatureSignal>` **au premier
abonnement**, pas au post. Si personne n'écoute, le post est un no-op.

---

## 4. Écouter

```csharp
public sealed class MyListener : IInitializeHandler, IReleaseHandler
{
    private readonly SignalRouter _router;
    public MyListener(IGameDependenciesProvider deps) => _router = deps.SignalRouter;

    public void Initialize() => _router.AddSignalReceiver<MyFeatureSignal>(OnMyFeature);
    public void Release()    => _router.RemoveSignalReceiver<MyFeatureSignal>(OnMyFeature);

    private void OnMyFeature(MyFeatureSignal s)
    {
        // lire s.EntityId, s.Value
    }
}
```

Contraintes :
- l'ordre d'appel = ordre d'abonnement ;
- ne pas oublier `RemoveSignalReceiver` (fuite + rappels après destruction) ;
- ne pas s'abonner deux fois ;
- rester sur le thread principal.

---

## 5. Tester (unitaire)

```csharp
[Test]
public void MonSignal_EstDistribueDansLOrdre()
{
    var router = new SignalRouter();
    var log = new List<int>();
    router.AddSignalReceiver<MyFeatureSignal>(s => log.Add(1));
    router.AddSignalReceiver<MyFeatureSignal>(s => log.Add(2));
    router.PostSignal(new MyFeatureSignal(0, 0));
    CollectionAssert.AreEqual(new[] { 1, 2 }, log);
}
```

```csharp
[Test]
public void MonSignal_SansAbonne_NeLevePas()
{
    var router = new SignalRouter();
    Assert.DoesNotThrow(() => router.PostSignal(new MyFeatureSignal(0, 0)));
}
```

```csharp
[Test]
public void MonSignal_AbonnementPendantHandle_EstDiffere()
{
    var router = new SignalRouter();
    var log = new List<string>();
    router.AddSignalReceiver<MyFeatureSignal>(_ =>
    {
        log.Add("A");
        router.AddSignalReceiver<MyFeatureSignal>(_ => log.Add("C"));
    });
    router.AddSignalReceiver<MyFeatureSignal>(_ => log.Add("B"));
    router.PostSignal(default);
    CollectionAssert.AreEqual(new[] { "A", "B" }, log);   // C pas encore
    log.Clear();
    router.PostSignal(default);
    CollectionAssert.AreEqual(new[] { "A", "B", "C" }, log); // C en fin
}
```

---

## 6. Vérifier dans le binaire (si le signal est compilé)

```powershell
cd 'E:\Battle Aces (Beta)\work\serveur\analysis'
python -u find_group.py "MyFeatureSignal" | Select-String "PostSignal|AddSignalReceiver|Handle"
python -u _signals_map.py > _signals_map.tsv
Select-String -Path _signals_map.tsv -Pattern "`tMyFeatureSignal$"
```

Attendu : une ligne `post` par producteur, une ligne `add` par abonné.

**Limite** : si le signal est utilisé uniquement dans une méthode **générique**
(comme `UIObjectRequestSignal<T>`), il n'aura pas de `MethodInfo` propre ; voir
[`../07_pieges_et_limites.md`](../07_pieges_et_limites.md) §3.

---

## 7. Checklist

- [ ] type dans `Uncapped.Signals`
- [ ] `readonly` / champs `readonly`
- [ ] producteur(s) identifié(s) et `PostSignal` au bon moment
- [ ] abonné(s) identifié(s) avec paire `Add`/`Remove`
- [ ] ordre voulu = ordre d'abonnement
- [ ] tests unitaires (ordre, no-op, réentrance)
- [ ] vérification `_signals_map.tsv`
- [ ] pas de double abonnement
- [ ] pas de signal posté avant l'abonnement (ou accepté comme perdu)

---

## 8. Ne pas faire

| Erreur | Pourquoi |
|---|---|
| créer un `new SignalRouter()` par module | chaque instance a ses propres abonnés ; le signal ne sort pas du module |
| poster depuis un job/worker | corruption de `_handlers` (non thread-safe) |
| garder une référence au handler sous une autre forme | `RemoveSignalReceiver` exige **le même** delegate |
| compter sur un ordre de déclaration | l'ordre est celui des `Add` |
| mettre de la logique dans le struct | un signal est une donnée |
| supposer un rejeu | aucun buffer : signal perdu si posté avant abonnement |

---

## 9. Voir aussi

- [`../04_points_entree_et_extensions.md`](../04_points_entree_et_extensions.md)
- [`../06_recettes.md`](../06_recettes.md)
- [`../services/12_signaux_morts_et_generiques.md`](../services/12_signaux_morts_et_generiques.md) §4