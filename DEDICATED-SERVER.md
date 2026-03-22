# Empire2 — Dedicated Server Guide

## Infrastructure

| Resource | Value |
|----------|-------|
| **Cloud** | AWS Lightsail (us-west-2) |
| **Instance** | `empire2-linux` — Ubuntu 22.04, medium_3_0 (4GB RAM, 80GB SSD) |
| **IP** | 34.211.188.145 |
| **Game Port** | 7777 (TCP + UDP) |
| **SSH User** | ubuntu |
| **SSH Key** | `~/.ssh/empire2-deploy.pem` |
| **Container** | Docker + docker-compose |
| **Build** | Unity 6 (6000.3.11f1) → Linux Dedicated Server (IL2CPP or Mono) |

## Building the Server

### From Unity Editor (recommended)
1. Open project in Unity Editor
2. **Empire2 > Build Linux Server** (menu item)
3. Output: `Deploy/ServerBuild/Empire2Server`

### From CLI (requires Unity Editor closed)
```bash
"/mnt/c/Program Files/Unity/Hub/Editor/6000.3.11f1/Editor/Unity.exe" \
  -quit -batchmode -nographics \
  -projectPath "C:/Users/kskif/empire2" \
  -executeMethod BuildServer.BuildLinuxServer \
  -logFile "C:/Users/kskif/empire2/Deploy/build.log"
```

**Important**: Unity CLI build cannot run while the Editor is open on the same project.

### Build Target Details
- Target: `BuildTarget.StandaloneLinux64`
- Subtarget: `StandaloneBuildSubtarget.Server` (headless, no graphics)
- Scenes: Offline, Boot, World (defined in `BuildServer.cs`)
- Output: `Deploy/ServerBuild/Empire2Server` (ELF binary)
- Compression: LZ4HC

### Deploy Script Known Issue
`deploy.sh` fails at step 5 (`docker-compose up -d`) due to a flag parsing issue with Docker Compose v5. Workaround: after deploy.sh uploads files, manually restart:
```bash
ssh -i ~/.ssh/empire2-deploy.pem ubuntu@34.211.188.145 \
  "cd ~/empire2 && docker-compose down && docker-compose up -d --build"
```

### Common Build Issues
- `LinuxHeadless` is NOT a valid `-buildTarget`. Use `-executeMethod BuildServer.BuildLinuxServer` instead.
- Path format: CLI requires Windows-style paths (`C:/Users/...`), not WSL paths (`/mnt/c/...`).
- Unity Editor must be closed for CLI builds (only one Unity instance per project).

## Deploying

### Quick Deploy
```bash
cd Deploy
./deploy.sh
```

This:
1. Checks Docker on remote (installs if missing)
2. Uploads `ServerBuild/` via rsync
3. Uploads `Dockerfile` + `docker-compose.yml`
4. Creates `.env` if missing
5. Builds Docker image and starts container

### Manual Deploy
```bash
# Upload build
rsync -avz -e "ssh -i ~/.ssh/empire2-deploy.pem" \
  Deploy/ServerBuild/ ubuntu@34.211.188.145:~/empire2/ServerBuild/

# Upload Docker files
scp -i ~/.ssh/empire2-deploy.pem Deploy/Dockerfile Deploy/docker-compose.yml \
  ubuntu@34.211.188.145:~/empire2/

# SSH in and start
ssh -i ~/.ssh/empire2-deploy.pem ubuntu@34.211.188.145
cd ~/empire2
docker-compose up -d --build
```

## Server Management

### View Logs
```bash
ssh -i ~/.ssh/empire2-deploy.pem ubuntu@34.211.188.145 \
  "docker logs -f empire2-server"
```

### Restart Server
```bash
ssh -i ~/.ssh/empire2-deploy.pem ubuntu@34.211.188.145 \
  "cd ~/empire2 && docker-compose restart"
```

### Stop Server
```bash
ssh -i ~/.ssh/empire2-deploy.pem ubuntu@34.211.188.145 \
  "cd ~/empire2 && docker-compose down"
```

### Check Status
```bash
ssh -i ~/.ssh/empire2-deploy.pem ubuntu@34.211.188.145 \
  "docker ps && docker stats --no-stream"
```

## Environment Variables

Set in `~/empire2/.env` on the server:

| Variable | Purpose | Required |
|----------|---------|----------|
| `SUPABASE_PROJECT_REF` | Supabase project ID | Yes |
| `SUPABASE_SERVICE_KEY` | Supabase service role key | Yes |
| `SUPABASE_JWT_SECRET` | JWT secret (or EC key coords for ES256) | Yes |
| `EMPIRE2_SERVER_NAME` | Display name in server list | No (default: Valhalla) |

**ES256 JWT** (current Supabase default): Set `SUPABASE_JWT_EC_X` and `SUPABASE_JWT_EC_Y` with base64url-encoded EC public key coordinates. Or leave blank — the server auto-fetches from JWKS endpoint.

## Docker Architecture

```
Deploy/
├── Dockerfile           # Ubuntu 22.04 base, copies ServerBuild/
├── docker-compose.yml   # Port mapping, env vars, log rotation
├── ServerBuild/         # Unity Linux build output
├── build-server.sh      # CLI build script
├── deploy.sh            # One-click deploy to Lightsail
└── deploy-server.ps1    # PowerShell variant
```

The container:
- Runs as non-root user `empire2`
- Exposes port 7777 TCP+UDP
- Auto-restarts on crash (`unless-stopped`)
- Logs rotated at 10MB × 3 files
- Env vars injected from `.env`

## Lightsail Management (AWS CLI)

### List Instances
```bash
aws lightsail get-instances --region us-west-2 --output table
```

### Create New Instance
```bash
aws lightsail create-instances \
  --instance-names "empire2-linux" \
  --availability-zone us-west-2a \
  --blueprint-id ubuntu_22_04 \
  --bundle-id medium_3_0 \
  --key-pair-name empire2-deploy \
  --region us-west-2
```

### Open Game Port
```bash
aws lightsail open-instance-public-ports \
  --instance-name "empire2-linux" \
  --port-info fromPort=7777,toPort=7777,protocol=tcp \
  --region us-west-2
aws lightsail open-instance-public-ports \
  --instance-name "empire2-linux" \
  --port-info fromPort=7777,toPort=7777,protocol=udp \
  --region us-west-2
```

### Delete Instance
```bash
aws lightsail delete-instance --instance-name "empire2-game" --region us-west-2
```

## Troubleshooting

### Server won't start
- Check Docker logs: `docker logs empire2-server`
- Verify `.env` has real Supabase credentials (not CHANGEME)
- Check port 7777 is open in Lightsail firewall

### Clients can't connect
- Verify server IP in client's server list or connection settings
- Check `game_servers` table in Supabase for heartbeat entries
- Firewall: both TCP and UDP 7777 must be open

### JWT validation failures
- Server auto-fetches JWKS from Supabase on startup
- If JWKS fetch fails (network issue), set `SUPABASE_JWT_EC_X` and `SUPABASE_JWT_EC_Y` manually
- Check server logs for `[Auth]` messages

### Server crashes on startup
- Check Unity build was Linux (not Windows): `file ServerBuild/Empire2Server` should show ELF
- Ensure all dependencies installed (Dockerfile handles this)
- Check available memory: `free -h` (needs ~500MB minimum)
