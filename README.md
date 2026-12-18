# Kudos Wall

A web app where colleagues thank each other in public. A kudos is a short message from one person to another, tagged with one of ten company values. Everyone who is signed in sees it on the wall and can like it.

Built by Muhammad Essat during a software developer apprenticeship at Blacklight Software, as a Blazor Server app on .NET 10 with SQL Server and ASP.NET Core Identity.

**Live demo:** https://kudos-wall.runasp.net/

![The Kudos Wall, with filters above a grid of kudos cards](docs/screenshots/kudos-wall.png)

The names in the screenshots are made up, apart from the author's.

```
[Browser] --SignalR--> [Kudos Wall: Blazor Server] --EF Core--> [SQL Server: KudosDbApp]
    |                          |
    |                          +-- ASP.NET Core Identity: Log in, Register, Log out (Razor Pages)
    |
    +-- JavaScript interop: confetti and a cheer for a new kudos, the delete dialog, Google Maps
```

## What it does

| Feature | How it works |
|---|---|
| Give kudos | Pick a colleague and a company value and write a message. Saving it sets off confetti and a cheer, then returns to the wall. You cannot give kudos to yourself: you are not in the list. |
| The wall | Every kudos as a card, newest first: the company value in its own colour, who it is to and from with their avatars, the message, the date and the number of likes. |
| Like | One like per person per kudos. You cannot like a kudos you gave. |
| Edit and delete | Only the person who gave a kudos sees its edit and delete buttons. Delete asks first, in a dialog. Opening the edit address of someone else's kudos shows Access Denied, because the check is made in the database query and not only by hiding the button. |
| Sort | Oldest first, newest first, top givers, top receivers, kudos I gave, kudos given to me. |
| Filter | Who from, who to, company value and a date range. A date in the future is brought back to today, and a range that ends before it starts shows a message instead of results. One button clears every filter. |
| Search | Text in the message, from the search box in the header. Letters, numbers, spaces and hyphens only. |
| Accounts | Register with a name, role, avatar address, email and password. Every page except Log in and Register needs you to be signed in. |

## Pages

| Page | Address | What it shows |
|---|---|---|
| Kudos wall | `/` | Who is signed in, the sort and filter controls, and every kudos as a card. |
| Search results | `/search/{term}` | The wall, narrowed to kudos whose message contains the term. |
| Add kudos | `/kudos/create` | The form for a new kudos: message, who it is for, company value. |
| Edit kudos | `/kudos/edit/{id}` | The same form for a kudos you gave, or Access Denied for anyone else's. |
| Log in | `/Identity/Account/Login` | Email and password, with a link to Register. |
| Register | `/Identity/Account/Register` | Name, role, avatar address, email and password. |
| Log out | `/Identity/Account/Logout` | A button to confirm, under a map of the office. |

## Screenshots

The wall with two filters on: kudos from one person to another.

![The Kudos Wall filtered by who from and who to, showing three kudos cards](docs/screenshots/kudos-wall-filters.png)

| Log in | Add kudos |
|---|---|
| ![The Log in page](docs/screenshots/login.png) | ![The Add kudos form, filled in](docs/screenshots/create-kudos.png) |

| Log out, with the office on a map | The wall on a phone |
|---|---|
| ![The Log out page with a Google map](docs/screenshots/logout-map.png) | <img src="docs/screenshots/kudos-wall-mobile.png" alt="The Kudos Wall at phone width" width="260"> |

## How it is built

| Area | What is used |
|---|---|
| App | Blazor Server on .NET 10, in C#. |
| Accounts | ASP.NET Core Identity. Its Log in, Register and Log out pages are scaffolded and restyled. |
| Data | Entity Framework Core 10, code first, on SQL Server. |
| Structure | Pages reach the database through repositories (`KudosRepository`, `UserRepository`, `CompanyValueRepository`) and find the signed-in user through `AuthService`. Each sits behind an interface and is registered for dependency injection in `Program.cs`. |
| Look | Bootstrap 5.3 and Bootstrap Icons, plus the app's own CSS. The layout adapts down to phone width. |
| In the browser | canvas-confetti, an applause sound, Bootstrap's modal and the Google Maps JavaScript API, all called through JavaScript interop. |
| Tests | NUnit, Moq, bUnit, FluentAssertions and Selenium. |
| Pipeline | GitHub Actions builds and runs the unit tests when `main` changes and on pull requests into `main`. The original Azure DevOps pipeline is kept as a record. |
| Hosting | The live demo runs on MonsterASP.NET's free plan. It was first deployed to Azure App Service. |

## Repository layout

