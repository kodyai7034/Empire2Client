# Empire2 — Scene Architecture

## Overview

Empire2 uses a **single persistent scene** (Offline) with **additive gameplay scenes** (World, future zones). The Offline scene is never unloaded — it holds all DontDestroyOnLoad singletons, the NetworkManager, and the pre-game UI. The World scene loads additively when the player enters the game.

**SceneInterestManagement** is enabled: entities are only visible to clients in the **same scene**. This means mobs, players, and NPCs must all be in the World scene to see each other.

## Scenes

| Scene | Purpose | Loaded When | Contains |
|-------|---------|-------------|----------|
| **Offline.unity** | Entry point + pre-game hub | Always (start scene) | NetworkManager, all services, login/select/create UI, campfire visuals, OfflineCamera |
| **World.unity** | Main gameplay world | Additively on character select | Terrain, lighting, environment, NavMesh |
| **Boot.unity** | Server-only entry | Headless server start | Just NetworkManager (fallback) |
| **Test.unity** | Dev testing | Manual | Isolated test harness, own NetworkManager |

**Build includes**: Offline, Boot, World (defined in `BuildServer.cs`)

## Scene Flow

```
STARTUP
  Offline scene loads → NetworkManager starts → Login UI shown

PRE-GAME (all in Offline scene, toggling UI panels)
  Login → ServerSelect → CharacterSelect ↔ CharacterCreate → Loading

ENTER WORLD
  1. Server sends EnterWorldMessage
  2. Client: LoadSceneAsync("World", Additive)
  3. Client: Disable Offline visuals (camera, canvas)
  4. Client: GameplayUIManager.CreateGameplayUI() — creates HUD canvas (DontDestroyOnLoad)
  5. Client: NetworkClient.Ready() + SceneReadyMessage
  6. Server: SpawnPlayerForConnection() — spawns player in World scene
  7. Mirror sends spawn messages for all World scene entities (mobs, other players)

DISCONNECT
  1. Client: DestroyGameplayUI()
  2. Client: Unload World scene
  3. Client: Re-enable Offline visuals
  4. Client: Return to Login panel
```

## Server-Side Scene Management

On the dedicated server:
1. **Offline scene** loads at startup (contains NetworkManager)
2. **`OnStartServer()`** creates all server managers (ServerTickManager, CorpseManager, etc.)
3. **World scene** loads additively via `SceneManager.LoadScene("World", Additive)`
4. **MobSpawner.SpawnAll()** creates mobs and **moves them to the World scene**
5. **Players** are spawned into the World scene via `SceneManager.MoveGameObjectToScene`

### Critical Rule: All Gameplay Entities Must Be in the World Scene

`SceneInterestManagement` means entities in different scenes are invisible to each other.

- **Mobs**: MobSpawner must move them to World scene after instantiation
- **Players**: GameNetworkManager moves them to World scene after spawn
- **NPCs** (Soulbinders, vendors): Must be placed in or moved to World scene
- **Corpses**: Must be spawned in World scene

If an entity is in the Offline scene and a player is in the World scene, they cannot see each other.

## DontDestroyOnLoad Objects

These persist across scene loads (created in Offline scene or at runtime):

| Object | Created By | Purpose |
|--------|-----------|---------|
| NetworkManager | Offline scene | Mirror networking |
| ClientStateManager | Offline scene | UI state machine, EventSystem |
| GameplayUIManager | Offline scene | Creates/destroys gameplay HUD |
| ClientServices (13) | EnsureServices() | Network message handlers |
| GameplayUI Canvas | GameplayUIManager | HUD, chat, target panel (runtime) |
| GuildManager | OnStartServer() | Guild lifecycle (runtime) |
| TradeManager | OnStartServer() | Trade sessions (runtime) |
| GroupManager | OnStartServer() | Party system (runtime) |
| CorpseManager | OnStartServer() | Corpse lifecycle (runtime) |

## Editor Scripts

### Scene Creation
| Script | Menu | What It Creates |
|--------|------|-----------------|
| `CreateOfflineScene.cs` | Empire2 > Create Offline Scene | Full Offline scene from scratch |
| `SetupCampfireScene.cs` | Empire2 > Setup Campfire Scene | Campfire visuals in Offline scene |
| `MasterSetup.cs` | Empire2 > MASTER SETUP | Runs everything in dependency order |

### Wiring (modify existing scenes)
| Script | Menu | What It Modifies |
|--------|------|------------------|
| `WireMobSpawner.cs` | Empire2 > Wire Mob Spawner | Adds spawn entries to World scene |
| `SetupWeatherRenderer.cs` | Empire2 > Setup Weather Renderer | Adds weather to World scene camera |
| `SetupTerrainSculpt.cs` | Empire2 > Setup Terrain | Sculpts World scene terrain |

### After Recreating Offline Scene
Run `Empire2 > MASTER SETUP (Run Everything)` — this handles databases, prefabs, animations, the scene itself, campfire, and interest management in one click.

### After Recreating World Scene
Run these manually:
1. `Empire2 > Wire Mob Spawner to World Scene`
2. `Empire2 > Setup Weather Renderer`
3. `Empire2 > Setup Terrain` (if terrain needs resculpting)

## Troubleshooting

### Mobs invisible to players
Mobs are in a different scene than the player. Check:
1. MobSpawner moves mobs to World scene after instantiation
2. Player is spawned into World scene via MoveGameObjectToScene
3. SceneInterestManagement is on the NetworkManager

### Stale UI panels from previous Play session
DontDestroyOnLoad objects persist between Play sessions in the Editor.
`GameplayUIManager.CreateGameplayUI()` cleans up stale canvases automatically.
If duplicate panels appear, stop Play fully and restart.

### Missing campfire/visuals after scene recreation
Run `Empire2 > MASTER SETUP (Run Everything)` to rebuild everything.

### World scene has no terrain/mobs
The World scene is separate from Offline. Recreating Offline doesn't affect World.
Run `Empire2 > Wire Mob Spawner to World Scene` to add mobs.
