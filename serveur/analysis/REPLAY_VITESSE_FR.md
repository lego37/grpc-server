# Replay : pourquoi il jouait en ×16 et comment il repasse en 1×

Date : 26/10/2026. Client retail build **37822**
(`E:\Battle Aces (Beta)\Battle Aces (Beta) - free\Battle Aces.exe`),
lecture par `serveur/frontemu/lancer_replay.bat`.

## Symptome

Le replay se chargeait et se jouait correctement, mais beaucoup trop vite :
la barre de replay affichait `16x` et un replay de 12 289 frames
(≈ 3 min 20 à 60 Hz) se terminait en une quinzaine de secondes. Ce n'etait
pas un probleme de chargement ni de FPS : c'est le comportement **voulu**
du « smoke test replay » du jeu.

## Cause

Le chemin de replay utilise `RGameSingleton.RunSmokeTestReplayUpdate`
(coroutine `RGameSingleton+<RunSmokeTestReplayUpdate>d__332.MoveNext`,
RVA `0x3DF8D30`). Apres avoir charge le `.rep`, cette coroutine choisit la
vitesse ainsi :

```text
VariableRegister.Instance.ProfilingOutput.Get(false)   ; offset 0x2B0
    vrai -> 1.0f    (RVA 0x64E44C8, octets 00 00 80 3F)
    faux -> 16.0f   (RVA 0x64E4A90, octets 00 00 80 41)
Replay.set_PlaybackSpeed(vitesse)
Replay.Play(vitesse)
```

`ProfilingOutput` vaut `false` par defaut : le jeu prend donc la constante
`16.0f`. Le saut conditionnel est a `0x183DF92A7` :

```text
0x183DF92A7   74 05    je 0x183DF92AE    ; -> movss xmm1, [16.0f]
0x183DF92A9   0F 28 CE movaps xmm1, xmm6 ; -> 1.0f (charge plus haut)
```

C'est un choix deliberе du smoke test (aller vite pour valider un replay),
pas un bug d'affichage. Les constantes ont ete relues dans
`GameAssembly.dll` :

```text
RVA 0x64E44C8 -> f32 1.0
RVA 0x64E4A90 -> f32 16.0
```

## Correctif

`serveur/frontemu/replay_patch.mjs` applique maintenant **deux** patchs en
memoire, avec verification des octets avant ecriture :

```text
0x183DEC8F6   0F 85 24 03 00 00   jne 0x183DECC20
      devient E9 25 03 00 00 90   jmp 0x183DECC20 ; nop

0x183DF92A7   74 05               je 0x183DF92AE   (choix de 16.0f)
      devient 90 90               nop nop          (chemin 1.0f)
```

Le premier patch fait entrer dans l'etat « ReplaySmokeTest » (les variables
sont bien lues par la FSM, mais le nom d'argument exact qui les remplit n'est
pas prouve : `ReadVariables` pointe vers une adresse partagee non
desassemblable). Le second force la vitesse de depart a `1.0f`.

Pourquoi ne pas avoir touche la constante `16.0f` elle-meme ? Parce qu'elle
peut servir ailleurs dans le binaire. Le saut vise uniquement le choix de
vitesse du smoke test. Pourquoi ne pas avoir active `ProfilingOutput` ? Cela
aurait aussi active la sortie de profilage, sans rapport avec la lecture.

Le script echoue proprement si les octets attendus ne sont plus la (mise a
jour du client) : il logue l'ecart et ne patche pas. Les adresses sont
propres au build **37822**.

## Validation du 26/10/2026

Lancement `lancer_replay.bat` (replay
`ilego37-vs-Robot d'entrainement-build-37822_2026.10.26-15.06.36.rep`) :

- `replay_patch.mjs` : constantes relues `1x=1 16x=16`, puis
  `entree smoke test replay: 0f 85 24 03 00 00 -> e9 25 03 00 00 90` et
  `vitesse 1x: 74 05 -> 90 90`, `done ok=true` ;
- journal client (`%TEMP%\ba_retail_replay.log`) :
  `Starting replay smoke test number of files: 1`, `Load replay: ...`,
  puis `Completed replay: ...` et fermeture automatique du client ;
- barre de replay a l'ecran : **1x** ;
- horloge de partie : `09:56` a 16:10:06, puis `08:16` a 16:11:47, soit
  **100 secondes de jeu pour 101 secondes reelles** (1×) ;
- duree totale : demarrage de lecture vers 16:10:02, fin a 16:13:40
  (≈ 3 min 20 de lecture + chargement), au lieu des ~15 s precedentes.

Les boutons de vitesse de l'interface (`UIInGameReplayController`,
`ChangePlaybackSpeed`) restent utilisables apres le demarrage : le patch ne
fige que la vitesse initiale.

## Fichiers

| Fichier | Role |
| --- | --- |
| `serveur/frontemu/replay_patch.mjs` | patch Frida des deux sites + verification des octets |
| `serveur/frontemu/lancer_replay.bat` | raccourci replay (delegue au lanceur unifie) |
| `serveur/frontemu/lancer_battle_aces.ps1` | copie le `.rep`, lance le client, applique le patch |
| `%TEMP%\ba_retail_replay.log` | journal du client en mode replay |
| `serveur/frontemu/replay_patch.log` | journal du patch Frida |

## Si le client est mis a jour

1. relancer `lancer_replay.bat` et lire `replay_patch.log` : le script
   indique quel site a des octets inattendus ;
2. retrouver `RGameSingleton+<RunSmokeTestReplayUpdate>d__332.MoveNext`
   dans `serveur/analysis/names_index.tsv` (RVA `0x3df8d30` pour le build
   37822) ;
3. desassembler autour de l'appel `Replay.set_PlaybackSpeed` et retrouver le
   `je` qui choisit entre les constantes `1.0f` et `16.0f` ;
4. mettre a jour `site` / `expect` / `patch` dans `replay_patch.mjs`.
