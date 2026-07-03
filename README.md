# .NET 10 BFF Pattern Sample

This project is a small Backends for Frontends (BFF) demo for junior developers.

The main idea: each frontend gets its own backend API. The Web, Mobile, and Desktop clients do not call the shared backend services directly. They call their own BFF, and the BFF prepares data in the shape that frontend needs.

Source pattern: <https://freedium-mirror.cfd/https://distributedsystemsmadeeasy.medium.com/backends-for-frontends-bff-pattern-architectural-patterns-6d79c229b3cf>

## Project Overview

| Project | Type | What it does | Runs on |
| --- | --- | --- | --- |
| `Services.Downstream` | Minimal API | Fake shared services: User, Auth, Cart, Payment | `http://localhost:5100` |
| `Bff.Web` | Minimal API | Builds a rich web dashboard response | `http://localhost:5201` |
| `Bff.Mobile` | Minimal API | Builds a small mobile response | `http://localhost:5202` |
| `Bff.Desktop` | Minimal API | Builds a desktop workspace response | `http://localhost:5203` |
| `Clients.WebConsole` | Console app | Fake web app client | n/a |
| `Clients.MobileConsole` | Console app | Fake mobile app client | n/a |
| `Clients.DesktopConsole` | Console app | Fake desktop app client | n/a |

## Architecture Flow

```mermaid
flowchart TD
    webClient["Web Console Client"]
    mobileClient["Mobile Console Client"]
    desktopClient["Desktop Console Client"]

    webBff["Web BFF<br/>Bff.Web"]
    mobileBff["Mobile BFF<br/>Bff.Mobile"]
    desktopBff["Desktop BFF<br/>Bff.Desktop"]

    downstream["Shared Downstream API<br/>Services.Downstream"]
    user["User"]
    auth["Auth"]
    cart["Cart"]
    payment["Payment"]

    webClient -->|"GET /dashboard/42"| webBff
    mobileClient -->|"GET /dashboard/42"| mobileBff
    desktopClient -->|"GET /dashboard/42"| desktopBff

    webBff --> downstream
    mobileBff --> downstream
    desktopBff --> downstream

    downstream --> user
    downstream --> auth
    downstream --> cart
    downstream --> payment
```

## Workflow

1. Start `Services.Downstream`.
2. Start the three BFF APIs.
3. Run one console client.
4. The console client calls only its matching BFF.
5. The BFF calls `Services.Downstream`.
6. The BFF combines the data and returns frontend-specific JSON.
7. The console client prints the JSON.

The important BFF rule in this sample:

```text
Client -> Its own BFF -> Shared backend services
```

Do not make the client call `Services.Downstream` directly.

## Code Flow

```mermaid
flowchart TD
    consoleProgram["Clients.*Console/Program.cs"]
    httpClient["HttpClient"]
    dashboardEndpoint["Bff.*/Program.cs<br/>MapGet('/dashboard/{userId}')"]
    downstreamClient["IHttpClientFactory<br/>downstream client"]
    getUser["GET /user/{id}"]
    getAuth["GET /auth/session/{userId}"]
    getCart["GET /cart/{userId}"]
    getPayment["GET /payment/methods/{userId}"]
    shapeJson["Create frontend-specific JSON"]
    printJson["Console prints formatted JSON"]

    consoleProgram --> httpClient
    httpClient -->|"GET /dashboard/42"| dashboardEndpoint
    dashboardEndpoint --> downstreamClient
    downstreamClient --> getUser
    downstreamClient --> getAuth
    downstreamClient --> getCart
    downstreamClient --> getPayment
    getUser --> shapeJson
    getAuth --> shapeJson
    getCart --> shapeJson
    getPayment --> shapeJson
    shapeJson --> printJson
```

## Endpoints

BFF endpoint:

- `GET /dashboard/{userId}`

Downstream fake service endpoints:

- `GET /user/{id}`
- `GET /auth/session/{userId}`
- `GET /cart/{userId}`
- `GET /payment/methods/{userId}`

## Why Three BFFs?

All three clients need dashboard data, but each client wants different JSON:

- Web wants a richer dashboard with widgets.
- Mobile wants a smaller response for a small screen.
- Desktop wants more workspace-style data and actions.

Without BFFs, one shared API often becomes too generic or too large. With BFFs, each frontend gets a response designed for itself.

## Run From CLI

Start the APIs in separate terminals:

```powershell
dotnet run --project src/Services.Downstream
dotnet run --project src/Bff.Web
dotnet run --project src/Bff.Mobile
dotnet run --project src/Bff.Desktop
```

Then run the fake clients:

```powershell
dotnet run --project src/Clients.WebConsole
dotnet run --project src/Clients.MobileConsole
dotnet run --project src/Clients.DesktopConsole
```

## Run Multiple Projects In Visual Studio Insiders

Open `BffPatternSample.slnx` in Visual Studio Insiders.

Configure multiple startup projects:

1. Right-click the solution.
2. Select `Configure Startup Projects`.
3. Choose `Multiple startup projects`.
4. Set these projects to `Start`:
   - `Services.Downstream`
   - `Bff.Web`
   - `Bff.Mobile`
   - `Bff.Desktop`
5. Leave the three `Clients.*Console` projects as `None`.
6. Start debugging or start without debugging.

After the APIs are running, test with either option:

- Right-click a console client project and choose `Debug > Start New Instance`.
- Or run the client from a terminal with `dotnet run --project src/Clients.WebConsole`.

Keep the console clients out of the startup list because they can run before the APIs finish starting.

## Quick Browser Test

With the APIs running, open:

- `http://localhost:5201/dashboard/42`
- `http://localhost:5202/dashboard/42`
- `http://localhost:5203/dashboard/42`

Each URL should return a different JSON shape for the same user.
