# LanTestMessages - messages protobuf du client LAN

Ce dossier contient les sources C# generees depuis les copies de schemas de
`serveur/lantest_proto`. Elles servent a construire `LanTestMessages.dll`,
l'assembly utilise par `LanTestClient`.

## Pourquoi ne pas utiliser RGame.Generated

Les accesseurs des messages recuperes dans `RGame.Generated.dll` levent
`InvalidProgramException` (verifie notamment sur
`CommonPb.SteamLoginRequestData:set_PlayerName`). Les classes generees ici
sont independantes et portent le prefixe `LanTest.*` :

- `front_pb.proto` -> namespace `LanTest.FrontPb` ;
- `front_party_pb.proto` -> namespace `LanTest.FrontPb` ;
- `common_pb.proto` -> namespace `LanTest.CommonPb` ;
- `game_pb.proto` -> namespace `LanTest.GamePb` ;
- etc.

Les fichiers de `serveur/lantest_proto` sont des copies des schemas
canoniques de `serveur/frontemu/proto`, avec une ligne
`option csharp_namespace = "LanTest.<...>";` ajoutee. **Si un schema change,
mettre a jour les deux copies puis regenerer.**

## Generation des messages

Avec `protoc` (C# generee sans service) :

```powershell
protoc --proto_path=serveur/lantest_proto `
  --csharp_out=serveur/lantest_cs `
  serveur/lantest_proto/*.proto
```

Sous PowerShell, passer chaque fichier explicitement si le glob n'est pas
developpe par `protoc`.

Les sources doivent ensuite etre compilees en **netstandard2.0** avec
`Google.Protobuf` **3.15.8** (la version officielle utilisee par Unity) :

```powershell
dotnet new classlib -n LanTestMessages -f netstandard2.0
dotnet add LanTestMessages.csproj package Google.Protobuf --version 3.15.8
# copier les fichiers .cs generes dans le projet, puis :
dotnet build LanTestMessages.csproj -c Release
```

Copier le `LanTestMessages.dll` produit (environ **2 302 464 octets**) dans :

- `unity\ripped_2026_2_0_0\ExportedProject\Assets\Plugins\LanTestMessages.dll`
  (tests editeur) ;
- `unity\LanTestClient_2022\Assets\Plugins\LanTestMessages.dll` (build
  autonome).

Ne pas versionner la DLL : `.gitignore` exclut les `*.dll`. Le present dossier
ne contient que les sources, ce qui suffit pour reconstruire l'assembly.

## Dependances

- `Google.Protobuf` 3.15.8 : `Google.Protobuf.dll` (390 248 octets) ;
- `Grpc.Core` 2.46.6 et `Grpc.Core.Api` 2.46.6 pour le transport duplex ;
- plugins natifs officiels `grpc_csharp_ext.dll` / `grpc_csharp_ext.x64.dll`
  (12 684 056 octets chacun).

Les sources generees ne dependent pas de `RGame` et ne doivent pas etre
compilees dans le projet Level3 a la place de `RGame.Generated` : les deux
assemblies peuvent coexister, mais le client LAN utilise uniquement
`LanTestMessages`.
