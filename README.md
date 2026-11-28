# Practical 11 – Smart Campus Service Portal

A student-level ASP.NET Core MVC application based on **.NET Technologies – Experiment 11**. It demonstrates MVC, Entity Framework Core with SQLite, CRUD operations for student service requests, campus events, and a JSON API.

## Features

- Dashboard with request counts and recent activity
- Submit, view, search, filter, edit and delete service requests
- List, add and delete campus events
- SQLite database using Entity Framework Core
- JSON API for service requests
- Bootstrap-based responsive interface
- Seeded demo request and campus events

## Technology

- C# / ASP.NET Core MVC
- .NET 8
- Entity Framework Core 8
- SQLite
- Bootstrap 5

## Requirements

Install the .NET 8 SDK. Check installation:

```bash
dotnet --version
```

## Run locally

Open a terminal in the folder containing `Practical11_SmartCampus.csproj`:

```bash
dotnet restore
dotnet build
dotnet run
```

Open:

- Website: https://localhost:7071
- HTTP website: http://localhost:5071
- Service requests API: https://localhost:7071/api/CampusApi/requests

If the HTTPS development certificate is not trusted, run:

```bash
dotnet dev-certs https --trust
```

Then restart the app. You can use the HTTP address if needed.

## Main routes

| Feature | URL |
|---|---|
| Dashboard | `/` |
| Service requests | `/ServiceRequests` |
| Create request | `/ServiceRequests/Create` |
| Campus events | `/CampusEvents` |
| Add campus event | `/CampusEvents/Create` |
| API: all requests | `/api/CampusApi/requests` |
| API: request by ID | `/api/CampusApi/requests/1` |

## API examples

### GET all requests

```http
GET /api/CampusApi/requests
```

### GET one request

```http
GET /api/CampusApi/requests/1
```

### POST a request

```http
POST /api/CampusApi/requests
Content-Type: application/json
```

```json
{
  "studentName": "Aarav Shah",
  "department": "Computer Engineering",
  "issue": "Projector not working",
  "description": "The projector in the classroom is not displaying the laptop screen.",
  "status": "Pending"
}
```

## Project structure

```text
Practical11_SmartCampus/
├── Controllers/
│   ├── CampusApiController.cs
│   ├── CampusEventsController.cs
│   ├── HomeController.cs
│   └── ServiceRequestsController.cs
├── Data/
│   ├── CampusDbContext.cs
│   └── CampusSeedData.cs
├── Models/
│   ├── CampusEvent.cs
│   └── ServiceRequest.cs
├── Properties/
│   └── launchSettings.json
├── Views/
│   ├── CampusEvents/
│   ├── Home/
│   ├── ServiceRequests/
│   └── Shared/
├── wwwroot/css/site.css
├── .gitignore
├── appsettings.json
├── Practical11_SmartCampus.csproj
├── Program.cs
└── README.md
```

## Database behavior

The application creates `smartcampus.db` automatically on first run and inserts sample records only when the relevant tables are empty. Existing service requests and events are not cleared on every restart.

The database file is ignored by Git. A fresh clone creates a new local database with the sample data.

## Push to GitHub

Create an empty GitHub repository, then run these commands in the project directory. Replace the URL with your own repository URL:

```bash
git init
git add .
git commit -m "Initial commit: Smart Campus Service Portal"
git branch -M main
git remote add origin https://github.com/YOUR-USERNAME/YOUR-REPOSITORY.git
git push -u origin main
```

If Git is already initialized, do not run `git init` again. Add, commit and push the files to your existing remote.

## Notes

This is a practical/demo application. It does not include authentication or role-based authorization. The API currently provides GET all, GET by ID and POST operations for service requests.
