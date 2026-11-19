# LEDGER — mémoire persistante de la documentation

**Rôle** : éviter de refaire les mêmes erreurs **entre deux sessions**. Ce
dossier est la source de vérité pour : les preuves, les pièges déjà rencontrés,
les points ouverts et le journal des sessions.

## Ordre de lecture obligatoire au début d'une session

1. [`01_journal_des_sessions.md`](01_journal_des_sessions.md) — où on en est,
   quelles décisions ont été prises.
2. [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md) — les
   pièges déjà payés.
3. [`03_preuves_et_versions.md`](03_preuves_et_versions.md) — build, hashes,
   conventions d'adresses et d'outils.
4. [`04_points_ouverts.md`](04_points_ouverts.md) — le seul endroit où un point
   ouvert peut exister.
5. [`00_contrat_de_documentation.md`](00_contrat_de_documentation.md) — le
   template obligatoire de toute nouvelle fiche.

## Règle d'or

Toute affirmation d'une fiche doit être **marquée** :

| Niveau | Sens |
|---|---|
| **prouvé** | lu dans un binaire/asset/dump, ou observé en exécution |
| **observé** | constaté dans un journal, une capture, un test |
| **inféré** | déduit de plusieurs faits concordants, sans observation directe |
| **reconstruction** | code du projet Unity 6 / FrontEmu, pas le retail |

Une fiche qui transforme une inférence en certitude est un **bug de
documentation**. Voir [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md).

## Fichiers

| Fichier | Rôle |
|---|---|
| [`00_contrat_de_documentation.md`](00_contrat_de_documentation.md) | template de fiche + règles |
| [`01_journal_des_sessions.md`](01_journal_des_sessions.md) | journal daté |
| [`02_erreurs_a_ne_pas_repeter.md`](02_erreurs_a_ne_pas_repeter.md) | pièges consolidés |
| [`03_preuves_et_versions.md`](03_preuves_et_versions.md) | build, hashes, outils |
| [`04_points_ouverts.md`](04_points_ouverts.md) | points ouverts / limites |
| [`05_cartographie_et_flux.md`](05_cartographie_et_flux.md) | stack et flux détaillés |
| [`06_matrice_services.md`](06_matrice_services.md) | service → fiche → état |
| [`07_plan_de_completion.md`](07_plan_de_completion.md) | checklist COMPLETED/PARTIAL/BLOCKER |
| [`08_inventaire_fonctions.md`](08_inventaire_fonctions.md) | fonction → fiche de comportement (tous domaines) |
| [`09_roadmap_documentation.md`](09_roadmap_documentation.md) | **feuille de route** : ce qui reste, priorités, dépendances, suivi |
| [`09_roadmap_annexes/annexe_a_inventaire_types.md`](09_roadmap_annexes/annexe_a_inventaire_types.md) | inventaire exhaustif des types par lot |
| [`09_roadmap_annexes/annexe_b_preuves_et_outils.md`](09_roadmap_annexes/annexe_b_preuves_et_outils.md) | scripts d'audit, mesures, méthode |
| [`10_traitement_inferences.md`](10_traitement_inferences.md) | dispositions des mentions « inféré » (claim / limite / méthode) |
| [`11_matrice_conformite_par_domaine.md`](11_matrice_conformite_par_domaine.md) | **35/35 domaines** couvrent les 6 aspects exigés, avec le fichier de preuve |
| [`12_audit_des_compteurs.md`](12_audit_des_compteurs.md) | chaque chiffre affirmé : valeur mesurée, méthode, commande de reproduction |