```
Kudos Wall.sln
.github/workflows/             GitHub Actions: build and unit tests
azure-pipelines.yml            The original Azure DevOps pipeline, kept as a record
infra/                         Bicep template for the original Azure UAT environment, kept as a record
Kudos Wall/                    The web app
  Areas/Identity/Pages/        Log in, Register and Log out (Razor Pages)
  Data/                        AppKudosDbContext, and the start-up jobs for the live demo
  Migrations/                  Entity Framework migrations
  Models/                      ApplicationUser, KudosSticker, ReactionKudo, CompanyValue
  Pages/                       The wall, Add kudos and Edit kudos (Blazor), the host page and layout
  Repositories/                Database queries, behind interfaces
  Services/                    AuthService: who is signed in
  Shared/                      Nav bar, footer and main layout
  wwwroot/                     CSS, JavaScript interop and the applause sound
KudosWall.Tests/               Unit tests
KudosWall.IntegrationTests/    Repository tests against a real database
KudosWall.SystemTests/         Browser tests with Selenium
docs/screenshots/              The pictures in this README
```

## Run locally

It needs:

- The .NET SDK, version 10 or later.
- SQL Server. SQL Server Express is enough.
- The Entity Framework tool, version 10: `dotnet tool install --global dotnet-ef --version 10.0.15`. If an older one is installed, run the same command with `update` instead of `install`.
- Optionally, a Google Maps JavaScript API key, for the map on the Log out page.

Run each command from the folder that holds `Kudos Wall.sln`.

1. Save the connection string in user secrets, so it is never in a committed file. With Windows authentication it holds no password:

   ```powershell
   dotnet user-secrets set "ConnectionStrings:KudosDb" "Server=.\SQLEXPRESS;Database=KudosDbApp;Trusted_Connection=True;MultipleActiveResultSets=True;TrustServerCertificate=True" --project "Kudos Wall/Kudos Wall.csproj"
   ```

2. Optionally, save the maps key in the same way. A maps key can be read in the page by anyone who opens it, so restrict it in Google Cloud to your own site addresses and to the Maps JavaScript API and Places API:

   ```powershell
   dotnet user-secrets set "GoogleMaps:ApiKey" "<your key>" --project "Kudos Wall/Kudos Wall.csproj"
   ```

3. Create the database. It makes the tables, the ten company values, ten sample users and twelve sample kudos:

   ```powershell
   dotnet ef database update --project "Kudos Wall/Kudos Wall.csproj"
   ```

4. Trust the development HTTPS certificate, once per machine:

   ```powershell
   dotnet dev-certs https --trust
   ```

5. Start the app:

   ```powershell
   dotnet run --project "Kudos Wall/Kudos Wall.csproj" --launch-profile https
   ```

6. Open `https://localhost:7066`, choose Register A New Member, and register an account. The sample users cannot sign in; they are there so the wall has kudos and people to thank.

Use the `https` profile. The sign-in cookie is only sent over HTTPS, so signing in over `http` does not work.

## Settings

| Setting | Where it is kept | What it is |
|---|---|---|
| `ConnectionStrings:KudosDb` | User secrets on a developer's machine. On a server, an app setting or environment variable named `ConnectionStrings__KudosDb`. | The SQL Server connection string. Every page that reads or writes data needs it. |
| `GoogleMaps:ApiKey` | The same, as `GoogleMaps__ApiKey` on a server. | The key for the map on the Log out page. Without it the page still logs you out, but the map does not load. |
| `Database:MigrateOnStartup` | `appsettings.Production.json`, where it is on. | Applies any missing migrations as the app starts, so an empty database sets itself up. Off on a developer's machine. |
| `DataProtection:KeysFolder` | `appsettings.Production.json`. | Where the sign-in keys are saved, relative to the app's folder. Shared hosting has nowhere else to keep them, and without this everyone is signed out whenever the app restarts. |
| `Demo:Enabled`, `Demo:Email`, `Demo:Password` | `appsettings.Production.json`. | Turns on the public demo. A shared account is created as the app starts and shown on the Log in page, next to Register. The password is public on purpose. |

`appsettings.json` holds the connection string and the maps key with empty values, so the names are documented and nothing secret is committed. `appsettings.Production.json` is only read on a server, and holds nothing secret.

## Database

| Table | What it holds |
|---|---|
| `AspNetUsers` and the other `AspNet` tables | Identity's accounts. A user also has a name, a role and an avatar address. |
| `KudosSticker` | One kudos: the message, when it was given, who gave it, who received it and its company value. |
| `ReactionKudo` | One like: which kudos, and who liked it. |
| `CompanyValue` | The ten company values, and the colour of each one's card header. |

Deleting a kudos deletes its likes with it. A user who has given or received kudos cannot be deleted while those kudos exist.

There are four migrations. `InitialCreate` makes the tables and the ten company values. `AddUsersForSeedData` adds the ten sample users that the next one needs; it is dated just before it so it runs first, and on a database that already has those users it does nothing. `seedDB` adds twelve sample kudos and ten likes. `RemoveStaffTable` drops a `Staffs` table that was left from before ASP.NET Core Identity was added. On a developer's machine the app does not apply migrations when it starts, so after changing a model, add a migration and apply it:

