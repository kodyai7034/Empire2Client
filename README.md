# Empire2 — Fantasy MMORPG Client

A classic EverQuest-inspired MMORPG built with **Unity 6** and **Mirror Networking**.

## Requirements

- **Unity 6** (6000.3.11f1) — exact version required
- **Windows** (client build target)

## Getting Started

1. Clone this repository
2. Open in Unity Hub → Add project from disk
3. Select Unity version **6000.3.11f1**
4. Wait for import to complete (first time takes several minutes)
5. Open `Assets/_Project/Scenes/Boot.unity`
6. Press Play or build via File → Build Settings → Windows → Build

## Connecting to the Game Server

The client connects to the Empire2 game server automatically during login. You need a valid account — register in-game on the login screen.

## Features

- 15 playable races, 16 classes
- 88 abilities across all classes
- Full combat system with melee + spells
- Inventory, equipment, and loot
- Quest system
- Group/party system with XP sharing
- Guild system
- Chat (16 channels)
- Swimming, weather, zone maps
- Camera collision

## Project Structure

```
Assets/_Project/
├── Art/              Models, textures, materials
├── Prefabs/          Player, mob, UI prefabs
├── Scenes/           Boot → Login → ServerSelect → CharacterSelect → World
├── ScriptableObjects/ Race, class, ability, mob definitions
└── Scripts/
    ├── Client/           UI, camera, input, services
    ├── Shared/           Enums, structs, messages, utilities
    ├── NetworkBehaviours/ Synced player/mob components
    ├── ScriptableObjects/ Data definition classes
    ├── Editor/           Unity editor utilities
    └── Tests/            NUnit test suite
```

## License

All rights reserved.
