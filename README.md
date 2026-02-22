# TaskManagement

A full-stack task management application built with **ASP.NET Core 10** (backend) and **Next.js 13 + TypeScript** (frontend), featuring JWT authentication, full CRUD operations, and a responsive Bootstrap 5 UI.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Backend API | ASP.NET Core 10 Web API |
| ORM | Entity Framework Core 10 |
| Database | SQLite |
| Authentication | JWT Bearer Tokens |
| Password Hashing | BCrypt.Net-Next |
| Frontend | Next.js 13 (Pages Router) |
| Language | TypeScript (strict) |
| UI | Bootstrap 5 |
| HTTP Client | Axios |

---

## Project Structure

```
TaskManagement/
├── backend/                        # ASP.NET Core Web API
│   ├── Controllers/
│   │   ├── AuthController.cs       # POST /api/auth/register, /login
│   │   └── TasksController.cs      # CRUD /api/tasks
│   ├── Data/
│   │   └── AppDbContext.cs         # EF Core DbContext
│   ├── DTOs/
│   │   ├── AuthDtos.cs
│   │   └── TaskDtos.cs
│   ├── Migrations/                 # EF Core migrations
│   ├── Models/
│   │   ├── TaskItem.cs
│   │   └── User.cs
│   ├── Services/
│   │   └── TokenService.cs         # JWT generation
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── Program.cs
│   ├── appsettings.json
│   └── backend.csproj
├── frontend/                       # Next.js TypeScript app
│   ├── components/
│   │   ├── Navbar.tsx
│   │   ├── TaskCard.tsx
│   │   └── TaskFormModal.tsx
│   ├── context/
│   │   └── AuthContext.tsx         # React auth context + hooks
│   ├── hooks/
│   │   └── withAuth.tsx            # Protected route HOC
│   ├── pages/
│   │   ├── _app.tsx
│   │   ├── index.tsx               # Redirects to /login or /tasks
│   │   ├── login.tsx
│   │   ├── register.tsx
│   │   └── tasks.tsx               # Main dashboard
│   ├── services/
│   │   └── api.ts                  # Typed Axios service layer
│   ├── types/
│   │   └── index.ts                # Shared TypeScript interfaces
│   ├── next.config.mjs
│   ├── tsconfig.json
│   └── package.json
└── .gitignore
```

---

## Prerequisites

Make sure the following are installed on your machine:

- [.NET SDK 10+](https://dotnet.microsoft.com/download) — verify with `dotnet --version`
- [Node.js 18+](https://nodejs.org/) — verify with `node --version`
- [npm 8+](https://www.npmjs.com/) — verify with `npm --version`
- [dotnet-ef CLI tool](https://learn.microsoft.com/en-us/ef/core/cli/dotnet):
  ```bash
  dotnet tool install --global dotnet-ef
  ```

---

## Getting Started

### 1. Clone the repository

```bash
git clone <your-repo-url>
cd TaskManagement
```

---

### 2. Run the Backend

```bash
cd backend
```

**Restore packages:**
```bash
dotnet restore
```

**Apply database migrations** (creates `tasks.db` SQLite file automatically):
```bash
dotnet ef database update
```

> The database migrations also run automatically on startup, so this step is optional.

**Start the API server:**
```bash
dotnet run --launch-profile http
```

The API will be available at: **`http://localhost:5000`**

OpenAPI spec: `http://localhost:5000/openapi/v1.json`

---

### 3. Run the Frontend

Open a **new terminal**, then:

```bash
cd frontend
npm install
npm run dev
```

The app will be available at: **`http://localhost:3000`**

---

## Using the Application

1. Open **`http://localhost:3000`** in your browser
2. Click **Register** and create an account (username, email, password min 6 chars)
3. **Log in** with your email and password
4. Use the **+ New Task** button to create tasks
5. Each task supports: **Title**, **Description**, **Due Date**, **Priority** (Low / Medium / High), **Status** (To Do / In Progress / Done), and **Category**
6. Use the **search bar** and **filter dropdowns** to find tasks
7. Click **Edit** or **Delete** on any task card to manage it
8. Click **Logout** in the navbar when done

---

## API Endpoints

### Auth

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| POST | `/api/auth/register` | Register a new user | No |
| POST | `/api/auth/login` | Login, returns JWT token | No |

### Tasks

| Method | Endpoint | Description | Auth Required |
|--------|----------|-------------|---------------|
| GET | `/api/tasks` | Get all tasks for logged-in user | Yes |
| GET | `/api/tasks/{id}` | Get a single task | Yes |
| POST | `/api/tasks` | Create a task | Yes |
| PUT | `/api/tasks/{id}` | Update a task | Yes |
| DELETE | `/api/tasks/{id}` | Delete a task | Yes |

---

## Environment Configuration

### Backend — `backend/appsettings.json`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=tasks.db"
  },
  "Jwt": {
    "Key": "YourSecretKeyHere_ChangeInProduction",
    "Issuer": "TaskManagementApi",
    "Audience": "TaskManagementClient",
    "ExpireMinutes": "1440"
  }
}
```

> **Important:** Change the `Jwt:Key` to a long, random secret before deploying to production. For production, use environment variables:
> ```bash
> export ASPNETCORE_Jwt__Key="your-actual-secret-key"
> ```
> This overrides the value in `appsettings.json` without committing secrets to Git.

### Frontend — `frontend/.env.local` (optional)

By default the frontend points to `http://localhost:5000/api`. To override:

```env
NEXT_PUBLIC_API_URL=http://localhost:5000/api
```

---

## Building for Production

### Backend

```bash
cd backend
dotnet publish -c Release -o ./publish
```

### Frontend

```bash
cd frontend
npm run build
npm start
```

---

## Running Both Servers Together (quick start)

Open two terminal windows/tabs:

**Terminal 1 — Backend:**
```bash
cd TaskManagement/backend && dotnet run --launch-profile http
```

**Terminal 2 — Frontend:**
```bash
cd TaskManagement/frontend && npm run dev
```

---

## Git Setup

```bash
# From the repo root
git init
git add .
git commit -m "Initial commit: full-stack task management app"
git remote add origin <your-repo-url>
git push -u origin main
```

The `.gitignore` already excludes `bin/`, `obj/`, `node_modules/`, `.next/`, `*.db`, and local env files.
