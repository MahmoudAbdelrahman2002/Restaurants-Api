# Prompt: build an Angular frontend for the Restaurants API

Copy everything below the line into a new Cursor / ChatGPT session (with this backend repo available, or paste this file). Do not invent extra backend endpoints.

---

You are building a **new Angular frontend** for an existing ASP.NET Core Restaurants API. Create a standalone Angular app (latest LTS, standalone components, TypeScript, Angular routing, reactive forms, HttpClient). Put it in a sibling folder such as `restaurants-web/` next to the API, or `Restaurants.Web/` — do not mix frontend files into the .NET projects.

Talk **only** to this backend. Do not add cart, payments, reviews, maps, or fake APIs.

## Backend

- Base URL (HTTPS launch profile): `https://localhost:7282`
- HTTP fallback: `http://localhost:5240`
- Swagger UI is at the site root (`/`). Spec: `/swagger/v1/swagger.json`
- Identity group: `/api/identity` (ASP.NET Identity API + custom controller)
- JSON property names are **camelCase**

### CORS (do this first)

The API currently has **no CORS**. Before the Angular app can call it from `http://localhost:4200`, add CORS on the API:

- Allow origin `http://localhost:4200`
- Allow headers including `Authorization` and `Content-Type`
- Allow methods GET, POST, PUT, PATCH, DELETE
- `UseCors` must run before `UseAuthentication` / `UseAuthorization` / `MapControllers`

If you cannot change the API, document that the UI will fail with browser CORS errors.

## Authentication

Use **Bearer tokens**, not cookies.

| Action | Request |
|--------|---------|
| Register | `POST /api/identity/register` body `{ "email": string, "password": string }` |
| Login | `POST /api/identity/login?useCookies=false` body `{ "email": string, "password": string }` |
| Refresh | `POST /api/identity/refresh` body `{ "refreshToken": string }` |

Login response:

```json
{
  "tokenType": "Bearer",
  "accessToken": "<jwt>",
  "expiresIn": 3600,
  "refreshToken": "<token>"
}
```

- Persist `accessToken` and `refreshToken` (localStorage or a small auth service).
- Send `Authorization: Bearer <accessToken>` on every authenticated request.
- Add an HTTP interceptor for the header, 401 handling, and refresh-then-retry.
- Decode the JWT to read roles from claim `http://schemas.microsoft.com/ws/2008/06/identity/claims/role` (or `role`).

### Roles (exact spelling, case-sensitive)

- `Admin`
- `Owner`
- `User`

Never send `"owner"` or `"admin"` (lowercase). Identity role names are `Admin`, `Owner`, `User`.

Registration does **not** assign a role. A user with no role can log in but cannot create restaurants until someone assigns `Owner` or `Admin`.

### Identity extras

| Method | Path | Who | Body |
|--------|------|-----|------|
| PATCH | `/api/identity/update-details` | Any authenticated user | `{ "dateOfBirth": "yyyy-MM-dd" \| null, "nationality": string \| null }` |
| POST | `/api/identity/assign-role` | Admin or Owner | `{ "userEmail": string, "roleName": string }` |
| POST | `/api/identity/unassign-role` | Admin or Owner | `{ "userEmail": string, "roleName": string }` |

`dateOfBirth` is `DateOnly` — send a date string, not a full ISO DateTime.

## Authorization matrix (UI must match)

Resource checks on mutations use **restaurant `OwnerId`**, not “any user with the Owner role”. An Owner **cannot** edit or delete another owner’s restaurant. Admin **can delete any** restaurant. Admin **cannot** update/logo/dishes unless they own that restaurant (backend `Update` only allows the owner).

### Restaurants — `/api/restaurants`

| Method | Path | Auth |
|--------|------|------|
| GET | `/api/restaurants?searchPhrase=` | **Public** |
| GET | `/api/restaurants/{id}` | **Any authenticated user** (list is public; detail is not) |
| POST | `/api/restaurants` | Role **Owner** only |
| PUT | `/api/restaurants/{id}` | Role Admin or Owner, **and** current user must own this restaurant |
| DELETE | `/api/restaurants/{id}` | Admin (any restaurant) **or** the restaurant’s owner |
| POST | `/api/restaurants/{id}/logo` | Admin or Owner role, **and** must own this restaurant; `multipart/form-data` field name `file` |

Create body (JSON):

```json
{
  "name": "string (3–100 chars)",
  "description": "string (required)",
  "category": "Italian | Chinese | Mexican | Indian | French | Japanese",
  "hasDelivery": true,
  "contactEmail": "valid email",
  "contactNumber": "E.164-like, regex ^\\+?[1-9]\\d{1,14}$",
  "city": "string",
  "street": "string",
  "postalCode": "string"
}
```

