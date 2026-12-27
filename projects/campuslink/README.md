# CampusLink - stage 1

Sign-in, roles, user management (search and create) and `GET /api/me`.

**Compiles with no errors or warnings. Not yet tested end to end.**

## Requirements
- .NET 10 SDK
- Visual Studio 2026 with the "ASP.NET and web development" workload
- SQL Server LocalDB (or change the connection string in `appsettings.json`)
- Internet access (NuGet packages, Bootstrap and font CDNs)

## Setup
1. Open `CampusLink.sln` and let NuGet restore.
2. Right-click `CampusLink.Web` > **Set as Startup Project**.
3. Right-click it again > **Manage User Secrets**, then add your own values:

       { "Seed": { "AdminEmail": "admin@campuslink.local", "AdminPassword": "<your strong password>" } }

   The password needs 8+ characters with upper case, lower case, a digit and a symbol.
4. In **Package Manager Console**:

       Add-Migration InitialCreate -Project CampusLink.Infrastructure -StartupProject CampusLink.Web

5. Press F5. The app applies the migration and creates the roles and the first admin.

Database script (after step 4):

    Script-Migration -Idempotent -Project CampusLink.Infrastructure -StartupProject CampusLink.Web -Output database.sql

## Structure
| Project | Holds |
|---|---|
| Domain | Core rules (role names) |
| Application | Service contracts and data objects |
| Infrastructure | EF Core, Identity, seeding |
| Web | MVC views and API controllers |

## Test checklist
- [x] Solution builds
- [ ] Admin can sign in and sign out
- [ ] Admin can create a user; a duplicate email is rejected
- [ ] Search filters by name and email
- [ ] A Student account is denied `/Users`
- [ ] `/api/me` returns 401 when signed out

## Assumption to check against the specification
Roles are Admin, ITStaff, Faculty and Student (`AppRoles.cs`).
