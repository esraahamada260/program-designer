# Program Designer

A full-stack application for creating, viewing, and validating structured learning programs.

The project consists of:

- **Backend:** ASP.NET Core Web API
- **Frontend:** HTML, CSS, and JavaScript
- **API Documentation:** Scalar
- **Testing:** xUnit

---

# How to Run the Full Project

## 1. Prerequisites

Make sure you have:

- .NET SDK
- Visual Studio, VS Code, or JetBrains Rider
- A modern web browser

Check that .NET is installed:

```bash
dotnet --version
```

---

## 2. Run the Backend

### Using Visual Studio

1. Open the solution in Visual Studio.
2. Set `Octo.ProgramDesigner` as the startup project.
3. Press `F5` or click **Run**.

### Using the Terminal

From the solution directory:

```bash
dotnet restore
dotnet build
dotnet run --project Octo.ProgramDesigner
```

The terminal or Visual Studio will show the API URL, for example:

```text
https://localhost:7010
```

> The port may be different on your machine.

---

## 3. Test the Backend with Scalar

After starting the backend, open:

```text
https://localhost:<port>/scalar
```

Example:

```text
https://localhost:7010/scalar
```

You can use Scalar to test all API endpoints.

---

## 4. Run the Frontend

Open the frontend folder and launch:

```text
index.html
```

You can open it directly in your browser or use a local development server such as the **Live Server** extension in VS Code.

---

## 5. Connect the Frontend to the Backend

In the frontend, configure the API Base URL using the URL displayed when the backend starts.

Example:

```text
https://localhost:7010
```

Do not add:

```text
/scalar
```

The frontend communicates with these endpoints:

```text
POST /api/Programs
GET  /api/Programs/{id}
POST /api/Programs/{id}/validate
```

The full create endpoint, for example, would be:

```text
https://localhost:7010/api/Programs
```

---

## 6. Using the Application

After both the frontend and backend are running:

1. Open the frontend.
2. Configure the backend API URL.
3. Create a new program or load the sample program.
4. Add Groups and Steps to build the program structure.
5. Click **Create via API** to save the program.
6. Use the program ID to retrieve the saved program.
7. Click **Validate** to check the program structure and prerequisites.

---

# Project Structure

```text
Program-Designer/
│
├── Octo.ProgramDesigner/
│   ├── Controllers/
│   ├── Models/
│   ├── DTOs/
│   ├── Repositories/
│   ├── Services/
│   └── Program.cs
│
├── Octo.ProgramDesigner.Tests/
│   └── ProgramValidationServiceTests.cs
│
├── frontend/
│   ├── index.html
│   ├── styles.css
│   └── script.js
│
└── README.md
```

> The exact frontend file names may differ depending on the project structure.

---

# How the Application Works

A learning program is represented as a tree containing two types of nodes:

## Groups

Groups organize other Groups and Steps.

Supported rules:

- `InOrder` — children are arranged in sequence.
- `Choice` — only a required number of available choices may need to be completed.

## Steps

Steps represent individual learning activities.

Supported types:

- `Course`
- `Session`
- `Project`

Example:

```text
Computer Science
│
├── Foundations
│   ├── Introduction to Computing
│   └── Mathematics for Computing
│
├── Major (Choice)
│   ├── AI
│   ├── IT
│   └── Programming
│
└── Final Capstone
```

---

# API Endpoints

## Create a Program

```http
POST /api/Programs
```

Creates and stores a new learning program.

## Get a Program

```http
GET /api/Programs/{id}
```

Returns a previously created program.

## Validate a Program

```http
POST /api/Programs/{id}/validate
```

Validates the program structure and prerequisite relationships.

Example:

```json
{
  "isValid": true,
  "impossiblePrerequisites": [],
  "reachabilityWarnings": []
}
```

---

# Validation Rules

The API checks for:

- A node depending on itself.
- A group depending on one of its descendants.
- A prerequisite that appears later in the program.
- Circular prerequisite dependencies.
- Potential reachability problems caused by optional `Choice` paths.

Reachability problems are returned as warnings and do not necessarily make the program invalid.

---

# Data Storage

The backend uses an **in-memory repository**.

This means:

- No database setup is required.
- Data is stored while the API is running.
- Restarting the backend removes previously created programs.

---

# Running the Tests

From the solution directory:

```bash
dotnet test
```

Or in Visual Studio:

```text
Test → Test Explorer → Run All Tests
```

The tests cover the main validation scenarios.

---

# Troubleshooting

## Frontend shows `Failed to fetch`

Check that:

- The backend is running.
- The API Base URL uses the correct port.
- The HTTPS development certificate is trusted.
- CORS is enabled in the backend.

## Frontend shows `HTTP 404`

Make sure the frontend uses:

```text
/api/Programs
```

and not:

```text
/programs
```

## Scalar does not open

Use the URL shown when the backend starts and add:

```text
/scalar
```

---

# AI Tools

AI tools were used during development as assistants for:

- Discussing implementation approaches
- Debugging
- Reviewing validation logic
- Explaining algorithms
- Improving documentation

All suggestions were reviewed, adapted, implemented, and tested during development.

---

# Author

**Esraa Hamada**

Full Stack .NET Developer