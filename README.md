# .NET 10 BFF Pattern Sample

This repository demonstrates the Backends for Frontends pattern with three fake frontend clients:

- Web console app
- Mobile console app
- Desktop console app

Each client talks to its own BFF API. The BFF APIs call the same fake downstream services, then return a response shape designed for that frontend.

Source pattern: <https://freedium-mirror.cfd/https://distributedsystemsmadeeasy.medium.com/backends-for-frontends-bff-pattern-architectural-patterns-6d79c229b3cf>

## Project Overview

| Project | Type | Purpose | URL |
| --- | --- | --- | --- |
| `Services.Downstream` | Minimal API | Fake User/Auth/Cart/Payment services | `http://localhost:5100` |
| `Bff.Web` | Minimal API | Web-specific dashboard API | `http://localhost:5201` |
| `Bff.Mobile` | Minimal API | Mobile-specific dashboard API | `http://localhost:5202` |
| `Bff.Desktop` | Minimal API | Desktop-specific dashboard API | `http://localhost:5203` |
| `Clients.WebConsole` | Console app | Fake web frontend | n/a |
| `Clients.MobileConsole` | Console app | Fake mobile frontend | n/a |
| `Clients.DesktopConsole` | Console app | Fake desktop frontend | n/a |

## Workflow

```text
Web console     -> Bff.Web     -> Services.Downstream
Mobile console  -> Bff.Mobile  -> Services.Downstream
Desktop console -> Bff.Desktop -> Services.Downstream
```

```mermaid
flowchart TD
    webClient["Clients.WebConsole<br/>Fake web app"]
    mobileClient["Clients.MobileConsole<br/>Fake mobile app"]
    desktopClient["Clients.DesktopConsole<br/>Fake desktop app"]

    webBff["Bff.Web<br/>Web dashboard shape"]
    mobileBff["Bff.Mobile<br/>Compact mobile shape"]
    desktopBff["Bff.Desktop<br/>Desktop workspace shape"]

    downstream["Services.Downstream"]
    user["/user/{id}"]
    auth["/auth/session/{userId}"]
    cart["/cart/{userId}"]
    payment["/payment/methods/{userId}"]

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

Downstream fake endpoints:

- `GET /user/{id}`
- `GET /auth/session/{userId}`
- `GET /cart/{userId}`
- `GET /payment/methods/{userId}`

BFF endpoint:

- `GET /dashboard/{userId}`

The three BFFs call similar downstream data, but they return different JSON:

- Web returns a richer dashboard shape.
- Mobile returns a compact shape.
- Desktop returns an operations/workspace shape.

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
