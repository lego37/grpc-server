# Contrat de documentation (template obligatoire)

Toute nouvelle fiche de service, module ou système doit suivre ce plan. Les
fiches existantes qui ne le suivent pas sont marquées « à compléter » dans
[`06_matrice_services.md`](06_matrice_services.md).

---

## 1. Plan d'une fiche

### 1.1 Identité
- Nom exact, assembly/module/binaire, version/build, hash SHA-256 si binaire.
- Emplacement des sources : `DiffableCs/...`, `serveur/...`, asset, DLL.
- Niveau de preuve global (prouvé / observé / inféré / reconstruction).

### 1.2 Rôle et frontière
- Ce que le composant **possède** et ce qu'il **ne possède pas**.
- Où s'arrête sa responsabilité (et qui la reprend).

### 1.3 Cartographie de la stack
- Tous les types, structures, champs et offsets impliqués.
- Les modules/bibliothèques amont et aval.
- Les données qu'il lit/écrit (protobuf, flatbuffer, assets, ECS).

### 1.4 Flux d'exécution
- Ordre d'initialisation, d'utilisation, de destruction.
- Qui l'appelle, quand, dans quel ordre ; les états transitoires.
- Les boucles/timers/threads concernés.

### 1.5 Dépendances
- Tableau `fonction → module → ce qu'elle attend → ce qu'elle produit`.
- Les fonctions appelées (callees) et appelantes (callers) importantes.
- Les contrats implicites (ordre, idempotence, threading).

### 1.6 Points d'entrée
- Où intervenir pour **modifier** ou **étendre** : exports, vtables, hooks,
  points de couture, fichiers de config, assets.
- Ce qui est modifiable sans casser le reste.

### 1.7 Contraintes
- Unity (version, HDRP), IL2CPP/stubs, fixed-point, threading, Steam, gRPC.
- Ce qui est **impossible** avec les artefacts disponibles et pourquoi.

### 1.8 Exemples techniques
- Signatures exactes, structures C/C#/protobuf, payloads, extraits de code.
- Assez pour **écrire du code**, pas seulement comprendre.

### 1.9 Recettes
- Procédure reproductible pas à pas (commande, patch, asset à créer).
- Pour les shaders : la recette doit permettre de **reproduire le shader**
  (paramètres, graphe, HLSL, matériaux, keywords).

### 1.10 Preuves et état
- Tableau `affirmation → niveau → preuve (fichier/ligne/commande)`.
- État d'avancement : `complet` / `partiel` / `ébauche`.
- Lien vers le point ouvert s'il y en a un (dans `04_points_ouverts.md`).

---

## 2. Règles anti-répétition

1. **Vérifier le build et le hash avant toute analyse** (voir
   [`03_preuves_et_versions.md`](03_preuves_et_versions.md)). Une VA n'est
   valide que pour un build.
2. **Ne jamais conclure depuis un corps IL vide** : `RGame.dll` exporté est un
   stub. Chercher la preuve dans `GameAssembly.dll` ou au runtime.
3. **Ne pas compter les assets par préfixe de nom** : utiliser `m_Script`/GUID.
4. **Ne pas confondre les doublons** : namespaces, deux `Replay`, deux
   `ObjectiveFramework`, deux `GameMode`, `ClusterComponent` vs
   `SpatialClusterComponent`, `FootprintComponent` vs `UnitRadius`.
5. **Marquer chaque affirmation** ; une inférence ne devient pas une preuve.
6. **Consigner un échec immédiatement** dans
   [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md), avec
   symptôme → cause → correctif.
7. **Un point non résolu va dans** [`04_points_ouverts.md`](04_points_ouverts.md),
   jamais laissé implicite dans une fiche.
8. **Fragmenter** : une fiche = un service/module ; si elle dépasse ~300 lignes,
   la découper.
9. **Toute adresse** est soit absolue (`0x18...`, base `0x180000000`), soit RVA
   — le préciser. Ne pas mélanger.
10. **Le code du projet Unity 6 / FrontEmu n'est pas une preuve retail** :
    marquer `reconstruction`.

---

## 3. Squelette de fiche (copier-coller)

```markdown
# <Nom du service/module>

**Identité** : ... `prouvé`/`observé`/`inféré`/`reconstruction`
**Sources** : ...

## 1. Rôle et frontière
## 2. Cartographie
## 3. Flux d'exécution
## 4. Dépendances
## 5. Points d'entrée
## 6. Contraintes
## 7. Exemples techniques
## 8. Recettes
## 9. Preuves et état
```