PUT body: same fields **plus** `"id": <route id>` (must match the URL or the API returns 400).

POST create returns `201` with `Location` pointing at GET by id; body may be empty. PUT/DELETE/logo return `204`. Missing restaurant → `404`. Forbidden → `401`/`403`.

**RestaurantDto** (GET list and GET by id):

```ts
interface RestaurantDto {
  id: number;
  name: string;
  description: string;
  category: string;
  hasDelivery: boolean;
  city?: string | null;
  street?: string | null;
  postalCode?: string | null;
  dishes: DishDto[];
}
```

`LogoUrl` exists on the entity but is **not** on this DTO. Do not expect a logo URL in JSON. Upload logo anyway (owner feature); the UI can show a success message without displaying the blob URL.

### Dishes — `/api/restaurants/{restaurantId}/dishes`

| Method | Path | Auth |
|--------|------|------|
| GET | `/api/restaurants/{restaurantId}/dishes` | **Public** |
| GET | `/api/restaurants/{restaurantId}/dishes/{dishId}` | **Public** |
| POST | `/api/restaurants/{restaurantId}/dishes` | Admin or Owner role, **and** must own the restaurant |
| DELETE | `/api/restaurants/{restaurantId}/dishes` | Admin or Owner role, **and** Admin-or-owner resource delete; **deletes ALL dishes** |

There is **no** update-dish and **no** delete-single-dish endpoint. Do not build those screens.

POST body:

```json
{
  "name": "string",
  "description": "string",
  "kiloCalories": 0,
  "price": 0,
  "restaurantId": 0
}
```

`restaurantId` in the body **must equal** the route `restaurantId` or the API returns 400.

**DishDto:**

```ts
interface DishDto {
  id: number;
  name: string;
  description: string;
  kiloCalories?: number | null;
  price: number;
}
```

## Angular app — required screens and behavior

Use Angular standalone + `provideRouter` + `provideHttpClient` with interceptors.

1. **Restaurant list (public)** — `GET /api/restaurants` with optional `searchPhrase`. Cards: name, category, city, delivery flag. Click → detail (if not logged in, send the user to login first because GET-by-id requires auth).
2. **Restaurant detail (authenticated)** — name, description, category, address, delivery, dish list. Show owner actions only when the user is Admin/Owner (still expect 403 if they do not own this restaurant).
3. **Login / Register** — forms; after login go to the list.
4. **Create restaurant** — Owner only; hide the nav link otherwise. Categories dropdown with the six exact values. Phone validator matching the backend regex.
5. **Edit restaurant** — Owner (of this restaurant). Same form as create, include `id`.
6. **Upload logo** — file input, `FormData` with key `file`, `POST .../logo`. Do not set `Content-Type` manually (let the browser set the multipart boundary).
7. **Add dish** — Owner of this restaurant. Include `restaurantId` in the JSON.
8. **Delete all dishes** — dangerous; confirm dialog. Owner/Admin.
9. **Delete restaurant** — confirm dialog. Owner of this restaurant or Admin.
10. **Profile** — PATCH update-details (DOB + nationality).
11. **Assign / unassign role** — Admin or Owner only. Inputs: user email + role select (`Admin` / `Owner` / `User`).

**Guards**

- `authGuard` for detail, profile, mutations.
- `roleGuard(['Owner'])` for create restaurant.
- `roleGuard(['Admin','Owner'])` for role assignment.

**UX**

- Hide buttons the user cannot use (don’t only rely on 403).
- Show API validation errors (FluentValidation 400) in the form.
- Handle 401 (redirect login), 403 (toast: not allowed / not the owner), 404 (not found).
- Loading and empty states on lists.

**Config**

- `environment.ts` / `environment.development.ts` with `apiBaseUrl: 'https://localhost:7282'`.
- Typed API services: `AuthService`, `RestaurantsService`, `DishesService`, `IdentityService`.

## Out of scope

- Do not rewrite the .NET API except adding CORS if needed.
- Do not add endpoints, pagination, or fields the API does not return.
- Do not use cookie auth (`useCookies=true`).

## Done when

- `ng serve` on 4200 talks to the API on 7282.
- Anonymous user can search/list restaurants.
- Logged-in user can open a restaurant and see dishes.
- Owner can create a restaurant, edit their own, upload a logo, add a dish.
- Admin can delete any restaurant and assign roles.
- Owner cannot edit another owner’s restaurant (403 handled cleanly).
---
