# AI Tutor API

A RESTful backend for **AI Tutor**, a graduation project built with ASP.NET Core Web API. It manages courses, lectures and sections (with PDF file uploads), student accounts with email verification, and quiz results, and serves the lecture and section PDFs to a client app.

> Screenshots: _add Swagger UI / app screenshots here (e.g. `docs/swagger.png`)_

## Features

- Student registration with email verification (6-digit code sent via SMTP using MailKit)
- Login that returns a signed JWT; ASP.NET Core Identity for user and password management
- Password reset flow: request a code by email, verify the code, set a new password
- Course, lecture and section management (create, read, update, delete) with image and PDF uploads
- Browse lectures per course and sections per lecture; view lecture and section PDFs as a file response
- Quiz results: save a student's score per course and list quizzes per user
- User profile: read, update and delete an account (delete requires password confirmation)
- Admin accounts that own the courses, lectures and sections they create
- Swagger UI with a custom file-upload operation filter

## Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core Web API, .NET 6 (`net6.0`) |
| ORM / DB | Entity Framework Core 6.0.35, SQL Server |
| Auth | ASP.NET Core Identity (`ApplicationUser : IdentityUser`), JWT Bearer 6.0.35 |
| Email | MailKit 4.12.1 (SMTP over STARTTLS) |
| API docs | Swashbuckle.AspNetCore (Swagger) 6.5.0 |
| Other packages | BCrypt.Net-Next 4.0.3, Portable.BouncyCastle 1.9.0 |

## Project Structure

```
Gradutionproject.sln
└── Gradutionproject/
    ├── Controllers/      Auth, Admin, Courses, CourseAdmin, Lecture, Section, Quiz, UserData
    ├── Models/           ApplicationUser, Admin, Course, Lecture, Section, Quiz
    ├── Dtos/             Create/read DTOs (courses, lectures, sections, quizzes, admins, password reset)
    ├── UdateModelsDTOs/  Update DTOs for courses, lectures and sections
    ├── ViewModel/        Register/Login models, EmailService, user update requests
    ├── AuthServices/     TokenService, FileUploadService
    ├── Helpers/          DocumentSettings (file save/delete helpers)
    ├── Context/          graduationDbContext (EF Core + Identity)
    ├── Migrations/       EF Core migrations (InitialMigration)
    ├── wwwroot/          Files/ (course PDFs) and Images/
    └── Program.cs        Service registration and middleware pipeline
```

## API Endpoints

All routes are prefixed with `api/`. Most write endpoints take `multipart/form-data`.

### Auth (`api/Auth`)
| Method | Route | Purpose |
|---|---|---|
| POST | `/api/Auth/register` | Register a student and email a verification code |
| POST | `/api/Auth/verify-email` | Confirm the email with the code |
| POST | `/api/Auth/login` | Log in, returns a JWT, user id and email |
| POST | `/api/Auth/forget-password` | Send a password reset code by email |
| POST | `/api/Auth/verify-code` | Verify the reset code |
| POST | `/api/Auth/Reset-Password` | Set a new password |

### Courses (`api/Courses`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Courses` | List courses |
| GET | `/api/Courses/courses/{courseId}/lectures` | Lectures of a course |
| GET | `/api/Courses/lectures/{lectureId}/sections` | Sections of a lecture |
| GET | `/api/Courses/courses/{courseId}/lectures/{lectureId}/file` | View a lecture PDF |
| GET | `/api/Courses/lectures/{lectureId}/sections/{sectionId}/file` | View a section PDF |
| POST | `/api/Courses/courses/{courseId}/lectures/upload` | Upload a lecture file |
| POST | `/api/Courses/lectures/{lectureId}/sections/upload` | Upload a section file |

### Course management (`api/CourseAdmin`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/CourseAdmin` | List courses |
| GET | `/api/CourseAdmin/{id}` | Get one course |
| POST | `/api/CourseAdmin` | Create a course (with image) |
| POST | `/api/CourseAdmin/update/{CourseID}` | Update a course |
| DELETE | `/api/CourseAdmin/{id}` | Delete a course |

### Lectures (`api/Lecture`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Lecture` | List lectures |
| GET | `/api/Lecture/{id}` | Get one lecture |
| POST | `/api/Lecture` | Create a lecture (with file) |
| POST | `/api/Lecture/update/{LectureId}` | Update a lecture |
| DELETE | `/api/Lecture/{id}` | Delete a lecture |

### Sections (`api/Section`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Section` | List sections |
| GET | `/api/Section/{id}` | Get one section |
| POST | `/api/Section` | Create a section (with file) |
| POST | `/api/Section/update/{SectionID}` | Update a section |
| DELETE | `/api/Section/{id}` | Delete a section |

### Quizzes (`api/Quiz`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Quiz/all-with-quizzes` | All users with their quizzes |
| GET | `/api/Quiz/{userId}/quizzes` | One user with their quizzes |
| POST | `/api/Quiz/add` | Save a quiz result (JSON body) |

### Admins (`api/Admin`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/Admin` | List admins |
| GET | `/api/Admin/{id}` | Get one admin |
| POST | `/api/Admin` | Create an admin |
| DELETE | `/api/Admin/{id}` | Delete an admin |

### User profile (`api/UserData`)
| Method | Route | Purpose |
|---|---|---|
| GET | `/api/UserData/user/{id}` | Get a user |
| POST | `/api/UserData/user/{id}` | Update a user |
| DELETE | `/api/UserData/user/{id}` | Delete a user (password confirmation in body) |

## Getting Started

### Prerequisites
- [.NET 6 SDK](https://dotnet.microsoft.com/download/dotnet/6.0)
- SQL Server (LocalDB, Express or a full instance)
- `dotnet-ef` tool: `dotnet tool install --global dotnet-ef --version 6.*`

### Configuration
`appsettings.json` is git-ignored, so create `Gradutionproject/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=AiTutorDb;Trusted_Connection=True;TrustServerCertificate=True"
  },
  "Jwt": {
    "Key": "<a long random secret, at least 32 characters>",
    "Issuer": "AiTutor",
    "Audience": "AiTutorUsers"
  }
}
```

### Database and run
```bash
cd Gradutionproject
dotnet restore
dotnet ef database update
dotnet run
```
Open the Swagger UI at `https://localhost:<port>/swagger` (the port is in `Properties/launchSettings.json`).

## Authentication and Authorization

- Users register, confirm their email with a one-time code (held in memory cache for a few minutes), then log in with email and password. Passwords are handled by ASP.NET Core Identity.
- Login returns a JWT (HMAC-SHA256, 5 hour lifetime) carrying the user id, email, username and a `role` claim. The bearer middleware validates issuer, audience, lifetime and signing key from the `Jwt` settings.
- An `AdminPolicy` is defined in `Program.cs`, and admin records live in an `Admins` table (one is seeded in the migration).
- Status: token issuing and validation are in place. Applying `[Authorize]` and role policies to individual endpoints is the next step, so for now treat the API as a development build.

## Roadmap
- Enforce `[Authorize]` and role-based policies on admin and user endpoints
- Move SMTP credentials and other secrets to user secrets or environment variables
- Add automated tests and a README with screenshots
