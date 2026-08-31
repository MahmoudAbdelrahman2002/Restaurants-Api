# Restaurants MVC frontend

ASP.NET Core MVC UI that calls the existing Restaurants Web API (Bearer tokens in session). No Node.js required.

## Run (two apps)

Terminal 1 — API:

```powershell
cd c:\Users\mwahi\source\repos\Restaurants\Restaurants_API
dotnet run --launch-profile https
```

API: `https://localhost:7282`

Terminal 2 — MVC:

```powershell
cd c:\Users\mwahi\source\repos\Restaurants\Restaurants.Mvc
dotnet run --launch-profile https
```

MVC: `https://localhost:7110` (also `http://localhost:5066`)

Open the **MVC** URL in the browser.

## Config

`ApiBaseUrl` in `appsettings.Development.json` defaults to `https://localhost:7282`.  
If HTTPS cert issues occur between the two apps, set it to `http://localhost:5240`.

## Features

- Browse/search restaurants (public)
- Login / register / logout
- Restaurant details (login required)
- Owner: create restaurant
- Admin/Owner: edit, delete, logo upload, dishes, role assign/unassign
- Profile: date of birth + nationality

Roles are exact: `Admin`, `Owner`, `User`.
