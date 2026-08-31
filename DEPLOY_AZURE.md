# Deploy to Azure (API + MVC)

You need **two App Services** (or reuse your existing API app and add one for MVC).

| App | Project | Example name |
|-----|---------|----------------|
| API | `Restaurants_API` | `restaurants-api` |
| Website | `Restaurants.Mvc` | `restaurants-web-mvc` |

Also need: **Azure SQL** (connection string) and optionally **Blob Storage** + Application Insights (already used locally).

---

## 1. Create / reuse Azure resources

In [Azure Portal](https://portal.azure.com):

1. Resource group (e.g. `rg-restaurants`)
2. App Service plan (Linux or Windows, Basic B1+ is fine)
3. Web App for API: `restaurants-api`
4. Web App for MVC: `restaurants-mvc`
5. Azure SQL Database (if not already)

Allow the App Service outbound IPs (or “Allow Azure services”) on the SQL firewall.

---

## 2. Configure API App Service settings

**Configuration → Application settings** (do **not** put secrets in git):

| Name | Value |
|------|--------|
| `ConnectionStrings__DefaultConnection` | Your Azure SQL connection string |
| `BlobStorage__ConnectionString` | Storage account connection string |
| `BlobStorage__LogosContainerName` | `logos` |
| `ApplicationInsights__ConnectionString` | (optional) |
| `Cors__AllowedOrigins__0` | `https://<your-mvc-app>.azurewebsites.net` |

Example SQL format:

```text
Server=tcp:YOUR-SERVER.database.windows.net,1433;Initial Catalog=RestaurantDb;Persist Security Info=False;User ID=...;Password=...;MultipleActiveResultSets=True;Encrypt=True;TrustServerCertificate=False;
```

Restart the API app after saving.

> Earlier Azure crash: `ConnectionString property has not been initialized` — that means this setting was missing. Fix it before deploying.

---

## 3. Configure MVC App Service settings

| Name | Value |
|------|--------|
| `ApiBaseUrl` | `https://<your-api-app>.azurewebsites.net` |
| `ASPNETCORE_ENVIRONMENT` | `Production` |

Restart the MVC app after saving.

---

## 4. Publish from Visual Studio (easiest)

### API

1. Right-click `Restaurants_API` → **Publish**
2. **Azure** → **Azure App Service** → pick `restaurants-api`
3. Publish

### MVC

1. Right-click `Restaurants.Mvc` → **Publish**
2. Pick `restaurants-mvc`
3. Publish

Open: `https://<your-mvc-app>.azurewebsites.net`

---

## 5. Publish from CLI (optional)

Login and deploy zip publish:

```powershell
az login

# API
dotnet publish Restaurants_API/Restaurants.API.csproj -c Release -o ./publish-api
Compress-Archive -Path ./publish-api/* -DestinationPath api.zip -Force
az webapp deploy --resource-group rg-restaurants --name restaurants-api --src-path api.zip --type zip

# MVC
dotnet publish Restaurants.Mvc/Restaurants.Mvc.csproj -c Release -o ./publish-mvc
Compress-Archive -Path ./publish-mvc/* -DestinationPath mvc.zip -Force
az webapp deploy --resource-group rg-restaurants --name restaurants-mvc --src-path mvc.zip --type zip
```

Replace resource group and app names with yours.

---

## 6. Verify

1. API Swagger: `https://<api>.azurewebsites.net/`
2. `GET https://<api>.azurewebsites.net/api/restaurants`
3. MVC home: `https://<mvc>.azurewebsites.net/`
4. Register / login from MVC

If MVC shows connection errors, check `ApiBaseUrl` and that the API app is running.

If API fails on startup, open **Log stream** / **Diagnose** — usually missing SQL connection string or SQL login failed (you hit both before).

---

## Notes

- MVC calls the API **server-side** (HttpClient). Browser CORS is only needed if the browser calls the API directly.
- Do not commit Azure passwords or keys into `appsettings`.
- After changing App Settings, **Restart** the web app.