```powershell
dotnet ef migrations add <Name> --project "Kudos Wall/Kudos Wall.csproj"
dotnet ef database update --project "Kudos Wall/Kudos Wall.csproj"
```

## Tests

| Project | Kind | Tools | What it covers | What it needs |
|---|---|---|---|---|
| `KudosWall.Tests` | Unit, 14 tests | NUnit, Moq, bUnit, the EF Core in-memory database | `AuthService`, the rules for liking a kudos, the models, and that the Log in page renders. | Nothing, apart from `HomePageTest`, which needs the database. |
| `KudosWall.IntegrationTests` | Integration, 6 tests | NUnit, FluentAssertions | `KudosRepository` against SQL Server: list, filter, search, create, edit as the owner, and edit refused for anyone else. | The development database, with its sample kudos and users. |
| `KudosWall.SystemTests` | System, 4 tests | NUnit, Selenium WebDriver, Chrome | The app end to end in a real browser: start it, log in, give a kudos and see it on the wall, and Access Denied on someone else's kudos. | Chrome, the database, and a registered account. |

The unit tests, as GitHub Actions runs them:

```powershell
dotnet test KudosWall.Tests/KudosWall.Tests.csproj --filter "FullyQualifiedName!~HomePageTest"
```

The system tests start the app themselves on `https://localhost:7066`, so stop any copy that is already running first.

## Pipeline

`.github/workflows/build-and-test.yml` runs on every push to `main`, on every pull request into `main` (so `develop` is checked before it is merged), and when started by hand from the Actions tab. GitHub runs it for free on a public repository. It builds the solution in Release on .NET 10 and runs the unit tests without `HomePageTest`.

`azure-pipelines.yml` is the pipeline the app used on Azure DevOps, kept as a record; GitHub does not run it. It ran on every push to `develop`, on a self-hosted agent, in three stages:

| Stage | What it does |
|---|---|
| Build and Test | Restores and builds the web app and the unit tests in Release, runs the unit tests without `HomePageTest`, then publishes the web app as a build artifact. |
| Deploy to Development | Deploys the artifact to the development Azure App Service. Off unless ticked when the run is started by hand. |
| Deploy to UAT | The same, to the UAT App Service. Also off unless ticked. |

The integration and system tests are not part of the pipeline, because they need a database and a browser.

## Live demo hosting

The live demo runs on MonsterASP.NET's free plan: a website on a free `runasp.net` address and a SQL Server database, both in its EU data centre.

- Git deploy in its Control Panel builds `Kudos Wall/Kudos Wall.csproj` from the `main` branch of this repository and publishes it.
- Two environment variables are set on the website: `ConnectionStrings__KudosDb`, the database's local connection string, and `GoogleMaps__ApiKey`.
- On its first start the app builds the database, the sample kudos and the demo account by itself, using the settings in `appsettings.Production.json`.

## Sign-in and security

- Every page needs a signed-in user except Log in and Register. This is a fallback authorization policy, so a new page is protected without anyone remembering to add it.
- A password needs at least 12 characters, with an upper-case letter, a lower-case letter, a number and a symbol.
- The sign-in cookie lasts 8 hours, is renewed while you are active, is only sent over HTTPS and cannot be read by scripts.
- The connection string and the maps key are kept in user secrets or app settings, never in the repository.
- Only the person who gave a kudos can edit it, and the query that loads it for editing checks that.
- On the live demo, visitors can use the shared demo account or register their own. If someone changes the demo password or deletes the demo account, the app puts it back the next time it starts.
- A search term may only hold letters, numbers, spaces and hyphens, and every query goes through Entity Framework Core, which sends values as parameters.

## Known limitations

- **Images come from other websites.** The logos and the default avatar are linked, not stored in the repository, and a user's avatar is whatever address they typed when they registered. An image disappears if the site that hosts it removes it.
- **The message box and the database disagree.** The box accepts 150 characters and the database column holds 100, so a message longer than 100 characters is not saved.
- **Anyone who can reach the site can register,** the live demo included. There is no email confirmation and no limit to a company's email addresses.
- **The live demo's account is shared.** Anyone can add kudos as Demo Visitor, so the live wall may hold visitors' messages. Anyone signed in as Demo Visitor can also change its password or delete it from the account pages; it stays broken for others until the app next starts, which on the free plan is after 3 hours without visitors.
- **Deleting is only checked on the page.** The wall shows the Delete button only on kudos you gave, but `DeleteSingleKudos` itself does not check who gave the kudos.
- **Account lockout is not switched on.** `Program.cs` sets five failed attempts, but the Log in page signs in with `lockoutOnFailure: false`, so the limit never applies.
- **The integration tests and `HomePageTest` read `appsettings.json`,** not user secrets. The connection string there is now empty, so they need it added locally, and not committed, before they run.
- **The system tests sign in with an account named in the test code,** which has to be registered in the database first.
