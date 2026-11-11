# GroupFlow – React client (Subapp 2)

Single Page Application for GroupFlow, built with **React 19 + Vite + React Router**.
It talks to the ASP.NET 10 Web API in `../GroupFlowApi` through a client-side API service layer.

## Requirements

- [Node.js](https://nodejs.org) 20 or newer (includes npm)
- [.NET 10 SDK](https://dotnet.microsoft.com/download) (to run the API)
- The EF Core tool: `dotnet tool install --global dotnet-ef`

## How to run

The API and the React client run in **two separate terminals**.

### 1. Start the API (terminal 1)

```bash
cd GroupFlowApi
dotnet restore
dotnet ef database update
dotnet run --launch-profile http
```

Wait until it says `Now listening on: http://localhost:5158`.

### 2. Start the React client (terminal 2)

```bash
cd groupflow-client
npm install
cp .env.example .env        # Windows PowerShell: Copy-Item .env.example .env
npm run dev
```

Open **http://localhost:5173**.
Requests from the client to `/api/*` are forwarded to the API by the Vite dev proxy,
so no CORS setup is needed in development.

## Logging in

The client uses the real ASP.NET API for authentication
(ASP.NET Identity, `/api/auth/register` and `/api/auth/login`).

1. Start the API first (terminal in `GroupFlowApi`):
   ```bash
   dotnet ef database update      # only the first time
   dotnet run --launch-profile http   # http://localhost:5158
   ```
2. Start the client (`npm run dev`) and click **Create one** to register.
3. Password rules (Identity defaults): at least 6 characters, with an
   uppercase letter, a lowercase letter, a digit and a special character,
   e.g. `Test123!`.

There are no pre created user accounts, so users must create a new account before logging in. 
The API uses two roles: Admin and Student. 
Admin users can create, edit and delete courses.
Students have limited access to these functions. 
The Admin and Student roles are created automatically by the API. However, new users are not automatically assigned the Admin role. 

### Demo mode (without the API)

Set `VITE_USE_MOCK=true` in `.env` and restart `npm run dev`. The app then
uses built-in mock data and these demo accounts:

| Role | Email | Password |
|---|---|---|
| Teacher (Admin) | admin@groupflow.no | Admin123 |
| Student | student@groupflow.no | Student123 |

## Trying the app

The database starts empty. To test the application with the real API, an Admin account is required for administrative functions such as creating courses. The demo accounts listed above are only available in mock mode.

A suggested walkthrough:

1. Log in as **teacher** → **Courses** → **+ New course** (create one or more courses).
2. **Members** → **+ Add student**: add a student with the email `student@groupflow.no`
   in one of the courses (this links the demo student account to that course).
3. **Courses** → **Groups** → **+ New group**: create a few groups.
4. Log out and log in as **student** → open the course's groups → **Join group** / **Leave group**.

## Scripts

| Command | What it does |
|---|---|
| `npm run dev` | Start the development server on port 5173 |
| `npm run build` | Production build into `dist/` |
| `npm run lint` | Check the code with oxlint |

## Project structure

```
src/
  services/      Client-side API service layer – the only place that calls fetch()
    httpClient.js   fetch wrapper: base URL, JWT header, errors → ApiError
    courseService.js, groupService.js, memberService.js, authService.js
    mock/           Demo login used until the API has authentication
  context/       AuthProvider (who is logged in)
  hooks/         useAuth, useForm, useAsync, useDebounce
  components/    Layout, ProtectedRoute, FormField, ConfirmDialog, CapacityBar, …
  pages/         One component per page (route)
  utils/         validation.js (client-side rules), semesters.js
  index.css      All styles (design tokens + components)
```

## Main features

- **Courses:** list with search (name/join code) and semester filter, create, edit, delete (teachers).
- **Groups:** per course, server-side search on name and topic, create, edit, delete,
  and **join/leave** (one group per course, max 5 members – enforced by the API).
- **Students (members):** list with search and course filter, create, edit, remove (teachers).
- **Login/register** with client-side validation; protected and teacher-only routes.
- Loading, empty and error states, confirm dialogs, success messages and a responsive layout.