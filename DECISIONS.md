# Decisions

## Architecture

### Backend: layered, DDD style

The solution is split into layers. Each one only depends on the layers below it:

```
Web.Host  ─►  Application  ─►  Application.Contracts  ─►  Domain
   │              ▲
   └──►  Infrastructure
```

| Layer | Holds | Why |
| ----- | ----- | --- |
| **Domain** | `Make`, `VehicleType`, `VehicleModel` entities; `ModelYear`, `MakeSearchTerm` value objects; `VehicleModelSearchCriteria` parameter object; `BusinessException` + error codes | Business rules live in one place and have no framework dependencies. For example, "a model year is between 1981 and next year" is enforced by `ModelYear.Create`, so an invalid year cannot reach vPIC. |
| **Application.Contracts** | DTOs and `I*AppService` interfaces | What the outside world sees. It could be shared with another client without pulling in the implementation. |
| **Application** | `*AppService` use cases and `I*Queries` interfaces | Orchestrates: validate input through the domain, ask the queries for data, map to DTOs. It does not know vPIC exists. |
| **Infrastructure** | `VpicApiClient`, `*Queries`, `Cached*Queries`, `SystemAppClock` | Everything that talks to the outside world. `VpicMapper` is the anti-corruption layer: vPIC field names (`Make_ID`, `Model_Name`) never leave this project. |
| **Web.Host** | Thin controllers, `Startup`, `GlobalExceptionHandler` | HTTP concerns only. Each layer registers itself (`AddVehicleExplorerApplication`, `AddVehicleExplorerInfrastructure`), and the host wires them together. |

For a 4-6 hour task this is more structure than strictly needed. I chose it because it is how I would build a real service that will grow (more data sources, persistence, more features), and it keeps each piece small and testable.

### Read side as "Queries" with caching decorators

The app only reads data, so there are no repositories. Data comes through `IMakeQueries`, `IVehicleTypeQueries` and `IVehicleModelQueries`.
Each has a plain implementation (calls vPIC) and a `Cached*Queries` decorator. The application layer only ever receives the cached one.

- **Makes** (~12k rows, rarely change): cached for 12 hours, searched in memory. vPIC has no search endpoint, and sending 12k rows to the browser for a dropdown would be wasteful.
- **Vehicle types / models**: cached for 1 hour per make/year/type.
- The cache stores the running `Task` (`Lazy<Task<T>>`), so 10 users hitting a cold cache at the same moment trigger **one** vPIC call, not 10.
- Failed calls are removed from the cache, so an outage is not "remembered".

### Resilience

`Microsoft.Extensions.Http.Resilience` standard handler: retries with backoff, circuit breaker, per-attempt timeout (20s, because `getallmakes` is slow). If vPIC is still unavailable, the client gets a `502` ProblemDetails with a clear message, and the UI shows it with a **Try again** button.

### Validation and errors

- **Shape** of the input (required, length, range): DataAnnotations on the input DTOs. `[ApiController]` returns `400` automatically.
- **Business rules** (year range, search term, make id): domain value objects throw `BusinessException` with a code, which becomes a `400` with `code` in the ProblemDetails.
- **Upstream failure:** `ExternalServiceUnavailableException` becomes a `502`.

### Frontend

- Angular 19 **standalone components + signals**, `OnPush` everywhere.
- Organized like a larger Angular app: `shared/service-proxies` (DTOs + HTTP client), `shared/AppConsts`, `shared/helpers`, and a feature folder `app/vehicle-explorer`.
- Each async call is exposed as one `AsyncState` (`idle | loading | success | error`). The template uses a single `@switch`, so there are no loose `isLoading` / `error` flags to get out of sync.
- `switchMap` cancels stale requests: if the user changes the year quickly, only the last response is shown.
- **Make picker** is a server-side type-ahead (debounced 250 ms, min 2 chars) with keyboard support (↑ ↓ Enter Esc) and ARIA combobox roles.
- **Vehicle types** are shown as chips. Choosing one re-queries models with that type ("All types" is the default).
- A client-side text filter narrows down long model lists.

### Docker and hosting

- Two images: the .NET API (runs as the non-root `app` user) and nginx serving the Angular build.
- nginx also proxies `/api` to the API container, so the browser sees **one origin**: no CORS in production, and the API port is not published.
- AWS: a single **EC2 t2/t3.micro** running `docker compose` (see README). It fits the Free Tier and runs exactly the same setup as local.

## Assumptions

- "Pick a make and model year" means the user searches makes by name (12k makes is too many for a plain dropdown).
- Valid model years are 1981 (start of the 17-character VIN) to next year (manufacturers release next year's models early).
- Vehicle types belong to the **make** (that is what vPIC returns). They are shown as soon as a make is chosen and are used to filter models.
- vPIC rows with missing ids or blank names are skipped instead of failing the whole response.
- No authentication: the data is public and read-only.

## Trade-offs

| Choice | Benefit | Cost |
| ------ | ------- | ---- |
| In-memory cache | Simple, no extra infrastructure | Lost on restart, not shared between instances. Fine for one instance; use Redis if scaled out. |
| Search makes on the server | Small payloads, fast UI | One request per keystroke (debounced, served from cache). |
| Layered solution (5 projects) | Clear boundaries, easy to test and extend | More files than a single-project API for a small feature. |
| EC2 + Compose instead of ECS/App Runner | Free Tier, identical to local, easy to explain | Manual updates, no auto-scaling, plain HTTP. |
| Hand-written DTO mapping | No magic, easy to follow | A bit of repetition (fine at this size). |

## Next steps

- HTTPS: a domain + Caddy or Let's Encrypt in front of nginx, or an ALB with ACM.
- CI/CD: GitHub Actions to run the tests, build the images, push to ECR and redeploy.
- Put the selection in the URL (`?make=474&year=2015&type=car`) so results can be shared and survive a refresh.
- Redis cache if the API runs on more than one instance; warm the makes cache at startup.
- Rate limiting on the API (`Microsoft.AspNetCore.RateLimiting`).
- Structured logging + metrics (Serilog / OpenTelemetry).
- Generate the Angular service proxies from Swagger (NSwag) instead of writing them by hand.
- E2E tests (Playwright) for the main flow.

## How I used AI

I used Claude (Anthropic) as a pair programmer: to scaffold projects, draft boilerplate (DTOs, tests, Dockerfiles, nginx config), and talk through options. I reviewed every file, decided the structure, and ran the build and tests after each step.

**Things it got wrong that I fixed:**

1. **Flat structure.** Its first version was a single API project with a service and a controller. That works, but it is not how I structure services. I had it rebuilt as Domain / Application.Contracts / Application / Infrastructure / Web.Host, with the business rules (model-year range, search term) moved into domain value objects.
2. **An API that does not exist.** It configured the resilience handler with `.AddStandardResilienceHandler().Configure((options, serviceProvider) => ...)`. That overload does not exist in `Microsoft.Extensions.Http.Resilience` 8.10, so the build failed. I changed it to read `VpicOptions` from configuration and pass a plain `Action<HttpStandardResilienceOptions>`.
3. **Wrong error content type.** It put `[Produces("application/json")]` on the base controller. That made validation errors come back as `application/json` instead of `application/problem+json`. My integration tests caught it, and I removed the attribute.
