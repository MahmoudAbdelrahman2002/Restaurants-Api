# Restaurants Angular frontend

Angular 19 standalone app for the Restaurants API.

## Prerequisites

- Node.js LTS (includes npm)
- API running at `https://localhost:7282` (or change `src/environments/environment.development.ts`)

The API must allow CORS from `http://localhost:4200` (already added in this repo).

If the browser blocks the self-signed HTTPS certificate, switch `apiBaseUrl` to `http://localhost:5240`.

## Run

```bash
cd restaurants-web
npm install
npm start
```

Then open `http://localhost:4200`.

## Notes

- Login uses Bearer tokens (`/api/identity/login?useCookies=false`).
- Roles are `Admin`, `Owner`, and `User` (exact case).
- New users have no role until an Admin or Owner assigns one.
- Restaurant detail requires login even though the list is public.
- An Owner cannot edit another owner's restaurant (API returns 403).
