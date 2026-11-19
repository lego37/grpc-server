# 07 — Inventaire des 729 shaders exportés

**But** : répondre, pour **chaque** nom de shader, à « quelle famille,
et où est la recette ? ». Table générée depuis l'export ; aucune entrée
n'est écrite à la main.

**Mesures** : **729** fichiers `.shader`, **540** noms distincts,
**729/729** contiennent `DummyShaderTextExporter`, **304** font plus de
800 octets (métadonnées conservées, corps vide).

| Famille | Fichiers | Noms | Recette |
|---|---:|---:|---|
| VFX Graph (généré) | 287 | 284 | reconstruire le VFX Graph ([06](06_recettes.md) §4.5) |
| Fallback moteur (magenta) | 176 | 63 | aucune reproduction ([06](06_recettes.md) §4.2) |
| Shader Graph projet | 63 | 63 | Shader Graph ([06](06_recettes.md) §4.4) |
| HDRP (paquet) | 61 | 4 | paquet HDRP ([06](06_recettes.md) §4.1) |
| Autodesk 3ds Max | 2 | 1 | paquet Autodesk ([`../packages/04`](../packages/04_packages_utilises.md)) |
| Shader projet (HLSL) | 59 | 59 | HLSL ([06](06_recettes.md) §4.3) |
| RichFX (post-process) | 40 | 40 | [`../richfx/`](../richfx/README.md) |
| UI / texte | 29 | 21 | [`../ui_menus/shaders/`](../ui_menus/shaders/README.md) |
| Fog of War | 10 | 3 | [`../fog_of_war/annexes/`](../fog_of_war/annexes/shaders_et_kernels.md) |
| Graphy (debug UI) | 2 | 2 | [`../packages/04`](../packages/04_packages_utilises.md) |
| **Total** | **729** | **540** | |

