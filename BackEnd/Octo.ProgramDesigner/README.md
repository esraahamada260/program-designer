# Program Designer API

A REST API built with ASP.NET Core for creating and validating structured learning programs.

A learning program is represented as a tree containing **Groups** and **Steps**. The API also validates prerequisite relationships and detects invalid or potentially unreachable learning paths.

---

# Getting Started

## Prerequisites

Make sure you have:

- .NET SDK installed
- Visual Studio, Visual Studio Code, or JetBrains Rider

Check your .NET installation:

```bash
dotnet --version
```

---

## Option 1: Run with Visual Studio

1. Open the solution file in Visual Studio.
2. Set `Octo.ProgramDesigner` as the startup project.
3. Click the **Run** button or press:

```text
F5
```

The API will start and Scalar should open automatically in your browser.

If Scalar does not open automatically, use the HTTPS URL shown in the Visual Studio output and add:

```text
/scalar
```

Example:

```text
https://localhost:7010/scalar
```

> The port may be different on your machine.

---

## Option 2: Run from the Terminal

From the solution directory:

```bash
dotnet restore
dotnet build
dotnet run --project Octo.ProgramDesigner
```

The terminal will display the available URLs, for example:

```text
https://localhost:7010
http://localhost:5000
```

Open Scalar using:

```text
https://localhost:7010/scalar
```

Use the actual port displayed in your terminal.

---

## Option 3: Run from the API Project Folder

Navigate to the API project:

```bash
cd Octo.ProgramDesigner
```

Then run:

```bash
dotnet run
```

Open the Scalar URL using the port displayed in the terminal.

---

## Run the Tests

From the solution directory:

```bash
dotnet test
```

You can also run the tests from Visual Studio:

```text
Test → Test Explorer → Run All Tests
```

---

# API Endpoints

The API uses the following base route:

```text
/api/Programs
```

### Create a Program

```http
POST /api/Programs
```

Creates and stores a new learning program.

### Get a Program

```http
GET /api/Programs/{id}
```

Returns a program by its ID.

### Validate a Program

```http
POST /api/Programs/{id}/validate
```

Validates the program structure and prerequisite relationships.

Example response:

```json
{
  "isValid": true,
  "impossiblePrerequisites": [],
  "reachabilityWarnings": []
}
```

---

# How the Project Works

A learning program has one root group.

The tree can contain two types of nodes:

### Step

A single learning activity.

Supported types:

- `Course`
- `Session`
- `Project`

### Group

A container that can hold Steps or other Groups.

Supported rules:

- `InOrder` — children are arranged in sequence.
- `Choice` — the learner may complete only part of the available choices.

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

# Validation Rules

The API checks for the following problems:

### Self Prerequisite

A node cannot depend on itself.

```text
Step A → requires Step A
```

### Descendant Prerequisite

A group cannot depend on a node inside itself.

### Prerequisite Appears Later

A node cannot depend on another node that appears later in the program structure.

```text
Step A → requires Step B
Step B
```

### Circular Dependencies

The API detects prerequisite cycles.

```text
Step A → requires Step B
Step B → requires Step A
```

### Reachability Warnings

A warning is returned when a node depends on something that may not be completed because it exists inside an optional `Choice` path.

A warning does not necessarily make the entire program invalid.

---

# Example Request

```json
{
  "name": "Computer Science",
  "rootGroup": {
    "name": "Computer Science",
    "rule": "InOrder",
    "requiredCount": null,
    "prerequisiteId": null,
    "children": [
      {
        "nodeType": "step",
        "name": "Introduction to Computing",
        "stepType": "Course",
        "prerequisiteId": null
      }
    ]
  }
}
```

---

# Project Structure

```text
Octo.ProgramDesigner/
│
├── Controllers/
│   └── ProgramsController.cs
│
├── Models/
│   ├── LearningProgram.cs
│   ├── ProgramNode.cs
│   ├── GroupRule.cs
│   ├── Group.cs
│   └── Step.cs
│
├── DTOs/
│   ├── CreateProgramRequest.cs
│   ├── ProgramNodeRequest.cs
│   ├── GroupRequest.cs
│   ├── ValidationResult.cs
│   └── StepRequest.cs
│
├── Repositories/
│   ├── IProgramRepository.cs
│   └── InMemoryProgramRepository.cs
│
├── Services/
│   ├── IProgramValidationService.cs
│   ├── ProgramMapper.cs
│   └── ProgramValidationService.cs
│
└── Program.cs

Octo.ProgramDesigner.Tests/
└── ProgramValidationServiceTests.cs
```

---

# Data Storage

The project currently uses an **in-memory repository**.

This means:

- No database setup is required.
- Data exists only while the API is running.
- Restarting the application removes all created programs.

---

# API Documentation

The project uses **Scalar** for interactive API documentation.

After running the API, open:

```text
https://localhost:<port>/scalar
```

Scalar allows you to test all API endpoints directly from the browser.

---

# AI Tools

AI tools were used as development assistants for:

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