# Vehicle Explorer

Pick a car make and a model year, then see the vehicle types the make produces and the matching models.
Data comes from the [NHTSA vPIC API](https://vpic.nhtsa.dot.gov/api/).

**Live demo:** http://13.48.249.72 (AWS EC2, eu-north-1)

- **Backend:** .NET 8 Web API, layered DDD style (`aspnet-core/`)
- **Frontend:** Angular 19, standalone components and signals (`angular/`)
- **Hosting:** Docker Compose (nginx + API) on an AWS EC2 Free Tier instance

Design decisions, trade-offs and AI usage are in [DECISIONS.md](DECISIONS.md).

---

## Run it with Docker (recommended)

Prerequisites: [Docker Desktop](https://www.docker.com/products/docker-desktop/) (or Docker Engine + Compose plugin).

```bash
git clone https://github.com/monesq22/vehicle-explorer.git vehicle-explorer
cd vehicle-explorer
docker compose up --build
```

Open <http://localhost:8080>.

Use another port if 8080 is taken:

```bash
WEB_PORT=9090 docker compose up --build        # bash
$env:WEB_PORT=9090; docker compose up --build  # PowerShell
```

Stop with `Ctrl+C`, then `docker compose down`.

## Run it without Docker (for development)

Prerequisites: [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0) and [Node.js 20](https://nodejs.org/) (20.11 or newer).

**1. Start the API** (terminal 1)

```bash
cd aspnet-core
dotnet run --project src/VehicleExplorer.Web.Host
```

The API listens on <http://localhost:5080>. Swagger UI: <http://localhost:5080/swagger>.

**2. Start the Angular app** (terminal 2)

```bash
cd angular
npm install
npm start
```

Open <http://localhost:4200>. The dev server proxies `/api` to `localhost:5080` (see `angular/proxy.conf.json`).

## Run the tests

```bash
# Backend: domain, application and HTTP pipeline tests (vPIC is faked, no network needed)
cd aspnet-core
dotnet test

# Frontend: needs Chrome installed
cd angular
npx ng test --watch=false --browsers=ChromeHeadless
```

## API

| Method | Route | Description |
| ------ | ----- | ----------- |
| GET | `/api/makes?search=hon&maxResultCount=20` | Search makes by name (min 2 chars). Prefix matches first. |
| GET | `/api/makes/{makeId}/vehicle-types` | Vehicle types a make produces. |
| GET | `/api/makes/{makeId}/models?year=2015&vehicleType=Passenger%20Car` | Models for a make + year, `vehicleType` optional. |
| GET | `/health` | Health check. |

Errors use [ProblemDetails](https://www.rfc-editor.org/rfc/rfc9457): `400` for invalid input (with a `code` for broken business rules), `502` when vPIC is unavailable.

## Project structure

```
vehicle-explorer/
├── aspnet-core/
│   ├── VehicleExplorer.sln
│   ├── Dockerfile
│   ├── src/
│   │   ├── VehicleExplorer.Domain                 # Entities, value objects, business rules (no dependencies)
│   │   ├── VehicleExplorer.Application.Contracts  # DTOs + app service interfaces (what the API exposes)
│   │   ├── VehicleExplorer.Application            # App services + query interfaces (use cases)
│   │   ├── VehicleExplorer.Infrastructure         # vPIC client, queries, caching decorators
│   │   └── VehicleExplorer.Web.Host               # Controllers, Startup, exception handling
│   └── test/
│       └── VehicleExplorer.Tests                  # Domain / Application / Web tests
├── angular/
│   ├── Dockerfile, nginx.conf
│   └── src/
│       ├── app/vehicle-explorer/                  # Page, make picker, model list
│       └── shared/                                # AppConsts, service proxies, helpers
├── docker-compose.yml
├── README.md
└── DECISIONS.md
```

## Deploy to AWS (Free Tier, EC2)

No credentials are stored in this repository. Everything below is done in the AWS console or over SSH.

1. **Launch an instance:** EC2 → Launch instance → *Amazon Linux 2023*, type **t2.micro** or **t3.micro** (Free Tier eligible), create or choose a key pair.
2. **Security group:** allow inbound **SSH (22)** from *your IP only* and **HTTP (80)** from anywhere.
3. **Install Docker** (after `ssh -i key.pem ec2-user@<public-ip>`):

   ```bash
   sudo dnf install -y docker git
   sudo systemctl enable --now docker
   sudo usermod -aG docker ec2-user && newgrp docker
   sudo mkdir -p /usr/local/lib/docker/cli-plugins
   sudo curl -SL https://github.com/docker/compose/releases/latest/download/docker-compose-linux-x86_64 \
     -o /usr/local/lib/docker/cli-plugins/docker-compose
   sudo chmod +x /usr/local/lib/docker/cli-plugins/docker-compose
   ```

4. **Add swap** (1 GB of RAM is tight for the Angular build):

   ```bash
   sudo dd if=/dev/zero of=/swapfile bs=128M count=16 && sudo chmod 600 /swapfile
   sudo mkswap /swapfile && sudo swapon /swapfile
   ```

5. **Run the app:**

   ```bash
   git clone https://github.com/monesq22/vehicle-explorer.git vehicle-explorer && cd vehicle-explorer
   WEB_PORT=80 docker compose up -d --build
   ```

6. Open `http://<public-ip>/`. Containers restart on their own (`restart: unless-stopped`).

To update: `git pull && WEB_PORT=80 docker compose up -d --build`.