## VFX Graph (généré) — 287 fichiers, 284 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `Hidden/VFX/6WayTest 1/System/Output Particle HDRP Lit Octagon` | 1 | 774 o | `6WayTest 1.shader` |
| `Hidden/VFX/6WayTest/System (4)/Output Particle HDRP Lit Quad` | 1 | 773 o | `6WayTest.shader` |
| `Hidden/VFX/6WayTest/System/Output Particle HDRP Lit Octagon` | 1 | 772 o | `6WayTest_0.shader` |
| `Hidden/VFX/AfterBurner_VFG/System/Output Particle Unlit Mesh` | 1 | 4641 o | `AfterBurner_VFG.shader` |
| `Hidden/VFX/Attach_Tracer_Beam/System/Beam Mesh` | 1 | 759 o | `Attach_Tracer_Beam.shader` |
| `Hidden/VFX/AttachTest/System/Output Particle Quad` | 1 | 762 o | `AttachTest.shader` |
| `Hidden/VFX/Birds_VFG/System/Output Particle Lit Mesh` | 1 | 4824 o | `Birds_VFG.shader` |
| `Hidden/VFX/Birth_VFG tester/System (2)/Output Particle Quad` | 1 | 772 o | `Birth_VFG tester_0.shader` |
| `Hidden/VFX/Birth_VFG tester/System (3)/Output Particle Quad` | 1 | 772 o | `Birth_VFG tester_1.shader` |
| `Hidden/VFX/Birth_VFG tester/System/Output Particle Unlit Mesh` | 1 | 4508 o | `Birth_VFG tester.shader` |
| `Hidden/VFX/Birth_VFG/System (1)/Output Particle Unlit Mesh` | 1 | 4505 o | `Birth_VFG_0.shader` |
| `Hidden/VFX/Birth_VFG/System (2)/Output Particle HDRP Lit Octagon` | 1 | 777 o | `Birth_VFG_2.shader` |
| `Hidden/VFX/Birth_VFG/System (6)/Output Particle Quad` | 1 | 765 o | `Birth_VFG.shader` |
| `Hidden/VFX/Birth_VFG/System (9)/Output Particle Quad` | 1 | 765 o | `Birth_VFG_1.shader` |
| `Hidden/VFX/BlasterMissileTrail/System/Output ParticleStrip Quad` | 1 | 776 o | `BlasterMissileTrail.shader` |
| `Hidden/VFX/BlasterMuzzleFlash_VFG/System (1)/Output Particle Quad` | 1 | 778 o | `BlasterMuzzleFlash_VFG_1.shader` |
| `Hidden/VFX/BlasterMuzzleFlash_VFG/System (3)/Output Particle Unlit Mesh` | 1 | 4744 o | `BlasterMuzzleFlash_VFG_2.shader` |
| `Hidden/VFX/BlasterMuzzleFlash_VFG/System (8)/Output Particle Forward Decal` | 1 | 787 o | `BlasterMuzzleFlash_VFG_0.shader` |
| `Hidden/VFX/BlasterMuzzleFlash_VFG/System/Output Particle Unlit Mesh` | 1 | 4740 o | `BlasterMuzzleFlash_VFG.shader` |
| `Hidden/VFX/BlasterSplash_VFX_Instanced/System (2)/Output Particle Unlit Mesh` | 1 | 4749 o | `BlasterSplash_VFX_Instanced_1.shader` |
| `Hidden/VFX/BlasterSplash_VFX_Instanced/System (3)/Output Particle Quad` | 1 | 783 o | `BlasterSplash_VFX_Instanced.shader` |
| `Hidden/VFX/BlasterSplash_VFX_Instanced/Trail Bodies/Output ParticleStrip Quad` | 1 | 790 o | `BlasterSplash_VFX_Instanced_0.shader` |
| `Hidden/VFX/BlinkHunter_VFG/System (2)/Output Particle Quad` | 2 | 771 o | `BlinkHunter_VFG_1.shader` |
| `Hidden/VFX/BlinkHunter_VFG/System/Output Particle Quad` | 1 | 767 o | `BlinkHunter_VFG_0.shader` |
| `Hidden/VFX/BlinkHunter_VFG_Instantiated/Single Ring/Output Particle Quad` | 1 | 785 o | `BlinkHunter_VFG_Instantiated_0.shader` |
| `Hidden/VFX/BlinkHunter_VFG_Instantiated/Sparkles/Output Particle Quad` | 2 | 782 o | `BlinkHunter_VFG_Instantiated_1.shader` |
| `Hidden/VFX/BlinkHunter_VFG_Instantiated/System (5)/Output Particle HDRP Distortion Quad` | 1 | 800 o | `BlinkHunter_VFG_Instantiated_2.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (1)/Ground Shock` | 1 | 4512 o | `Bomber_Splash_VFG_1.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (10)/ring` | 1 | 4718 o | `Bomber_Splash_VFG_2.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (2)/magma` | 1 | 4514 o | `Bomber_Splash_VFG_3.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (27)/Hard Spikes` | 1 | 4512 o | `Bomber_Splash_VFG_0.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (28)/sparks` | 1 | 760 o | `Bomber_Splash_VFG_11.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (3)/bottom explosion` | 1 | 5450 o | `Bomber_Splash_VFG_7.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (32)/Output ParticleStrip Quad` | 1 | 779 o | `Bomber_Splash_VFG_12.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (4)/ground burn` | 1 | 4511 o | `Bomber_Splash_VFG_9.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (5)/rocks` | 1 | 4505 o | `Bomber_Splash_VFG_8.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (6)/dust` | 1 | 4513 o | `Bomber_Splash_VFG_10.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (7)/Shockwave Sphere` | 1 | 4299 o | `Bomber_Splash_VFG_6.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (8)/flash` | 1 | 758 o | `Bomber_Splash_VFG_4.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System (9)/middle explosion` | 1 | 5450 o | `Bomber_Splash_VFG.shader` |
| `Hidden/VFX/Bomber_Splash_VFG/System/Flash Lensflare` | 1 | 4511 o | `Bomber_Splash_VFG_5.shader` |
| `Hidden/VFX/Bullet Hit Fan Fountain/System (4)/Output ParticleStrip Line` | 1 | 784 o | `Bullet Hit Fan Fountain.shader` |
| `Hidden/VFX/Bullet Hit Fan Fountain/System/Output Particle Quad` | 1 | 775 o | `Bullet Hit Fan Fountain_0.shader` |
| `Hidden/VFX/BulletHit_Instanced/System (1)/Output Particle Quad` | 1 | 775 o | `BulletHit_Instanced.shader` |
| `Hidden/VFX/BulletHit_Instanced/System (4)/Output Particle Quad` | 1 | 775 o | `BulletHit_Instanced_0.shader` |
| `Hidden/VFX/BulletHit_Kraken/Trailing Sparks/Output Particle Quad` | 1 | 777 o | `BulletHit_Kraken.shader` |
| `Hidden/VFX/circular distortion emitter/System/Output Particle HDRP Distortion Quad` | 1 | 795 o | `circular distortion emitter.shader` |
| `Hidden/VFX/Confetti_VFG/System/Output Particle Quad` | 1 | 764 o | `Confetti_VFG.shader` |
| `Hidden/VFX/Crusader Hitby VFG/System (1)/Output Particle Unlit Mesh` | 1 | 6522 o | `Crusader Hitby VFG_1.shader` |
| `Hidden/VFX/Crusader Hitby VFG/System (2)/Output Particle Quad` | 1 | 774 o | `Crusader Hitby VFG.shader` |
| `Hidden/VFX/Crusader Hitby VFG/System/Output Particle Unlit Mesh` | 1 | 6518 o | `Crusader Hitby VFG_0.shader` |
| `Hidden/VFX/Crusader_Shell_VFG/System/Output Particle Lit Mesh` | 1 | 4923 o | `Crusader_Shell_VFG.shader` |
| `Hidden/VFX/DeathSmokeTrail/System/Output Particle Octagon` | 1 | 770 o | `DeathSmokeTrail.shader` |
| `Hidden/VFX/DeathSmokeTrail_Instanced/System/Output Particle Octagon` | 1 | 780 o | `DeathSmokeTrail_Instanced.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (1)/SmallMesh02` | 1 | 767 o | `DEP_VFX_GenericDeath_5.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (11)/Output Particle Quad` | 1 | 777 o | `DEP_VFX_GenericDeath_4.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (14)/Output Particle Quad` | 1 | 777 o | `DEP_VFX_GenericDeath.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (2)/smoke` | 1 | 5442 o | `DEP_VFX_GenericDeath_1.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (3)/sparks` | 1 | 762 o | `DEP_VFX_GenericDeath_3.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (4)/Output Particle Forward Decal` | 1 | 785 o | `DEP_VFX_GenericDeath_8.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (5)/initialExplosion` | 1 | 772 o | `DEP_VFX_GenericDeath_2.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (6)/fire` | 1 | 5441 o | `DEP_VFX_GenericDeath_6.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System (7)/Output Particle Quad` | 1 | 776 o | `DEP_VFX_GenericDeath_0.shader` |
| `Hidden/VFX/DEP_VFX_GenericDeath/System/HeavyMesh` | 1 | 761 o | `DEP_VFX_GenericDeath_7.shader` |
| `Hidden/VFX/DEP_VFX_MissileBot_HitFX/System (1)/Output Particle Quad` | 1 | 780 o | `DEP_VFX_MissileBot_HitFX_0.shader` |
| `Hidden/VFX/DEP_VFX_MissileBot_HitFX/System (2)/Output Particle Lit Mesh` | 1 | 5465 o | `DEP_VFX_MissileBot_HitFX_1.shader` |
| `Hidden/VFX/DEP_VFX_MissileBot_HitFX/System/Output Particle Quad` | 1 | 776 o | `DEP_VFX_MissileBot_HitFX.shader` |
| `Hidden/VFX/distortion tester/System/Output Particle HDRP Distortion Quad` | 1 | 785 o | `distortion tester.shader` |
| `Hidden/VFX/DragonFlyMissileTracer/System (2)/Output ParticleStrip Quad` | 1 | 783 o | `DragonFlyMissileTracer.shader` |
| `Hidden/VFX/DragonFlyMissileTrail/System (2)/Output ParticleStrip Quad` | 1 | 782 o | `DragonFlyMissileTrail.shader` |
| `Hidden/VFX/ElectricityVFG/System/Output Particle Unlit Mesh` | 1 | 4506 o | `ElectricityVFG.shader` |
| `Hidden/VFX/ember test/System/Output Particle Unlit Quad` | 1 | 4309 o | `ember test.shader` |
| `Hidden/VFX/Empty` | 1 | 729 o | `Shader/Hidden_VFX_Empty.shader` |
| `Hidden/VFX/Env_LandingDust_VFG/System/Output Particle HDRP Lit Quad` | 1 | 780 o | `Env_LandingDust_VFG.shader` |
| `Hidden/VFX/Env_Liquid Splatter_VFG/System/Output Particle Quad` | 1 | 775 o | `Env_Liquid Splatter_VFG_0.shader` |
| `Hidden/VFX/Env_Liquid Splatter_VFG/Trailing Sparks (1)/Output Particle Quad` | 1 | 788 o | `Env_Liquid Splatter_VFG_1.shader` |
| `Hidden/VFX/Env_Liquid Splatter_VFG/Trailing Sparks/Output Particle HDRP Lit Decal` | 1 | 794 o | `Env_Liquid Splatter_VFG.shader` |
| `Hidden/VFX/Env_Resource_Afterburner_VFG/distortion/Output Particle HDRP Distortion Quad` | 1 | 800 o | `Env_Resource_Afterburner_VFG_0.shader` |
| `Hidden/VFX/Env_Resource_Afterburner_VFG/System (1)/Output Particle Unlit Quad` | 1 | 4331 o | `Env_Resource_Afterburner_VFG.shader` |
| `Hidden/VFX/Env_Resource_Afterburner_VFG/System/Output Particle Unlit Mesh` | 1 | 4654 o | `Env_Resource_Afterburner_VFG_1.shader` |
| `Hidden/VFX/Env_Smoke_VFG/System/Output Particle HDRP Lit Quad` | 1 | 774 o | `Env_Smoke_VFG.shader` |
| `Hidden/VFX/Env_Thruster_VFG/System/Output Particle HDRP Lit Quad` | 1 | 777 o | `Env_Thruster_VFG.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/Debris/Output Particle Lit Mesh` | 1 | 5459 o | `ExpansionExplosion_VFG_1.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/ground smoke radial/Output Particle HDRP Lit Octagon` | 1 | 799 o | `ExpansionExplosion_VFG_2.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/Spark Head/Output Particle Quad` | 1 | 778 o | `ExpansionExplosion_VFG_3.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/System (1)/Output Particle HDRP Lit Quad` | 1 | 787 o | `ExpansionExplosion_VFG.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/System (3)/Output Particle HDRP Distortion Quad` | 1 | 794 o | `ExpansionExplosion_VFG_0.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/Top Explosion/Output Particle HDRP Lit Octagon` | 1 | 793 o | `ExpansionExplosion_VFG_5.shader` |
| `Hidden/VFX/ExpansionExplosion_VFG/Top Shockwave/Output Particle Quad` | 1 | 781 o | `ExpansionExplosion_VFG_4.shader` |
| `Hidden/VFX/FalconMissileTrail/System (2)/Output Particle Forward Decal` | 1 | 783 o | `FalconMissileTrail.shader` |
| `Hidden/VFX/FalconMissileTrail/System/Output ParticleStrip Quad` | 1 | 775 o | `FalconMissileTrail_0.shader` |
| `Hidden/VFX/FalconMuzzleFlash_VFG/Per Spark Count/Output Particle Quad` | 1 | 782 o | `FalconMuzzleFlash_VFG.shader` |
| `Hidden/VFX/FalconMuzzleFlash_VFG/System (1)/Output Particle Unlit Mesh` | 1 | 6525 o | `FalconMuzzleFlash_VFG_0.shader` |
| `Hidden/VFX/FalconMuzzleFlash_VFG/System/Output Particle Forward Decal` | 1 | 782 o | `FalconMuzzleFlash_VFG_1.shader` |
| `Hidden/VFX/Fire_Instanced_VFG/System/Output Particle Octagon` | 1 | 773 o | `Fire_Instanced_VFG.shader` |
| `Hidden/VFX/Flash Cone/System/Output Particle Quad` | 1 | 762 o | `Flash Cone.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (1)/rocks` | 1 | 4506 o | `Generic_Splash_VFG_0.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (15)/Output Particle HDRP Distortion Quad` | 1 | 791 o | `Generic_Splash_VFG_6.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (16)/Output Particle Unlit Mesh` | 1 | 4515 o | `Generic_Splash_VFG_3.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (17)/Output Particle Unlit Mesh` | 1 | 4741 o | `Generic_Splash_VFG_2.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (2)/Shockwave Sphere` | 1 | 4300 o | `Generic_Splash_VFG_4.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (21)/Output Particle Quad` | 1 | 775 o | `Generic_Splash_VFG_8.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (22)/Output Particle Quad` | 1 | 775 o | `Generic_Splash_VFG.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (25)/Output Particle Quad` | 1 | 775 o | `Generic_Splash_VFG_1.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System (8)/sparks` | 1 | 760 o | `Generic_Splash_VFG_5.shader` |
| `Hidden/VFX/Generic_Splash_VFG/System/Output Particle HDRP Lit Octagon` | 1 | 782 o | `Generic_Splash_VFG_7.shader` |
| `Hidden/VFX/GuardianShield_Sphere_VFG/System/Output Particle Unlit Mesh` | 1 | 4578 o | `RGame/Content/Units/Combat Units/GuardianShield/GuardianShield_Sphere_VFG.shader` |
| `Hidden/VFX/GunbotMuzzleFlash_VFG/System (1)/Output Particle Quad` | 1 | 777 o | `GunbotMuzzleFlash_VFG_0.shader` |
| `Hidden/VFX/GunbotMuzzleFlash_VFG/System (3)/Output Particle Unlit Mesh` | 1 | 4743 o | `GunbotMuzzleFlash_VFG.shader` |
| `Hidden/VFX/GunbotMuzzleFlash_VFG/System/Output Particle Unlit Quad` | 1 | 4739 o | `GunbotMuzzleFlash_VFG_1.shader` |
| `Hidden/VFX/GunbotOverclockBarrel/System/Output Particle Unlit Mesh` | 1 | 4342 o | `GunbotOverclockBarrel.shader` |
| `Hidden/VFX/HitByBullets_VFG/System (2)/Output ParticleStrip Line` | 1 | 777 o | `HitByBullets_VFG_0.shader` |
| `Hidden/VFX/HitByBullets_VFG/System (3)/Output Particle Quad` | 1 | 772 o | `HitByBullets_VFG_1.shader` |
| `Hidden/VFX/HitByBullets_VFG/System (4)/Output Particle Quad` | 1 | 772 o | `HitByBullets_VFG.shader` |
| `Hidden/VFX/HQ Damage Instanced VFG/System (5)/Output Particle Octagon` | 1 | 782 o | `HQ Damage Instanced VFG.shader` |
| `Hidden/VFX/HQ Damage Instanced VFG/System/Output Particle Unlit Mesh` | 1 | 4515 o | `HQ Damage Instanced VFG_0.shader` |
| `Hidden/VFX/HQ_Teleport_VFG/Sparkles/Output Particle Quad` | 2 | 769 o | `RGame/Content/Units/Buildings/HQ/VFX/Teleport Out/HQ_Teleport_VFG_1.shader` |
| `Hidden/VFX/HQ_Teleport_VFG/System (1)/Output Particle HDRP Distortion Quad` | 1 | 787 o | `RGame/Content/Units/Buildings/HQ/VFX/Teleport Out/HQ_Teleport_VFG_2.shader` |
| `Hidden/VFX/HQ_Teleport_VFG/System (5)/Output Particle Triangle` | 1 | 775 o | `RGame/Content/Units/Buildings/HQ/VFX/Teleport Out/HQ_Teleport_VFG_0.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (10)/Output Particle Quad` | 1 | 780 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_7.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (13)/Output ParticleStrip Quad` | 1 | 785 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_6.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (15)/Output Particle Quad` | 1 | 780 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_1.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (17)/Output Particle Quad` | 1 | 780 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_5.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (2)/Output Particle Quad` | 1 | 779 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_4.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (20)/Output ParticleStrip Quad` | 1 | 785 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (4)/Output Particle Quad` | 1 | 779 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_3.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (6)/Output ParticleStrip Quad` | 1 | 784 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_0.shader` |
| `Hidden/VFX/HQ_Twitch_Fireworks_VFG/System (8)/Output Particle Quad` | 1 | 779 o | `RGame/Content/Units/Buildings/HQ/VFX/Twitch Fireworks/HQ_Twitch_Fireworks_VFG_2.shader` |
| `Hidden/VFX/HQLoopingElectricity_Instanced/System/Output Particle Unlit Mesh` | 1 | 4522 o | `HQLoopingElectricity_Instanced.shader` |
| `Hidden/VFX/HQLoopingElectricityVFG/System/Output Particle Unlit Mesh` | 1 | 4515 o | `HQLoopingElectricityVFG.shader` |
| `Hidden/VFX/Hud_VFX/System (1)/Output Particle Quad` | 1 | 763 o | `Hud_VFX_5.shader` |
| `Hidden/VFX/Hud_VFX/System (2)/Output Particle Quad` | 1 | 763 o | `Hud_VFX_4.shader` |
| `Hidden/VFX/Hud_VFX/System (3)/Output Particle Quad` | 1 | 763 o | `Hud_VFX.shader` |
| `Hidden/VFX/Hud_VFX/System (4)/Output Particle Quad` | 1 | 763 o | `Hud_VFX_2.shader` |
| `Hidden/VFX/Hud_VFX/System (5)/Output Particle Quad` | 1 | 763 o | `Hud_VFX_3.shader` |
| `Hidden/VFX/Hud_VFX/System (6)/sparks` | 1 | 749 o | `Hud_VFX_1.shader` |
| `Hidden/VFX/Hud_VFX/System/Output Particle Quad` | 1 | 759 o | `Hud_VFX_0.shader` |
| `Hidden/VFX/InstancedMissileTrail_VFG/Sonic Ring/Output Particle Quad` | 1 | 781 o | `InstancedMissileTrail_VFG_0.shader` |
| `Hidden/VFX/InstancedMissileTrail_VFG/Trail Bodies/Output ParticleStrip Quad` | 1 | 788 o | `InstancedMissileTrail_VFG.shader` |
| `Hidden/VFX/InstancedMissileTrailExample/Trail Bodies/Output ParticleStrip Quad` | 1 | 791 o | `InstancedMissileTrailExample.shader` |
| `Hidden/VFX/InstancedSwarmMissileExample2_VFG/Trail Bodies/Output ParticleStrip Quad` | 1 | 796 o | `InstancedSwarmMissileExample2_VFG.shader` |
| `Hidden/VFX/InstancedSwarmMissileExample_VFG/Trail Bodies/Output ParticleStrip Quad` | 1 | 795 o | `InstancedSwarmMissileExample_VFG.shader` |
| `Hidden/VFX/Kraken_Arc/System (2)/Output ParticleStrip Unlit Quad` | 1 | 4511 o | `Kraken_Arc_0.shader` |
| `Hidden/VFX/Kraken_Arc/System/Output ParticleStrip Unlit Quad` | 1 | 4507 o | `Kraken_Arc.shader` |
| `Hidden/VFX/KrakenHalo_VFG/System/Output Particle Unlit Mesh` | 1 | 4280 o | `KrakenHalo_VFG.shader` |
| `Hidden/VFX/KrakenHalo_VFG/Trailing Sparks/Output Particle Quad` | 1 | 775 o | `KrakenHalo_VFG_0.shader` |
| `Hidden/VFX/MeleeDamage_Attached_VFG/System (1)/Output Particle Unlit Quad` | 1 | 4746 o | `MeleeDamage_Attached_VFG_0.shader` |
| `Hidden/VFX/MeleeDamage_Attached_VFG/System (2)/Output Particle Quad` | 1 | 780 o | `MeleeDamage_Attached_VFG_1.shader` |
| `Hidden/VFX/MeleeDamage_Attached_VFG/System (3)/Output Particle Quad` | 1 | 780 o | `MeleeDamage_Attached_VFG_2.shader` |
| `Hidden/VFX/MeleeDamage_Attached_VFG/System/Output Particle Unlit Quad` | 1 | 4742 o | `MeleeDamage_Attached_VFG.shader` |
| `Hidden/VFX/MeleeDamage_VFG/System (1)/Output Particle Unlit Quad` | 1 | 4737 o | `MeleeDamage_VFG_2.shader` |
| `Hidden/VFX/MeleeDamage_VFG/System (2)/Output Particle Quad` | 1 | 771 o | `MeleeDamage_VFG.shader` |
| `Hidden/VFX/MeleeDamage_VFG/System (3)/Output Particle Quad` | 1 | 771 o | `MeleeDamage_VFG_0.shader` |
| `Hidden/VFX/MeleeDamage_VFG/System/Output Particle Unlit Quad` | 1 | 4733 o | `MeleeDamage_VFG_1.shader` |
| `Hidden/VFX/MissileLaunchSmoke_VFG/System (4)/Output Particle HDRP Lit Octagon` | 1 | 790 o | `Shader/Hidden_VFX_MissileLaunchSmoke_VFG_System (4)_Output Particle HDRP Lit Octagon.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Global Flare 2 Init/Output Particle Unlit Mesh` | 1 | 4746 o | `MuzzleFlash_VFG_0.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Global Flare Init/Output Particle Unlit Mesh` | 1 | 4744 o | `MuzzleFlash_VFG_4.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Per Burst Flash/Output Particle Unlit Mesh` | 1 | 4742 o | `MuzzleFlash_VFG_3.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Per Burst Flash2/Output Particle Unlit Mesh` | 1 | 4743 o | `MuzzleFlash_VFG_2.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Per Ring Count/Output Particle Unlit Mesh` | 1 | 4741 o | `MuzzleFlash_VFG_1.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Per Ring2 Count/Output Particle Unlit Mesh` | 1 | 4742 o | `MuzzleFlash_VFG_5.shader` |
| `Hidden/VFX/MuzzleFlash_VFG/Per Spark Count/Output Particle Quad` | 1 | 776 o | `MuzzleFlash_VFG.shader` |
| `Hidden/VFX/Orbital beam vfg/beam back/beam back` | 1 | 4628 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital beam vfg.shader` |
| `Hidden/VFX/Orbital beam vfg/beam outer/beam outer` | 1 | 4630 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital beam vfg_0.shader` |
| `Hidden/VFX/Orbital beam vfg/inner beam/iner beam` | 1 | 4629 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital beam vfg_3.shader` |
| `Hidden/VFX/Orbital beam vfg/System (1)/Output Particle Quad` | 1 | 772 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital beam vfg_2.shader` |
| `Hidden/VFX/Orbital beam vfg/System/Output Particle Quad` | 1 | 768 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital beam vfg_1.shader` |
| `Hidden/VFX/Orbital sparks VFG/celestial flakes?/Output Particle Quad` | 1 | 781 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital sparks VFG.shader` |
| `Hidden/VFX/Orbital sparks VFG/general sparks/Output Particle Quad` | 1 | 778 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/Orbital sparks VFG_0.shader` |
| `Hidden/VFX/OverclockAfterburner/System (1)/burneroutline` | 1 | 4637 o | `OverclockAfterburner_4.shader` |
| `Hidden/VFX/OverclockAfterburner/System (1)/innerBurner` | 1 | 4635 o | `OverclockAfterburner_0.shader` |
| `Hidden/VFX/OverclockAfterburner/System (1)/outerBurner` | 1 | 4635 o | `OverclockAfterburner_2.shader` |
| `Hidden/VFX/OverclockAfterburner/System/Haze` | 1 | 4624 o | `OverclockAfterburner_1.shader` |
| `Hidden/VFX/OverclockAfterburner/System/InnerPlume` | 1 | 4630 o | `OverclockAfterburner_3.shader` |
| `Hidden/VFX/OverclockAfterburner/System/OuterPlume` | 1 | 4630 o | `OverclockAfterburner.shader` |
| `Hidden/VFX/plane collision trigger against SDF/System (2)/Output Particle Quad` | 1 | 791 o | `plane collision trigger against SDF_0.shader` |
| `Hidden/VFX/plane collision trigger against SDF/System/Output Particle Quad` | 1 | 787 o | `plane collision trigger against SDF.shader` |
| `Hidden/VFX/RecallAnnouncement_VFG/System (4)/Output Particle HDRP Distortion Quad` | 1 | 794 o | `RecallAnnouncement_VFG.shader` |
| `Hidden/VFX/RecallAnnouncement_VFG/System/Output Particle Quad` | 1 | 774 o | `RecallAnnouncement_VFG_0.shader` |
| `Hidden/VFX/RecallBirth_VFG/System (5)/Output Particle Mesh` | 1 | 771 o | `RecallBirth_VFG.shader` |
| `Hidden/VFX/RecallBirth_VFG/System/Output Particle Quad` | 1 | 767 o | `RecallBirth_VFG_0.shader` |
| `Hidden/VFX/RecallHunter_VFG/System (2)/Output Particle Quad` | 1 | 772 o | `RecallHunter_VFG_0.shader` |
| `Hidden/VFX/RecallHunter_VFG/System/Output Particle Quad` | 1 | 768 o | `RecallHunter_VFG.shader` |
| `Hidden/VFX/RecallWindup_VFG/System (4)/Output Particle HDRP Distortion Quad` | 1 | 788 o | `RecallWindup_VFG.shader` |
| `Hidden/VFX/RecallWindup_VFG/System/Output Particle Quad` | 1 | 768 o | `RecallWindup_VFG_0.shader` |
| `Hidden/VFX/RocketTrail/Ribbon/Output ParticleStrip Quad` | 1 | 768 o | `RocketTrail.shader` |
| `Hidden/VFX/SDFCircuits/System (2)/Output ParticleStrip Line` | 1 | 772 o | `SDFCircuits.shader` |
| `Hidden/VFX/ShellEjection_VFG/System/Output Particle Lit Mesh` | 1 | 4922 o | `ShellEjection_VFG.shader` |
| `Hidden/VFX/ShockerMuzzleFlash_VFG/System (1)/Output Particle Quad` | 1 | 778 o | `ShockerMuzzleFlash_VFG_2.shader` |
| `Hidden/VFX/ShockerMuzzleFlash_VFG/System (3)/Output Particle Unlit Mesh` | 1 | 4744 o | `ShockerMuzzleFlash_VFG_0.shader` |
| `Hidden/VFX/ShockerMuzzleFlash_VFG/System (4)/Output Particle Unlit Mesh` | 1 | 4744 o | `ShockerMuzzleFlash_VFG_3.shader` |
| `Hidden/VFX/ShockerMuzzleFlash_VFG/System (5)/Output Particle Unlit Mesh` | 1 | 4744 o | `ShockerMuzzleFlash_VFG_1.shader` |
| `Hidden/VFX/ShockerMuzzleFlash_VFG/System (6)/Output Particle Forward Decal` | 1 | 787 o | `ShockerMuzzleFlash_VFG_4.shader` |
| `Hidden/VFX/ShockerMuzzleFlash_VFG/System/Output Particle Unlit Mesh` | 1 | 4740 o | `ShockerMuzzleFlash_VFG.shader` |
| `Hidden/VFX/shrapnel_vfg/System/Output Particle Mesh` | 1 | 764 o | `shrapnel_vfg.shader` |
| `Hidden/VFX/SmokeMissileTrail/System/Output ParticleStrip Quad` | 1 | 774 o | `SmokeMissileTrail.shader` |
| `Hidden/VFX/SniperMissileTrail/System (2)/Output Particle Quad` | 1 | 774 o | `SniperMissileTrail_1.shader` |
| `Hidden/VFX/SniperMissileTrail/System (3)/Output Particle Forward Decal` | 1 | 783 o | `SniperMissileTrail.shader` |
| `Hidden/VFX/SniperMissileTrail/System/Output ParticleStrip Quad` | 1 | 775 o | `SniperMissileTrail_0.shader` |
| `Hidden/VFX/SniperTracer/System/Output Particle Quad` | 1 | 764 o | `SniperTracer.shader` |
| `Hidden/VFX/SnowGlobe_VFG/Snow/Output Particle Quad` | 1 | 763 o | `RGame/Content/Units/Buildings/HQ/VFX/SnowGlobe/SnowGlobe_VFG.shader` |
| `Hidden/VFX/SnowGlobe_VFG/System/Output Particle Mesh` | 1 | 765 o | `RGame/Content/Units/Buildings/HQ/VFX/SnowGlobe/SnowGlobe_VFG_0.shader` |
| `Hidden/VFX/sonic rings/System/Output Particle HDRP Lit Mesh` | 1 | 772 o | `sonic rings.shader` |
| `Hidden/VFX/SpeedDriven_AfterBurner_VFG/System (1)/Output Particle Quad` | 1 | 783 o | `SpeedDriven_AfterBurner_VFG.shader` |
| `Hidden/VFX/SpeedDriven_AfterBurner_VFG/System/Output Particle Unlit Mesh` | 1 | 4653 o | `SpeedDriven_AfterBurner_VFG_0.shader` |
| `Hidden/VFX/StylizedSteam/System/Output Particle Unlit Quad` | 1 | 4359 o | `StylizedSteam.shader` |
| `Hidden/VFX/swarming missile example VFG/Trail Bodies/Output ParticleStrip Quad` | 1 | 791 o | `swarming missile example VFG.shader` |
| `Hidden/VFX/Tracer_2D/System/Output Particle Quad` | 1 | 761 o | `Tracer_2D.shader` |
| `Hidden/VFX/Tracer_3D/System (3)/Output Particle Quad` | 1 | 765 o | `Tracer_3D_0.shader` |
| `Hidden/VFX/Tracer_3D/System/Output Particle Unlit Mesh` | 1 | 4501 o | `Tracer_3D.shader` |
| `Hidden/VFX/Tracer_Beam/System/Beam Mesh` | 1 | 752 o | `Tracer_Beam.shader` |
| `Hidden/VFX/Tracer_Beam_Orbital/System/Beam Mesh` | 1 | 760 o | `Tracer_Beam_Orbital.shader` |
| `Hidden/VFX/Tracer_Mesh/System/Output Particle Mesh` | 1 | 763 o | `Tracer_Mesh.shader` |
| `Hidden/VFX/Tracer_PBR_Mesh/System (2)/Output ParticleStrip Quad` | 1 | 776 o | `Tracer_PBR_Mesh.shader` |
| `Hidden/VFX/Tracer_PBR_Mesh/System/Output Particle Lit Mesh` | 1 | 4920 o | `Tracer_PBR_Mesh_0.shader` |
| `Hidden/VFX/Tracer_Splash_Cone/System (1)/Output Particle Quad` | 1 | 774 o | `Tracer_Splash_Cone.shader` |
| `Hidden/VFX/trail tester/Trail Bodies/Output ParticleStrip Quad` | 1 | 775 o | `trail tester.shader` |
| `Hidden/VFX/VFG_Crater/System/Output Particle HDRP Lit Decal` | 1 | 772 o | `VFG_Crater.shader` |
| `Hidden/VFX/VFG_Heal/System/Output Particle Quad` | 1 | 760 o | `VFG_Heal.shader` |
| `Hidden/VFX/VFG_Shade_Trail/Ribbon/Output ParticleStrip Quad` | 1 | 772 o | `VFG_Shade_Trail.shader` |
| `Hidden/VFX/VFG_simple smoke/System/Output Particle Lit Octagon` | 1 | 5408 o | `VFG_simple smoke.shader` |
| `Hidden/VFX/VFG_Splatter/System/Output Particle HDRP Lit Decal` | 1 | 774 o | `VFG_Splatter.shader` |
| `Hidden/VFX/VFG_Spray/System (1)/Output Particle Quad` | 1 | 765 o | `VFG_Spray.shader` |
| `Hidden/VFX/VFG_Spray/System/Output Particle HDRP Lit Quad` | 1 | 770 o | `VFG_Spray_0.shader` |
| `Hidden/VFX/VFX Tester/System (1)/Output Particle HDRP Lit Octagon` | 1 | 778 o | `VFX Tester.shader` |
| `Hidden/VFX/VFX Tester/System (2)/Output Particle Mesh` | 1 | 766 o | `VFX Tester_1.shader` |
| `Hidden/VFX/VFX Tester/System (3)/Output Particle Octagon` | 1 | 769 o | `VFX Tester_0.shader` |
| `Hidden/VFX/VFX Tester/System (5)/Output Particle Unlit Mesh` | 1 | 6514 o | `VFX Tester_2.shader` |
| `Hidden/VFX/VFX Tester/System/Output Particle HDRP Lit Quad` | 1 | 771 o | `VFX Tester_3.shader` |
| `Hidden/VFX/VFX_AirSplashDamage/System (2)/Output Particle Quad` | 1 | 775 o | `VFX_AirSplashDamage_1.shader` |
| `Hidden/VFX/VFX_AirSplashDamage/System (3)/Output Particle Unlit Mesh` | 1 | 4741 o | `VFX_AirSplashDamage_0.shader` |
| `Hidden/VFX/VFX_AirSplashDamage/System/Output Particle Quad` | 1 | 771 o | `VFX_AirSplashDamage.shader` |
| `Hidden/VFX/VFX_BaseD_ShellEjection/System (1)/Output Particle Mesh` | 1 | 779 o | `VFX_BaseD_ShellEjection.shader` |
| `Hidden/VFX/VFX_BaseHealing/System/Output Particle Quad` | 1 | 767 o | `VFX_BaseHealing.shader` |
| `Hidden/VFX/VFX_Clouds/System/Output Particle HDRP Lit Quad` | 1 | 771 o | `VFX_Clouds.shader` |
| `Hidden/VFX/VFX_Core_Base_Dusted/System (1)/Output Particle HDRP Lit Octagon` | 1 | 788 o | `RGame/Content/Units/Buildings/HQ/VFX/Dusted/VFX_Core_Base_Dusted_1.shader` |
| `Hidden/VFX/VFX_Core_Base_Dusted/System (2)/Output Particle Quad` | 1 | 776 o | `RGame/Content/Units/Buildings/HQ/VFX/Dusted/VFX_Core_Base_Dusted.shader` |
| `Hidden/VFX/VFX_Core_Base_Dusted/System (3)/Output Particle Quad` | 1 | 776 o | `RGame/Content/Units/Buildings/HQ/VFX/Dusted/VFX_Core_Base_Dusted_2.shader` |
| `Hidden/VFX/VFX_Core_Base_Dusted/System/Output Particle Quad` | 1 | 772 o | `RGame/Content/Units/Buildings/HQ/VFX/Dusted/VFX_Core_Base_Dusted_0.shader` |
| `Hidden/VFX/VFX_Death2.0/Explosion Bottom/Output Particle Lit Mesh` | 1 | 5459 o | `VFX_Death2.0_1.shader` |
| `Hidden/VFX/VFX_Death2.0/Explosion Top/Output Particle Lit Mesh` | 1 | 5456 o | `VFX_Death2.0_2.shader` |
| `Hidden/VFX/VFX_Death2.0/initial flash/Output Particle Quad` | 1 | 771 o | `VFX_Death2.0_0.shader` |
| `Hidden/VFX/VFX_Death2.0/Sparks/Output ParticleStrip Quad` | 1 | 769 o | `VFX_Death2.0.shader` |
| `Hidden/VFX/VFX_Death3.0/System (1)/Output Particle HDRP Lit Octagon` | 1 | 780 o | `VFX_Death3.0_0.shader` |
| `Hidden/VFX/VFX_Death3.0/System (3)/Output Particle HDRP Lit Quad` | 1 | 777 o | `VFX_Death3.0_1.shader` |
| `Hidden/VFX/VFX_Death3.0/System (7)/Output Particle Unlit Mesh` | 1 | 4508 o | `VFX_Death3.0.shader` |
| `Hidden/VFX/VFX_Dragonfly_HitFX/System (1)/Output Particle Quad` | 1 | 775 o | `VFX_Dragonfly_HitFX_1.shader` |
| `Hidden/VFX/VFX_Dragonfly_HitFX/System (7)/Output Particle HDRP Lit Octagon` | 1 | 787 o | `VFX_Dragonfly_HitFX.shader` |
| `Hidden/VFX/VFX_Dragonfly_HitFX/System/Output Particle Quad` | 1 | 771 o | `VFX_Dragonfly_HitFX_0.shader` |
| `Hidden/VFX/VFX_Flipbook_6way/System/Output Particle HDRP Lit Quad` | 1 | 778 o | `VFX_Flipbook_6way.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (10)/Output Particle Quad` | 1 | 773 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_2.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (13)/Output ParticleStrip Quad` | 1 | 778 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_6.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (15)/Output Particle Quad` | 1 | 773 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_7.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (17)/Output Particle Quad` | 1 | 773 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_3.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (2)/Output Particle Quad` | 1 | 772 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_4.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (20)/Output ParticleStrip Quad` | 1 | 778 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_1.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (4)/Output Particle Quad` | 1 | 772 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_5.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (6)/Output ParticleStrip Quad` | 1 | 777 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks.shader` |
| `Hidden/VFX/VFX_HQ_Fireworks/System (8)/Output Particle Quad` | 1 | 772 o | `RGame/Content/Units/Buildings/HQ/VFX/Fireworks/VFX_HQ_Fireworks_0.shader` |
| `Hidden/VFX/VFX_MortarMuzzleFlash/Per Ring Count/Output Particle Unlit Mesh` | 1 | 4747 o | `VFX_MortarMuzzleFlash_0.shader` |
| `Hidden/VFX/VFX_MortarMuzzleFlash/System (3)/Output Particle HDRP Lit Quad` | 1 | 786 o | `VFX_MortarMuzzleFlash.shader` |
| `Hidden/VFX/VFX_MortarMuzzleFlash/System/Output Particle Quad` | 1 | 773 o | `VFX_MortarMuzzleFlash_1.shader` |
| `Hidden/VFX/VFX_RadialSmoke/System/Output Particle Lit Mesh` | 1 | 5452 o | `VFX_RadialSmoke.shader` |
| `Hidden/VFX/VFX_Smoke_6way/System/Output Particle HDRP Lit Quad` | 1 | 775 o | `VFX_Smoke_6way.shader` |
| `Hidden/VFX/VFX_Tanky Splash Muzzle/System (1)/Output Particle Lit Mesh` | 1 | 5464 o | `VFX_Tanky Splash Muzzle_1.shader` |
| `Hidden/VFX/VFX_Tanky Splash Muzzle/System (2)/Output Particle Quad` | 1 | 779 o | `VFX_Tanky Splash Muzzle_0.shader` |
| `Hidden/VFX/VFX_Tanky Splash Muzzle/System/Output Particle Quad` | 1 | 775 o | `VFX_Tanky Splash Muzzle.shader` |
| `Hidden/VFX/VFX_Thruster/System/Output Particle Quad` | 1 | 764 o | `VFX_Thruster.shader` |
| `Hidden/VFX/VFX_Thruster_Attached/System/Output Particle Quad` | 1 | 773 o | `VFX_Thruster_Attached.shader` |
| `Hidden/VFX/VFX_Thruster_Hornet/System/Core` | 1 | 4623 o | `VFX_Thruster_Hornet.shader` |
| `Hidden/VFX/VFX_Thruster_Hornet/System/Mid` | 1 | 4622 o | `VFX_Thruster_Hornet_0.shader` |
| `Hidden/VFX/VFX_Thruster_SpeedDriven/System/Output Particle Quad` | 1 | 776 o | `VFX_Thruster_SpeedDriven.shader` |
| `Hidden/VFX/VFX_UI_SparkeTest/System/Output Particle Quad` | 1 | 769 o | `Shader/Hidden_VFX_VFX_UI_SparkeTest_System_Output Particle Quad.shader` |
| `Hidden/VFX/VFXGraph_Mist/System/Output Particle HDRP Lit Quad` | 1 | 774 o | `VFXGraph_Mist.shader` |
| `Hidden/VFX/WaspBladeGlow_Vfx/System/Output Particle Unlit Mesh` | 1 | 4295 o | `WaspBladeGlow_Vfx.shader` |
| `Hidden/VFX/WIP_Arc 1/System (1)/Output ParticleStrip Quad` | 1 | 770 o | `WIP_Arc 1.shader` |
| `Hidden/VFX/WIP_Arc 2/System (1)/Output ParticleStrip Quad` | 1 | 770 o | `WIP_Arc 2.shader` |
| `Hidden/VFX/WIP_Arc_3/System/Output ParticleStrip Unlit Quad` | 1 | 4506 o | `WIP_Arc_3.shader` |
| `Hidden/VFX/WIP_Arc_4/System/Output ParticleStrip Unlit Quad` | 1 | 4506 o | `WIP_Arc_4.shader` |
| `Hidden/VFX/WIP_Arc_5/System/Output ParticleStrip Unlit Quad` | 1 | 4506 o | `WIP_Arc_5.shader` |
| `Hidden/VFX/worker sparks and flash vfx/System/Output Particle Quad` | 1 | 779 o | `Shader/Hidden_VFX_worker sparks and flash vfx_System_Output Particle Quad.shader` |
| `Hidden/VFX/worker sparks instanced VFG/System/Output Particle Quad` | 1 | 779 o | `worker sparks instanced VFG.shader` |
| `Hidden/VFX/worker sparks VFG/System/Output Particle Quad` | 1 | 769 o | `worker sparks VFG.shader` |
| `Hidden/VFX/WorldShapeEmitterMVP/System (1)/Output Particle Quad` | 1 | 776 o | `WorldShapeEmitterMVP.shader` |

## Fallback moteur (magenta) — 176 fichiers, 63 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `Hidden/Core/FallbackError` | 53 | 738 o | `Shader/Hidden_Core_FallbackError_9.shader` |
| `Hidden/HDRP/ApplyDistortion` | 1 | 860 o | `Shader/Hidden_HDRP_ApplyDistortion.shader` |
| `Hidden/HDRP/Blit` | 1 | 729 o | `Shader/Hidden_HDRP_Blit.shader` |
| `Hidden/HDRP/BlitColorAndDepth` | 1 | 742 o | `Shader/Hidden_HDRP_BlitColorAndDepth.shader` |
| `Hidden/HDRP/CameraMotionVectors` | 1 | 868 o | `Shader/Hidden_HDRP_CameraMotionVectors.shader` |
| `Hidden/HDRP/CharlieConvolve` | 1 | 740 o | `Shader/Hidden_HDRP_CharlieConvolve.shader` |
| `Hidden/HDRP/ClearBlack` | 1 | 735 o | `Shader/Hidden_HDRP_ClearBlack.shader` |
| `Hidden/HDRP/ClearStencilBuffer` | 1 | 805 o | `Shader/Hidden_HDRP_ClearStencilBuffer.shader` |
| `Hidden/HDRP/ColorResolve` | 1 | 737 o | `Shader/Hidden_HDRP_ColorResolve.shader` |
| `Hidden/HDRP/CombineLighting` | 1 | 860 o | `Shader/Hidden_HDRP_CombineLighting.shader` |
| `Hidden/HDRP/CompositeUI` | 1 | 736 o | `Shader/Hidden_HDRP_CompositeUI.shader` |
| `Hidden/HDRP/CopyDepthBuffer` | 1 | 770 o | `Shader/Hidden_HDRP_CopyDepthBuffer.shader` |
| `Hidden/HDRP/CopyStencilBuffer` | 1 | 862 o | `Shader/Hidden_HDRP_CopyStencilBuffer.shader` |
| `Hidden/HDRP/CustomClear` | 1 | 736 o | `Shader/Hidden_HDRP_CustomClear.shader` |
| `Hidden/HDRP/CustomPassRenderersUtils` | 1 | 749 o | `Shader/Hidden_HDRP_CustomPassRenderersUtils.shader` |
| `Hidden/HDRP/CustomPassUtils` | 1 | 740 o | `Shader/Hidden_HDRP_CustomPassUtils.shader` |
| `Hidden/HDRP/DebugBlitQuad` | 1 | 738 o | `Shader/Hidden_HDRP_DebugBlitQuad.shader` |
| `Hidden/HDRP/DebugColorPicker` | 1 | 741 o | `Shader/Hidden_HDRP_DebugColorPicker.shader` |
| `Hidden/HDRP/DebugDisplayLatlong` | 1 | 744 o | `Shader/Hidden_HDRP_DebugDisplayLatlong.shader` |
| `Hidden/HDRP/DebugExposure` | 1 | 738 o | `Shader/Hidden_HDRP_DebugExposure.shader` |
| `Hidden/HDRP/DebugFullScreen` | 1 | 740 o | `Shader/Hidden_HDRP_DebugFullScreen.shader` |
| `Hidden/HDRP/DebugHDR` | 1 | 733 o | `Shader/Hidden_HDRP_DebugHDR.shader` |
| `Hidden/HDRP/DebugLightVolumes` | 1 | 858 o | `Shader/Hidden_HDRP_DebugLightVolumes.shader` |
| `Hidden/HDRP/DebugLocalVolumetricFogAtlas` | 1 | 753 o | `Shader/Hidden_HDRP_DebugLocalVolumetricFogAtlas.shader` |
| `Hidden/HDRP/DebugViewMaterialGBuffer` | 1 | 749 o | `Shader/Hidden_HDRP_DebugViewMaterialGBuffer.shader` |
| `Hidden/HDRP/DebugViewTiles` | 1 | 739 o | `Shader/Hidden_HDRP_DebugViewTiles.shader` |
| `Hidden/HDRP/Deferred` | 1 | 890 o | `Shader/Hidden_HDRP_Deferred.shader` |
| `Hidden/HDRP/DeferredTile` | 1 | 916 o | `Shader/Hidden_HDRP_DeferredTile.shader` |
| `Hidden/HDRP/DepthValues` | 1 | 736 o | `Shader/Hidden_HDRP_DepthValues.shader` |
| `Hidden/HDRP/DLSSBiasColorMask` | 1 | 862 o | `Shader/Hidden_HDRP_DLSSBiasColorMask.shader` |
| `Hidden/HDRP/DownsampleDepth` | 1 | 740 o | `Shader/Hidden_HDRP_DownsampleDepth.shader` |
| `Hidden/HDRP/FallbackError` | 53 | 776 o | `Shader/Hidden_HDRP_FallbackError_9.shader` |
| `Hidden/HDRP/FinalPass` | 1 | 734 o | `Shader/Hidden_HDRP_FinalPass.shader` |
| `Hidden/HDRP/GGXConvolve` | 1 | 736 o | `Shader/Hidden_HDRP_GGXConvolve.shader` |
| `Hidden/HDRP/InitTransparentUIBackground` | 1 | 1148 o | `Shader/Hidden_HDRP_InitTransparentUIBackground.shader` |
| `Hidden/HDRP/IntegrateHDRI` | 1 | 791 o | `Shader/Hidden_HDRP_IntegrateHDRI.shader` |
| `Hidden/HDRP/LensFlareDataDriven` | 1 | 744 o | `Shader/Hidden_HDRP_LensFlareDataDriven.shader` |
| `Hidden/HDRP/Material/Decal/DecalNormalBuffer` | 1 | 953 o | `Shader/Hidden_HDRP_Material_Decal_DecalNormalBuffer.shader` |
| `Hidden/HDRP/MaterialError` | 1 | 776 o | `Shader/Hidden_HDRP_MaterialError.shader` |
| `Hidden/HDRP/MaterialLoading` | 1 | 740 o | `Shader/Hidden_HDRP_MaterialLoading.shader` |
| `Hidden/HDRP/MotionVecResolve` | 1 | 741 o | `Shader/Hidden_HDRP_MotionVecResolve.shader` |
| `Hidden/HDRP/OpaqueAtmosphericScattering` | 1 | 752 o | `Shader/Hidden_HDRP_OpaqueAtmosphericScattering.shader` |
| `Hidden/HDRP/preIntegratedFGD_CharlieFabricLambert` | 1 | 762 o | `Shader/Hidden_HDRP_preIntegratedFGD_CharlieFabricLambert.shader` |
| `Hidden/HDRP/PreIntegratedFGD_CookTorrance` | 1 | 754 o | `Shader/Hidden_HDRP_PreIntegratedFGD_CookTorrance.shader` |
| `Hidden/HDRP/preIntegratedFGD_GGXDisneyDiffuse` | 1 | 758 o | `Shader/Hidden_HDRP_preIntegratedFGD_GGXDisneyDiffuse.shader` |
| `Hidden/HDRP/PreIntegratedFGD_Marschner` | 1 | 751 o | `Shader/Hidden_HDRP_PreIntegratedFGD_Marschner.shader` |
| `Hidden/HDRP/PreIntegratedFGD_Ward` | 1 | 746 o | `Shader/Hidden_HDRP_PreIntegratedFGD_Ward.shader` |
| `Hidden/HDRP/ProbeVolumeDebug` | 1 | 741 o | `Shader/Hidden_HDRP_ProbeVolumeDebug.shader` |
| `Hidden/HDRP/ProbeVolumeOffsetDebug` | 1 | 747 o | `Shader/Hidden_HDRP_ProbeVolumeOffsetDebug.shader` |
| `Hidden/HDRP/ScreenSpaceShadows` | 1 | 743 o | `Shader/Hidden_HDRP_ScreenSpaceShadows.shader` |
| `Hidden/HDRP/Sky/CloudLayer` | 1 | 739 o | `Shader/Hidden_HDRP_Sky_CloudLayer.shader` |
| `Hidden/HDRP/Sky/GradientSky` | 1 | 740 o | `Shader/Hidden_HDRP_Sky_GradientSky.shader` |
| `Hidden/HDRP/Sky/HDRISky` | 1 | 736 o | `Shader/Hidden_HDRP_Sky_HDRISky.shader` |
| `Hidden/HDRP/Sky/PbrSky` | 1 | 735 o | `Shader/Hidden_HDRP_Sky_PbrSky.shader` |
| `Hidden/HDRP/Sky/ProceduralSky` | 1 | 742 o | `Resources/proceduralsky.shader` |
| `Hidden/HDRP/TemporalAA` | 1 | 855 o | `Shader/Hidden_HDRP_TemporalAA.shader` |
| `Hidden/HDRP/UI_Compositing` | 2 | 1140 o | `Shader/Hidden_HDRP_UI_Compositing_0.shader` |
| `Hidden/HDRP/UpsampleTransparent` | 1 | 744 o | `Shader/Hidden_HDRP_UpsampleTransparent.shader` |
| `Hidden/HDRP/VolumetricCloudsCombine` | 1 | 748 o | `Shader/Hidden_HDRP_VolumetricCloudsCombine.shader` |
| `Hidden/HDRP/WaterCaustics` | 1 | 738 o | `Shader/Hidden_HDRP_WaterCaustics.shader` |
| `Hidden/HDRP/XRMirrorView` | 1 | 737 o | `Shader/Hidden_HDRP_XRMirrorView.shader` |
| `Hidden/HDRP/XROcclusionMesh` | 1 | 740 o | `Shader/Hidden_HDRP_XROcclusionMesh.shader` |
| `Hidden/Shader Graph/FallbackError` | 9 | 746 o | `Shader/Hidden_Shader Graph_FallbackError_7.shader` |

## Shader Graph projet — 63 fichiers, 63 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `Shader Graphs/AfterBurnerShader` | 1 | 4612 o | `AfterBurnerShader.shader` |
| `Shader Graphs/bird_SG` | 1 | 4793 o | `bird_SG.shader` |
| `Shader Graphs/birds_SGVFXGraphVersion` | 1 | 4809 o | `birds_SGVFXGraphVersion.shader` |
| `Shader Graphs/BloomComposition` | 1 | 1552 o | `Shader/Shader Graphs_BloomComposition.shader` |
| `Shader Graphs/BurstArcShaderTest_SG` | 1 | 4291 o | `BurstArcShaderTest_SG.shader` |
| `Shader Graphs/Cel` | 1 | 4200 o | `Cel.shader` |
| `Shader Graphs/cloud pierce shader` | 1 | 4406 o | `RGame/Content/Units/Buildings/HQ/VFX/Orbital Heat Beam/cloud pierce shader.shader` |
| `Shader Graphs/ConfirmArrows` | 1 | 4307 o | `ConfirmArrows.shader` |
| `Shader Graphs/ConfirmArrowsPath` | 1 | 4677 o | `ConfirmArrowsPath.shader` |
| `Shader Graphs/ConfirmCenter` | 1 | 4592 o | `ConfirmCenter.shader` |
| `Shader Graphs/ConfirmCenterBeam` | 1 | 4468 o | `ConfirmCenterBeam.shader` |
| `Shader Graphs/DeathSmokeShader` | 1 | 5424 o | `DeathSmokeShader.shader` |
| `Shader Graphs/Distort Shader` | 1 | 4320 o | `Distort Shader.shader` |
| `Shader Graphs/DragonflyExhaustShader` | 1 | 4364 o | `DragonflyExhaustShader.shader` |
| `Shader Graphs/ember` | 1 | 4273 o | `ember.shader` |
| `Shader Graphs/Fresnel` | 1 | 4229 o | `Shader/Shader Graphs_Fresnel.shader` |
| `Shader Graphs/Fx_explosion_add_SG` | 1 | 4493 o | `Fx_explosion_add_SG.shader` |
| `Shader Graphs/Fx_explosion_alpha_SG` | 1 | 4504 o | `Fx_explosion_alpha_SG.shader` |
| `Shader Graphs/Fx_explosion_alpha_SG_UV_Fix` | 1 | 4502 o | `Fx_explosion_alpha_SG_UV_Fix.shader` |
| `Shader Graphs/Generic VFX 3D Object PBR Shader` | 1 | 4908 o | `Generic VFX 3D Object PBR Shader.shader` |
| `Shader Graphs/GuardianShield` | 1 | 4536 o | `Shader/Shader Graphs_GuardianShield.shader` |
| `Shader Graphs/GuardianShield_og` | 1 | 5487 o | `Shader/Shader Graphs_GuardianShield_og.shader` |
| `Shader Graphs/HDRParticle` | 1 | 4493 o | `HDRParticle.shader` |
| `Shader Graphs/HexTileUnlit` | 1 | 4133 o | `HexTileUnlit.shader` |
| `Shader Graphs/KrakenHalo_SG` | 1 | 4248 o | `KrakenHalo_SG.shader` |
| `Shader Graphs/KrakenShield` | 1 | 4490 o | `KrakenShield.shader` |
| `Shader Graphs/LightningParticles` | 1 | 4479 o | `LightningParticles.shader` |
| `Shader Graphs/muzzle` | 1 | 4190 o | `muzzle.shader` |
| `Shader Graphs/MuzzleFlashShaderGraph` | 1 | 4709 o | `MuzzleFlashShaderGraph.shader` |
| `Shader Graphs/neon lines shader` | 1 | 4352 o | `Shader/Shader Graphs_neon lines shader.shader` |
| `Shader Graphs/Ore_ShaderGraph` | 1 | 5795 o | `Ore_ShaderGraph.shader` |
| `Shader Graphs/OverclockShader` | 1 | 4305 o | `OverclockShader.shader` |
| `Shader Graphs/ProceduralFire_SG` | 1 | 4722 o | `ProceduralFire_SG.shader` |
| `Shader Graphs/Random Rotation Shader` | 1 | 4322 o | `Random Rotation Shader.shader` |
| `Shader Graphs/SFX_DissolveShader` | 1 | 4891 o | `SFX_DissolveShader.shader` |
| `Shader Graphs/SG_Army3DHologram_Lit` | 1 | 10037 o | `Shader/Shader Graphs_SG_Army3DHologram_Lit.shader` |
| `Shader Graphs/SG_ArmyColor_Disintegrate` | 1 | 8224 o | `SG_ArmyColor_Disintegrate.shader` |
| `Shader Graphs/SG_ArmyColorEnv` | 1 | 8899 o | `SG_ArmyColorEnv.shader` |
| `Shader Graphs/SG_ArmyColorFatality_Dusted` | 1 | 8648 o | `Shader/Shader Graphs_SG_ArmyColorFatality_Dusted.shader` |
| `Shader Graphs/SG_ArmyColorGlass` | 1 | 8745 o | `SG_ArmyColorGlass.shader` |
| `Shader Graphs/SG_ArmyColorHQ` | 1 | 9091 o | `SG_ArmyColorHQ.shader` |
| `Shader Graphs/SG_ArmyColorIcon` | 1 | 7459 o | `Shader/Shader Graphs_SG_ArmyColorIcon.shader` |
| `Shader Graphs/SG_ArmyColorMaster` | 1 | 8795 o | `SG_ArmyColorMaster.shader` |
| `Shader Graphs/SG_ArmySprayCanvas` | 1 | 3444 o | `Shader/Shader Graphs_SG_ArmySprayCanvas.shader` |
| `Shader Graphs/SG_ArmySprayDecal` | 1 | 3906 o | `SG_ArmySprayDecal.shader` |
| `Shader Graphs/SG_EnvBGHologram` | 1 | 5912 o | `Shader/Shader Graphs_SG_EnvBGHologram.shader` |
| `Shader Graphs/SG_ExpansionGhost` | 1 | 5270 o | `SG_ExpansionGhost.shader` |
| `Shader Graphs/SG_MeshSelectionCircle` | 1 | 5412 o | `SG_MeshSelectionCircle.shader` |
| `Shader Graphs/SG_SelectionCircle` | 1 | 3188 o | `SG_SelectionCircle.shader` |
| `Shader Graphs/SG_Splatter` | 1 | 4528 o | `SG_Splatter.shader` |
| `Shader Graphs/SG_TerrainBlend` | 1 | 8139 o | `SG_TerrainBlend.shader` |
| `Shader Graphs/SimpleParticle` | 1 | 4489 o | `SimpleParticle.shader` |
| `Shader Graphs/SimpleSmoke` | 1 | 5371 o | `SimpleSmoke.shader` |
| `Shader Graphs/SolidColor` | 1 | 4125 o | `Shader/Shader Graphs_SolidColor.shader` |
| `Shader Graphs/Sphere Fresnel` | 1 | 4271 o | `Sphere Fresnel.shader` |
| `Shader Graphs/spray test` | 1 | 4232 o | `spray test.shader` |
| `Shader Graphs/StormPreview` | 1 | 4416 o | `StormPreview.shader` |
| `Shader Graphs/StylizedSmokeShader` | 1 | 4334 o | `StylizedSmokeShader.shader` |
| `Shader Graphs/Test` | 1 | 4599 o | `Test.shader` |
| `Shader Graphs/Uber Shader Alpha` | 1 | 6486 o | `Uber Shader Alpha.shader` |
| `Shader Graphs/VFG_PortalTwirl` | 1 | 4922 o | `VFG_PortalTwirl.shader` |
| `Shader Graphs/WaspBladeGlowShader` | 1 | 4266 o | `WaspBladeGlowShader.shader` |
| `Shader Graphs/Water` | 1 | 1192 o | `Shader/Shader Graphs_Water.shader` |

## HDRP (paquet) — 61 fichiers, 4 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `HDRP/Decal` | 1 | 3234 o | `Shader/HDRP_Decal.shader` |
| `HDRP/DefaultFogVolume` | 1 | 3610 o | `Shader/HDRP_DefaultFogVolume.shader` |
| `HDRP/Lit` | 53 | 11637 o | `Shader/HDRP_Lit_9.shader` |
| `HDRP/Unlit` | 6 | 5511 o | `Shader/HDRP_Unlit_4.shader` |

## Autodesk 3ds Max — 2 fichiers, 1 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `HDRP/3DSMaxPhysicalMaterial/PhysicalMaterial3DsMax` | 2 | 6077 o | `Shader/HDRP_3DSMaxPhysicalMaterial_PhysicalMaterial3DsMax_0.shader` |

## Shader projet (HLSL) — 59 fichiers, 59 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `HDRPSamples/Foggy Orb` | 1 | 3970 o | `Shader/HDRPSamples_Foggy Orb.shader` |
| `HDRPSamples/Fumes` | 1 | 3955 o | `Shader/HDRPSamples_Fumes.shader` |
| `HDRPSamples/Ground Smoke` | 1 | 4002 o | `Shader/HDRPSamples_Ground Smoke.shader` |
| `HDRPSamples/HighlightDrawToCustomColor` | 1 | 4146 o | `Shader/HDRPSamples_HighlightDrawToCustomColor.shader` |
| `HDRPSamples/HighlightFullscreen` | 1 | 2044 o | `Shader/HDRPSamples_HighlightFullscreen.shader` |
| `HDRPSamples/LocalClouds` | 1 | 4200 o | `Shader/HDRPSamples_LocalClouds.shader` |
| `HDRPSamples/ProceduralNoiseShowcase` | 1 | 3709 o | `Shader/HDRPSamples_ProceduralNoiseShowcase.shader` |
| `HDRPSamples/Volumetric Heart` | 1 | 3743 o | `Shader/HDRPSamples_Volumetric Heart.shader` |
| `Hidden/ALINE/Font` | 1 | 1233 o | `Resources/aline_text.shader` |
| `Hidden/ALINE/Outline` | 1 | 984 o | `Resources/aline_outline_mat.shader` |
| `Hidden/ALINE/Surface` | 1 | 1213 o | `Resources/aline_surface_mat.shader` |
| `Hidden/BlitCubemap` | 1 | 731 o | `Shader/Hidden_BlitCubemap.shader` |
| `Hidden/ColorPyramidPS` | 1 | 734 o | `Shader/Hidden_ColorPyramidPS.shader` |
| `Hidden/CoreResources/FilterAreaLightCookies` | 1 | 756 o | `Shader/Hidden_CoreResources_FilterAreaLightCookies.shader` |
| `Hidden/CubeToPano` | 1 | 786 o | `Shader/Hidden_CubeToPano.shader` |
| `Hidden/DebugVTBlit` | 1 | 731 o | `Shader/Hidden_DebugVTBlit.shader` |
| `Hidden/FogOfWarBlurShader` | 1 | 1108 o | `Shader/Hidden_FogOfWarBlurShader.shader` |
| `Hidden/FogOfWarHDRP` | 1 | 732 o | `Shader/Hidden_FogOfWarHDRP.shader` |
| `Hidden/HD PostProcessing/Editor/Shadows Midtones Highlights Curve` | 1 | 778 o | `Shader/Hidden_HD PostProcessing_Editor_Shadows Midtones Highlights Curve.shader` |
| `Hidden/HD PostProcessing/Editor/Trackball` | 1 | 754 o | `Shader/Hidden_HD PostProcessing_Editor_Trackball.shader` |
| `Hidden/MinimapFogOfWar` | 1 | 1121 o | `Shader/Hidden_MinimapFogOfWar.shader` |
| `Hidden/PostProcessing/Debug/Vectorscope` | 1 | 752 o | `Shader/Hidden_PostProcessing_Debug_Vectorscope.shader` |
| `Hidden/PostProcessing/Debug/Waveform` | 1 | 749 o | `Shader/Hidden_PostProcessing_Debug_Waveform.shader` |
| `Hidden/PostProcessing/SubpixelMorphologicalAntialiasing` | 1 | 888 o | `Shader/Hidden_PostProcessing_SubpixelMorphologicalAntialiasing.shader` |
| `Hidden/ScriptableRenderPipeline/DebugDisplayHDShadowMap` | 1 | 768 o | `Shader/Hidden_ScriptableRenderPipeline_DebugDisplayHDShadowMap.shader` |
| `Hidden/ScriptableRenderPipeline/ShadowBlit` | 1 | 755 o | `Shader/Hidden_ScriptableRenderPipeline_ShadowBlit.shader` |
| `Hidden/ScriptableRenderPipeline/ShadowClear` | 1 | 756 o | `Shader/Hidden_ScriptableRenderPipeline_ShadowClear.shader` |
| `Hidden/Shader/AlphaInjection` | 1 | 741 o | `Shader/Hidden_Shader_AlphaInjection.shader` |
| `Hidden/Shader/ChromaKeying` | 1 | 739 o | `Shader/Hidden_Shader_ChromaKeying.shader` |
| `Hidden/SRP/BlitCubeTextureFace` | 1 | 743 o | `Shader/Hidden_SRP_BlitCubeTextureFace.shader` |
| `hidden/SuperSystems/Wireframe-Global` | 1 | 749 o | `Resources/wireframe-global.shader` |
| `hidden/SuperSystems/Wireframe-Shaded-Unlit-Global` | 1 | 1160 o | `Resources/wireframeshaded-unlit-global.shader` |
| `hidden/SuperSystems/Wireframe-Transparent-Culled-Global` | 1 | 768 o | `Resources/wireframetransparentculled-global.shader` |
| `hidden/SuperSystems/Wireframe-Transparent-Global` | 1 | 761 o | `Resources/wireframetransparent-global.shader` |
| `Hidden/VoxelizeShader` | 1 | 734 o | `Shader/Hidden_VoxelizeShader.shader` |
| `MuzzleFlashShader` | 1 | 4317 o | `MuzzleFlashShader.shader` |
| `SimpleRenderer/HDRP/ProgressBar` | 1 | 1350 o | `Shader/SimpleRenderer_HDRP_ProgressBar.shader` |
| `Sprites/ProgressPie` | 1 | 1330 o | `Shader/Sprites_ProgressPie.shader` |
| `SuperSystems/Wireframe-Transparent-Culled` | 1 | 1014 o | `Shader/SuperSystems_Wireframe-Transparent-Culled.shader` |
| `UI Extensions/Particles/Additive` | 1 | 1553 o | `Resources/shaders/ui particle add.shader` |
| `UI Extensions/Particles/Additive (Soft)` | 1 | 1504 o | `Resources/shaders/ui particle addsmooth.shader` |
| `UI Extensions/Particles/Alpha Blended` | 1 | 1558 o | `Resources/shaders/ui particle alpha blend.shader` |
| `UI Extensions/Particles/Alpha Blended Premultiply` | 1 | 1514 o | `Resources/shaders/ui particle premultiply blend.shader` |
| `UI Extensions/Particles/Blend` | 1 | 1494 o | `Resources/shaders/ui particle blend.shader` |
| `UI Extensions/Particles/Multiply` | 1 | 1497 o | `Resources/shaders/ui particle multiply.shader` |
| `UI Extensions/Particles/Multiply (Double)` | 1 | 1506 o | `Resources/shaders/ui particle multiplydouble.shader` |
| `UI Extensions/Particles/VertexLit Blended` | 1 | 1507 o | `Resources/shaders/ui particle vertexlit blended.shader` |
| `UI Extensions/Particles/~Additive-Multiply` | 1 | 1563 o | `Resources/shaders/ui particle addmultiply.shader` |
| `UI Extensions/SoftMaskShader` | 1 | 1678 o | `Resources/shaders/softmaskshader.shader` |
| `UI Extensions/UI Image Crop` | 1 | 1144 o | `Resources/shaders/uiimagecrop.shader` |
| `UI Extensions/UIAdditive` | 1 | 1436 o | `Resources/shaders/uiadditive.shader` |
| `UI Extensions/UILinearDodge` | 1 | 1439 o | `Resources/shaders/uilineardodge.shader` |
| `UI Extensions/UIMultiply` | 1 | 1436 o | `Resources/shaders/uimultiply.shader` |
| `UI Extensions/UIScreen` | 1 | 1434 o | `Resources/shaders/uiscreen.shader` |
| `UI Extensions/UISoftAdditive` | 1 | 1440 o | `Resources/shaders/uisoftadditive.shader` |
| `UI/Particles/Hidden` | 1 | 732 o | `Resources/shaders/uiparticlehidden.shader` |
| `Unlit/SG_HealthBar` | 1 | 1058 o | `SG_StatusBar.shader` |
| `Vuplex/Android Web Shader` | 1 | 1621 o | `Shader/Vuplex_Android Web Shader.shader` |
| `Vuplex/Default Web Shader` | 1 | 1621 o | `Shader/Vuplex_Default Web Shader.shader` |

## RichFX (post-process) — 40 fichiers, 40 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `Hidden/InanEvin/RichFX/BloomStreak` | 1 | 747 o | `Resources/bloomstreak.shader` |
| `Hidden/InanEvin/RichFX/CGAFilter` | 1 | 745 o | `Resources/cgafilter.shader` |
| `Hidden/InanEvin/RichFX/ChromaLines` | 1 | 747 o | `Resources/chromalines.shader` |
| `Hidden/InanEvin/RichFX/ColorEdges` | 1 | 746 o | `Resources/coloredges.shader` |
| `Hidden/InanEvin/RichFX/DirectionalBlur` | 1 | 751 o | `Resources/directionalblur.shader` |
| `Hidden/InanEvin/RichFX/DisplaceView` | 1 | 748 o | `Resources/displaceview.shader` |
| `Hidden/InanEvin/RichFX/Distort` | 1 | 743 o | `Resources/distort.shader` |
| `Hidden/InanEvin/RichFX/EdgeDetection` | 1 | 749 o | `Resources/edgedetection.shader` |
| `Hidden/InanEvin/RichFX/EGAFilter` | 1 | 745 o | `Resources/egafilter.shader` |
| `Hidden/InanEvin/RichFX/EightColor` | 1 | 746 o | `Resources/eightcolor.shader` |
| `Hidden/InanEvin/RichFX/GaussianBlur` | 1 | 748 o | `Resources/gaussianblur.shader` |
| `Hidden/InanEvin/RichFX/Glitch` | 1 | 742 o | `Resources/glitch.shader` |
| `Hidden/InanEvin/RichFX/GrayScale` | 1 | 745 o | `Resources/grayscale.shader` |
| `Hidden/InanEvin/RichFX/HueSaturationInvert` | 1 | 755 o | `Resources/huesaturationinvert.shader` |
| `Hidden/InanEvin/RichFX/LetterBox` | 1 | 745 o | `Resources/letterbox.shader` |
| `Hidden/InanEvin/RichFX/LowLightCam` | 1 | 747 o | `Resources/lowlightcam.shader` |
| `Hidden/InanEvin/RichFX/Nightvision` | 1 | 747 o | `Resources/nightvision.shader` |
| `Hidden/InanEvin/RichFx/Oil` | 1 | 739 o | `Resources/oil.shader` |
| `Hidden/InanEvin/RichFX/Overlay` | 1 | 743 o | `Resources/overlay.shader` |
| `Hidden/InanEvin/RichFX/PencilSketch` | 1 | 748 o | `Resources/pencilsketch.shader` |
| `Hidden/InanEvin/RichFX/Pixelate` | 1 | 744 o | `Resources/pixelate.shader` |
| `Hidden/InanEvin/RichFX/Posterize` | 1 | 745 o | `Resources/posterize.shader` |
| `Hidden/InanEvin/RichFX/RadialBlur` | 1 | 746 o | `Resources/radialblur.shader` |
| `Hidden/InanEvin/RichFX/RainbowFlow` | 1 | 747 o | `Resources/rainbowflow.shader` |
| `Hidden/InanEvin/RichFX/Recolor` | 1 | 743 o | `Resources/recolor.shader` |
| `Hidden/InanEvin/RichFX/RGBDistortion` | 1 | 749 o | `Resources/rgbdistortion.shader` |
| `Hidden/InanEvin/RichFX/RGBSplit` | 1 | 744 o | `Resources/rgbsplit.shader` |
| `Hidden/InanEvin/RichFX/Scanlines` | 1 | 745 o | `Resources/scanlines.shader` |
| `Hidden/InanEvin/RichFX/ScreenFuzz` | 1 | 746 o | `Resources/screenfuzz.shader` |
| `Hidden/InanEvin/RichFX/ScreenGlitch` | 1 | 748 o | `Resources/screenglitch.shader` |
| `Hidden/InanEvin/RichFX/Sharpen` | 1 | 743 o | `Resources/sharpen.shader` |
| `Hidden/InanEvin/RichFX/SimpleFrostedGlass` | 1 | 754 o | `Resources/simplefrostedglass.shader` |
| `Hidden/InanEvin/RichFX/SimpleGaussianBlur` | 1 | 754 o | `Resources/simplegaussianblur.shader` |
| `Hidden/InanEvin/RichFX/SimpleOutline` | 1 | 749 o | `Resources/simpleoutline.shader` |
| `Hidden/InanEvin/RichFX/SketchMotion` | 1 | 748 o | `Resources/sketchmotion.shader` |
| `Hidden/InanEvin/RichFX/Slice` | 1 | 741 o | `Resources/slice.shader` |
| `Hidden/InanEvin/RichFX/TextureDistortion` | 1 | 753 o | `Resources/texturedistortion.shader` |
| `Hidden/InanEvin/RichFX/Underwater` | 1 | 746 o | `Resources/underwater.shader` |
| `Hidden/InanEvin/RichFX/Wobble` | 1 | 742 o | `Resources/wobble.shader` |
| `Hidden/InanEvin/RichFX/Zoom` | 1 | 740 o | `Resources/zoom.shader` |

## UI / texte — 29 fichiers, 21 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `Shader Graphs/SG_UI_Portrait` | 1 | 3927 o | `SG_UI_Portrait.shader` |
| `Shader Graphs/SG_UiBlur` | 2 | 4535 o | `Shader/Shader Graphs_SG_UiBlur.shader` |
| `Shader Graphs/SG_UIHologram` | 1 | 2424 o | `SG_UIHologram.shader` |
| `Shader Graphs/SG_UiMinimap` | 1 | 4646 o | `SG_UiMinimap.shader` |
| `Sprite Shaders Ultimate/Additive GUI SSU` | 1 | 35272 o | `Shader/Sprite Shaders Ultimate_Additive GUI SSU.shader` |
| `Sprite Shaders Ultimate/Additive SSU` | 1 | 34791 o | `Shader/Sprite Shaders Ultimate_Additive SSU.shader` |
| `Sprite Shaders Ultimate/GUI SSU` | 1 | 35263 o | `Shader/Sprite Shaders Ultimate_GUI SSU.shader` |
| `TextMeshPro/Bitmap` | 1 | 1791 o | `TMP_Bitmap.shader` |
| `TextMeshPro/Bitmap Custom Atlas` | 1 | 1838 o | `TMP_Bitmap-Custom-Atlas.shader` |
| `TextMeshPro/Distance Field` | 2 | 4405 o | `Shader/TextMeshPro_Distance Field.shader` |
| `TextMeshPro/Distance Field (Surface)` | 2 | 3447 o | `Shader/TextMeshPro_Distance Field (Surface).shader` |
| `TextMeshPro/Distance Field Overlay` | 1 | 4413 o | `TMP_SDF Overlay.shader` |
| `TextMeshPro/Distance Field SSD` | 1 | 4409 o | `TMP_SDF SSD.shader` |
| `TextMeshPro/Mobile/Bitmap` | 1 | 1827 o | `TMP_Bitmap-Mobile.shader` |
| `TextMeshPro/Mobile/Distance Field` | 2 | 2839 o | `Shader/TextMeshPro_Mobile_Distance Field.shader` |
| `TextMeshPro/Mobile/Distance Field (Surface)` | 2 | 2445 o | `Shader/TextMeshPro_Mobile_Distance Field (Surface).shader` |
| `TextMeshPro/Mobile/Distance Field - Masking` | 2 | 3098 o | `Shader/TextMeshPro_Mobile_Distance Field - Masking.shader` |
| `TextMeshPro/Mobile/Distance Field Overlay` | 1 | 2847 o | `TMP_SDF-Mobile Overlay.shader` |
| `TextMeshPro/Mobile/Distance Field SSD` | 1 | 3092 o | `TMP_SDF-Mobile SSD.shader` |
| `TextMeshPro/Sprite` | 2 | 1608 o | `Shader/TextMeshPro_Sprite.shader` |
| `UI/Glow` | 2 | 1602 o | `Shader/UI_Glow_0.shader` |

## Fog of War — 10 fichiers, 3 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `FogOfWar/FogOfWarFullScreenPass` | 4 | 744 o | `Shader/FogOfWar_FogOfWarFullScreenPass_1.shader` |
| `Shader Graphs/VolumetricWarFog_DEBUG` | 3 | 2550 o | `Shader/Shader Graphs_VolumetricWarFog_DEBUG_1.shader` |
| `Shader Graphs/VolumetricWarFog_TA` | 3 | 2746 o | `Shader/Shader Graphs_VolumetricWarFog_TA_1.shader` |

## Graphy (debug UI) — 2 fichiers, 2 noms

| Shader | Fichiers | Taille max | Fichier représentatif |
|---|---:|---:|---|
| `Graphy/Graph Mobile` | 1 | 1467 o | `Shader/Graphy_Graph Mobile.shader` |
| `Graphy/Graph Standard` | 1 | 1469 o | `Shader/Graphy_Graph Standard.shader` |

## Comment régénérer

```python
import os, re
from collections import defaultdict

assets = r"E:\Battle Aces (Beta)\unity\ripped_2026_2_0_0\ExportedProject\Assets"
name_re = re.compile(r'^Shader\s+"([^"]+)"', re.M)

recs = []
for dp, _, fs in os.walk(assets):
    for f in fs:
        if not f.endswith(".shader"):
            continue
        p = os.path.join(dp, f)
        size = os.path.getsize(p)
        text = open(p, encoding="utf-8", errors="replace").read()
        m = name_re.search(text)
        recs.append((m.group(1).strip() if m else "?", size,
                     "DummyShaderTextExporter" in text))
print(len(recs), sum(1 for _, _, d in recs if d))
```

Attendu : `729 729`.

## Voir aussi

- [06_recettes.md](06_recettes.md) — la procédure par famille
- [09_verifications.md](09_verifications.md) — les contrôles
