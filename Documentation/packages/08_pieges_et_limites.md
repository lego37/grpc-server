# 08 — Pièges et limites

## 1. Ne pas conclure depuis la table `MonoScript`

`globalgamemanagers.assets` contient **5 302 `MonoScript`**, dont des scripts
d'**éditeur** (`AnimancerComponentEditor`, `UltEventDrawer`, `GraphyDebugger`,
`InputEditorUserSettings`) et de **démos** (`ChromaLines`,
`CanvasWebViewDemo`, `ShowOneButtonPopup`). Unity ne strippe pas les assemblies
déclarées : la présence d'une classe **ne prouve pas** son utilisation.

**Parade** : compter les instances **posées** (`m_Script` → `MonoScript`).

## 2. Ne pas conclure depuis `ScriptingAssemblies.json`

Ce fichier liste **169 assemblies chargés** — y compris `UltEvents.dll`,
`MagicaClothV2.dll`, `Tayx.Graphy.dll`. C'est une liste de **chargement**, pas
d'usage.

## 3. `m_Script = {fileID: 0, pathID: 0}` = script manquant

Dans un build IL2CPP/Addressables, un `MonoBehaviour` peut avoir un `m_Script`
nul (script absent du bundle). Ces objets ne sont **pas** des composants : ils
sont comptés à part. LOT-22 en trouve **21** (bundles `332d21f9…` : 19,
`c072a1a9…` : 2).

Ne pas les attribuer à un package : ils n'ont aucune classe.

## 4. `m_FileID ≠ 0` est une référence **externe**

`PPtr.m_FileID = N` ⇒ `externals[N-1]` ; le chemin vaut
`archive:/CAB-x/CAB-x.sharedAssets`. Il faut lister **tous** les
`SerializedFile` (le `BundleFile` de `env.files` n'expose que des *chemins*
dans `.files`, pas les objets) et résoudre par nom.

Piège : dans `env.files`, un bundle n'a qu'**une** entrée (`BundleFile`) ; les
`SerializedFile` réels s'obtiennent par `ObjectReader.assets_file`.

## 5. Résolution **inter-bundle** obligatoire

Un `MonoBehaviour` d'un bundle peut référencer un `MonoScript` d'un **autre**
bundle. Sans passe différée, **853** références restent non résolues (0,7 %) —
ce qui suffirait à masquer un package. La passe finale les ramène à 23 (0,02 %).

## 6. Le `m_Container` ne liste pas les scènes

Pour un bundle de scène, `AssetBundle.m_Container` peut ne pas contenir le nom
de la `.unity` (elle est l'asset principal). Utiliser les **types d'objets**
(`PreloadData`, `Camera`, `RenderSettings` = scène) pour reconnaître une scène :

```text
8e675ab2… : PreloadData, Camera(2), Light(4), RenderSettings  -> scene (GO racine "RGame")
03ea8069… : Canvas, AudioMixer, Graphy.prefab, PersistentManagers.asset
```

## 7. Un composant « posé » = un composant **dans un asset**

Le compteur prouve que le composant existe dans un prefab/scène **livré**. Il
ne prouve **pas** que le prefab est instancié au runtime. Pour les packages de
gameplay c'est suffisant (`Kraken_Prefab.prefab` est l'unité utilisée) ; pour
les outils dev (`Graphy`, `SimpleFileBrowser`) il faut noter la nuance — voir
[`04`](04_packages_utilises.md) §4–5 et [`09`](09_verifications.md) §4.

## 8. Homonymes de types

Un même nom de type existe dans plusieurs assemblies (`Plane`, `Image`, `Stat`,
`Draw`, `RenderData`, `TimeSpan`, `Directions`). **Toujours** vérifier avec
`_lot22_whois_type.py` avant de conclure à une référence.

## 9. Ressources *builtin* non livrées

`library/unity default resources` et `Resources/unity_builtin_extra` ne sont pas
livrés séparément ; les `MonoScript` qui y vivent ne sont pas résolubles depuis
le disque. 2 `MonoBehaviour` de `resources.assets` sont dans ce cas
(`pathID` 11 995 et 11 998).

## 10. Versions indicatives

Les DLL livrées n'ont **pas** de ressource de version Win32. Les versions de
[`01`](01_inventaire_packages.md) proviennent d'une chaîne trouvée dans les
métadonnées managées (`AssemblyInformationalVersion`) : **indicatives**, à ne
pas citer comme vérité de version.

## 11. Ce qui reste hors de portée des artefacts

| Sujet | Raison |
|---|---|
| contenu interne des packages (algorithmes) | bibliothèques tierces ; documenter leur *usage* suffit à LOT-22 |
| code d'**éditeur** Odin/Hextant/CsvUtil | DLL éditeur non exportée / `[Conditional]` |
| instanciation runtime d'un prefab | dépend du flux de jeu (documenté par les autres lots) |
| shaders des packages (RichFX, WarFog) | bytecode DXBC (voir LOT-18/09) |
