<div align="center">

# PROGRAM DESIGNER

### Design. Organize. Validate. Learn.

**A Full-Stack Learning Program Design & Validation System**

Create structured learning programs, organize educational activities into hierarchical paths, define prerequisite dependencies, and validate program logic through an intelligent validation engine.

<br/>

[![.NET](https://img.shields.io/badge/.NET-ASP.NET%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/Language-C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/en-us/dotnet/csharp/)
[![JavaScript](https://img.shields.io/badge/Frontend-JavaScript-F7DF1E?style=for-the-badge&logo=javascript&logoColor=black)](https://developer.mozilla.org/en-US/docs/Web/JavaScript)
[![HTML5](https://img.shields.io/badge/HTML5-Frontend-E34F26?style=for-the-badge&logo=html5&logoColor=white)](https://developer.mozilla.org/en-US/docs/Web/HTML)
[![CSS3](https://img.shields.io/badge/CSS3-Styling-1572B6?style=for-the-badge&logo=css3&logoColor=white)](https://developer.mozilla.org/en-US/docs/Web/CSS)
[![xUnit](https://img.shields.io/badge/Testing-xUnit-512BD4?style=for-the-badge)](https://xunit.net/)

<br/>

**[GitHub Repository](https://github.com/esraahamada260/program-designer)**

</div>

---

## TABLE OF CONTENTS

- [Overview](#-overview)
- [The Problem](#-the-problem)
- [The Solution](#-the-solution)
- [Core Features](#-core-features)
- [System Architecture](#-system-architecture)
- [How the System Works](#-how-the-system-works)
- [Learning Program Structure](#-learning-program-structure)
- [Validation Engine](#-validation-engine)
- [Validation Rules](#-validation-rules)
- [API Reference](#-api-reference)
- [Technology Stack](#-technology-stack)
- [Project Structure](#-project-structure)
- [Getting Started](#-getting-started)
- [Running the Application](#-running-the-application)
- [Testing](#-testing)
- [Data Storage](#-data-storage)
- [Troubleshooting](#-troubleshooting)
- [AI-Assisted Development](#-ai-assisted-development)
- [Author](#-author)

---

# 🌟 Overview

**Program Designer** is a full-stack application designed to create, manage, retrieve, and validate structured learning programs.

Instead of representing an educational program as a simple list of courses, the system models it as a hierarchical structure consisting of nested groups and individual learning activities.

It allows users to:

- Build structured educational programs.
- Organize learning activities into nested groups.
- Define sequential and alternative learning paths.
- Specify prerequisite relationships between activities.
- Save and retrieve complete program structures.
- Analyze prerequisite dependencies.
- Detect logical inconsistencies and circular dependencies.
- Identify potentially unreachable learning activities.

The application combines an interactive frontend with an ASP.NET Core Web API and a dedicated validation engine responsible for analyzing the logical correctness of learning programs.

### Project Highlights

| Area | Description |
|---|---|
| Program Design | Create hierarchical learning programs |
| Structure Management | Organize Groups and Steps |
| Learning Paths | Support sequential and choice-based paths |
| Dependencies | Define prerequisite relationships |
| Validation | Analyze program structure and dependencies |
| API | RESTful endpoints for program operations |
| Documentation | Interactive API documentation using Scalar |
| Testing | Automated tests using xUnit |
| Storage | In-memory repository |

---

# 🎯 The Problem

Designing a structured educational program involves more than collecting courses and arranging them in a list.

Real-world learning programs may contain:

- Mandatory learning activities.
- Optional educational paths.
- Nested learning modules.
- Alternative learning choices.
- Prerequisite requirements.
- Dependencies between different activities.

These relationships introduce logical challenges.

For example:

- What happens if an activity depends on itself?
- What if a group depends on one of its own children?
- What if an activity requires another activity that appears later in the learning sequence?
- What if two or more activities depend on each other in a circular chain?
- What if an activity becomes impossible to reach because of the program's choice rules?

A simple CRUD system cannot reliably detect these problems.

**Program Designer addresses these challenges by introducing a structured program model and a validation engine that analyzes both the hierarchy and the logical relationships between learning activities.**

---

# 💡 The Solution

The application represents every learning program as a hierarchical tree.

The tree contains two fundamental node types:

1. **Groups:** Containers that organize other groups and learning activities.
2. **Steps:** Individual educational activities.

Each group follows a specific execution rule, while each step represents an actual learning activity.

The validation engine analyzes this structure and its prerequisite relationships to identify impossible dependencies, circular references, ordering violations, and potential reachability issues.

The result is a system that does not simply store educational programs, but also evaluates whether their logical structure makes sense.

---

# ✨ Core Features

### 01. Structured Program Creation

Create complete learning programs with a hierarchical structure instead of maintaining flat lists of educational activities.

### 02. Nested Groups

Organize learning content into multiple levels of nested groups.

Groups can contain:

- Other Groups.
- Learning Steps.

This allows complex educational programs to be represented in a clear and organized way.

### 03. Multiple Group Rules

The application supports two different group execution rules:

| Rule | Description |
|---|---|
| `InOrder` | Children must follow a specific execution sequence. |
| `Choice` | Learners can choose from available child elements according to the configured selection requirements. |

### 04. Multiple Learning Activity Types

Steps represent individual learning activities and support three types:

- `Course`
- `Session`
- `Project`

### 05. Prerequisite Management

Define dependencies between learning activities to ensure that required knowledge or activities are completed before dependent activities.

### 06. Intelligent Validation

Analyze the program structure and prerequisite relationships to identify logical problems.

### 07. Circular Dependency Detection

Detect dependency cycles that make the learning requirements logically impossible to satisfy.

### 08. Reachability Analysis

Identify activities that may become unreachable because of optional choice-based learning paths.

### 09. RESTful API Integration

Create, retrieve, and validate programs through dedicated ASP.NET Core API endpoints.

### 10. Interactive API Documentation

Explore and test API endpoints through Scalar without requiring additional API testing software.

---

# 🏗 System Architecture

The application follows a full-stack architecture that separates the user interface, API layer, business logic, and data storage responsibilities.

### High-Level Architecture

<div align="center">

  <img src="https://img.shields.io/badge/CLIENT-FRONTEND-2563EB?style=for-the-badge" />
  <br/>
  <b>HTML · CSS · JavaScript</b>
  <br/>
  Interactive Program Designer Interface
  <br/><br/>

  ⬇️ HTTP Requests / JSON Responses ⬆️

  <br/>

  <img src="https://img.shields.io/badge/API-ASP.NET%20CORE-7C3AED?style=for-the-badge" />
  <br/>
  <b>Controllers</b>
  <br/>
  API Endpoints & Request Handling
  <br/><br/>

  ⬇️

  <img src="https://img.shields.io/badge/BUSINESS%20LOGIC-SERVICES-0891B2?style=for-the-badge" />
  <br/>
  <b>Services</b>
  <br/>
  Program Operations & Validation Logic
  <br/><br/>

  ⬇️

  <img src="https://img.shields.io/badge/DATA%20ACCESS-REPOSITORY-059669?style=for-the-badge" />
  <br/>
  <b>In-Memory Repository</b>
  <br/>
  Program Storage & Retrieval
  <br/><br/>

  <img src="https://img.shields.io/badge/TESTING-xUNIT-512BD4?style=for-the-badge" />
  <br/>
  Automated Validation Tests

</div>

### Main Components

| Component | Responsibility |
|---|---|
| Frontend | Program creation and user interaction |
| Controllers | Receive HTTP requests and return responses |
| Models | Represent program data and its structure |
| DTOs | Define data transfer contracts |
| Services | Handle application operations and business logic |
| Repositories | Handle program persistence and retrieval |
| Validation Engine | Analyze program consistency and dependencies |
| xUnit Tests | Verify validation behavior |

---

# 🌳 How the System Works

A learning program is represented as a tree of nodes.

The root represents the entire learning program, while its children represent groups and individual learning activities.

### Example Learning Program

Consider a Computer Science learning program:

<div align="center">

<img src="https://img.shields.io/badge/LEARNING%20PROGRAM-Computer%20Science-312E81?style=for-the-badge" />

</div>

    Computer Science
    │
    ├── Foundations (InOrder)
    │   │
    │   ├── Introduction to Computing
    │   └── Mathematics for Computing
    │
    ├── Major (Choice)
    │   │
    │   ├── Artificial Intelligence
    │   ├── Information Technology
    │   └── Programming
    │
    └── Final Capstone Project

This example demonstrates how the system can combine:

- Mandatory sequential learning activities.
- Alternative educational paths.
- Different types of learning activities.
- Nested program structures.

## 1. Groups

Groups are structural containers used to organize learning activities.

A group can contain other groups or individual steps.

### InOrder

An `InOrder` group requires its children to follow a specific sequence.

Example:

    Foundations
    │
    ├── Introduction to Computing
    ├── Programming Fundamentals
    └── Data Structures

The intended learning sequence is:

    Introduction to Computing
              ↓
    Programming Fundamentals
              ↓
       Data Structures

### Choice

A `Choice` group represents an alternative learning path where learners can select from available children according to the configured choice requirements.

Example:

    Specialization (Choice)
    │
    ├── Artificial Intelligence
    ├── Information Technology
    └── Software Engineering

This allows a learning program to offer multiple educational directions instead of forcing every learner through the same activities.

## 2. Steps

Steps represent individual educational activities.

The supported step types are:

| Type | Description |
|---|---|
| Course | A structured educational course |
| Session | An individual learning session |
| Project | A practical project or implementation activity |

Steps can participate in prerequisite relationships with other activities.

---

# 🧠 Validation Engine

One of the most important parts of Program Designer is its validation functionality.

The validation engine goes beyond checking whether a program contains valid data.

It analyzes the logical relationships between nodes and evaluates whether the program's learning dependencies are consistent.

### Validation Workflow

    Learning Program
           │
           ▼
    Load Program Structure
           │
           ▼
    Analyze Program Nodes
           │
           ▼
    Analyze Prerequisite Relationships
           │
           ▼
    Check Structural Rules
           │
           ▼
    Detect Dependency Problems
           │
           ▼
    Analyze Reachability
           │
           ▼
    Generate Validation Result
           │
           ▼
    Return API Response

## Validation Categories

### 1. Self-Dependency Detection

A node must not depend on itself.

Invalid example:

    Programming Fundamentals
             │
             └── Prerequisite:
                 Programming Fundamentals

This creates an impossible requirement because the activity requires itself to be completed first.

### 2. Descendant Dependency Detection

A group must not depend on one of its descendants.

Example:

    Programming Group
           │
           ├── Programming Basics
           └── Advanced Programming

If the parent group depends on one of its own children, the hierarchy creates a logical inconsistency.

### 3. Prerequisite Ordering Validation

A prerequisite must respect the program's intended execution order.

Invalid example:

    Step A
      │
      └── Requires Step B

    Step B appears later in the sequence.

This creates an ordering violation because the required activity comes after the activity that depends on it.

### 4. Circular Dependency Detection

The validation engine checks for circular prerequisite relationships.

Example:

    Step A
      │
      ▼
    Step B
      │
      ▼
    Step C
      │
      ▼
    Step A

This creates a cycle in which every activity indirectly depends on itself.

Such a dependency chain makes the learning requirements impossible to satisfy.

### 5. Reachability Analysis

The system also checks for potential reachability problems caused by optional `Choice` paths.

An activity may exist in the program structure but still be impossible to reach under certain selection or prerequisite conditions.

These cases are reported as warnings rather than automatically treating every reachability issue as a fatal validation error.

---

# ⚖️ Validation Results

The validation endpoint returns information about the program's logical consistency.

The response distinguishes between program validity, impossible prerequisites, and reachability warnings.

### Example Response

    {
      "isValid": true,
      "impossiblePrerequisites": [],
      "reachabilityWarnings": []
    }

### Understanding the Result

| Property | Meaning |
|---|---|
| `isValid` | Indicates whether the program passes the validation rules. |
| `impossiblePrerequisites` | Contains impossible prerequisite relationships. |
| `reachabilityWarnings` | Contains potential problems related to activity reachability. |

**Important:** Reachability warnings do not necessarily make a program invalid.

This distinction allows the system to report potential concerns without confusing them with actual logical errors.

---

# 🔌 API Reference

The backend exposes RESTful endpoints for creating, retrieving, and validating learning programs.

**Base URL:**

    https://localhost:<port>

The actual port is displayed when the backend starts.

## 1. Create a Program

**Endpoint:**

    POST /api/Programs

**Purpose:**

Creates a new learning program and stores it in the repository.

**Request:**

The endpoint receives the program data and creates a new program record.

**Response:**

Returns the result of the creation operation, including the program identifier needed for subsequent operations.

## 2. Get a Program

**Endpoint:**

    GET /api/Programs/{id}

**Purpose:**

Retrieves a previously created learning program using its unique identifier.

**Example:**

    GET /api/Programs/1

**Response:**

Returns the stored program structure, including its groups, steps, and associated data.

## 3. Validate a Program

**Endpoint:**

    POST /api/Programs/{id}/validate

**Purpose:**

Runs the validation process against a previously stored program.

**Example:**

    POST /api/Programs/1/validate

**Response:**

Returns the validation result, including the program validity status and any detected issues or warnings.

---

# 🛠 Technology Stack

The project uses a combination of backend, frontend, API documentation, and testing technologies.

| Technology | Purpose |
|---|---|
| C# | Backend programming language |
| ASP.NET Core Web API | REST API development |
| HTML5 | Frontend structure |
| CSS3 | Interface styling |
| JavaScript | Frontend behavior and API integration |
| Scalar | Interactive API documentation |
| xUnit | Automated unit testing |
| In-Memory Repository | Temporary program storage |
| .NET SDK | Build and execution environment |
| Git & GitHub | Version control and source management |

### Backend

**ASP.NET Core Web API**

Responsible for exposing endpoints, processing requests, executing application operations, and returning structured responses.

### Frontend

**HTML, CSS, and JavaScript**

Provides the user interface for building, creating, retrieving, and validating learning programs.

### API Documentation

**Scalar**

Provides an interactive interface for exploring and testing the backend endpoints.

### Testing

**xUnit**

Used to create automated tests for the program validation functionality.

---

# 📁 Project Structure

The repository is organized into backend and frontend components.

    program-designer/
    │
    ├── BackEnd/
    │   │
    │   └── Octo.ProgramDesigner/
    │       │
    │       ├── Controllers/
    │       │
    │       ├── Models/
    │       │
    │       ├── DTOs/
    │       │
    │       ├── Repositories/
    │       │
    │       ├── Services/
    │       │
    │       └── Program.cs
    │
    ├── FrontEnd/
    │
    │   ├── index.html
    │   ├── styles.css
    │   └── script.js
    │
    └── README.md

### Backend Responsibilities

| Directory | Responsibility |
|---|---|
| Controllers | Handle incoming API requests |
| Models | Define the application's data structures |
| DTOs | Define request and response data contracts |
| Repositories | Handle program storage and retrieval |
| Services | Implement application and validation logic |
| Program.cs | Configure and initialize the ASP.NET Core application |

### Frontend Responsibilities

| File | Responsibility |
|---|---|
| index.html | Application interface structure |
| styles.css | Visual styling and layout |
| script.js | Application interactions and API communication |

---

# 🚀 Getting Started

Follow these instructions to run the project locally.

## Prerequisites

Make sure the following tools are installed:

- .NET SDK
- Visual Studio, Visual Studio Code, or JetBrains Rider
- A modern web browser

### Verify .NET Installation

Open a terminal and execute:

    dotnet --version

If the command returns an installed SDK version, the .NET environment is ready.

---

# ▶️ Running the Application

The application consists of two independently running components:

1. Backend API.
2. Frontend interface.

Both must be running to use the complete application.

## Step 1 — Clone the Repository

    git clone https://github.com/esraahamada260/program-designer.git

Navigate to the project directory:

    cd program-designer

## Step 2 — Run the Backend

### Option A: Visual Studio

1. Open the solution in Visual Studio.
2. Set `Octo.ProgramDesigner` as the startup project.
3. Press `F5` or click Run.
4. Wait until the application starts.

### Option B: Terminal

Navigate to the backend solution directory and execute:

    dotnet restore

Build the project:

    dotnet build

Run the API:

    dotnet run --project Octo.ProgramDesigner

Once the application starts, the terminal displays the local API address.

Example:

    https://localhost:7010

**Note:** The port may be different depending on your local configuration.

## Step 3 — Explore the API Using Scalar

After starting the backend, open the following URL:

    https://localhost:<port>/scalar

Example:

    https://localhost:7010/scalar

Scalar provides an interactive API documentation interface where you can:

- Explore available endpoints.
- Inspect HTTP methods.
- Review request and response structures.
- Execute API requests.
- Examine returned data.

## Step 4 — Run the Frontend

Navigate to the `FrontEnd` directory.

Open:

    index.html

You can launch it directly in your browser or use the Live Server extension in Visual Studio Code.

For the best local development experience, using Live Server is recommended.

## Step 5 — Configure the API Connection

The frontend needs the backend API address to communicate with the server.

Configure the API Base URL in the frontend JavaScript configuration.

Example:

    https://localhost:7010

**Important:**

Use the backend base address only.

Do not append `/scalar` to the API Base URL.

The API endpoints are accessed through their actual routes.

---

# 🧪 Testing the Application

After starting both components:

Follow this workflow to test the complete application.

### 01. Open the Frontend

Launch the frontend interface in your browser.

### 02. Configure the Backend URL

Set the API Base URL to match the address displayed by the backend.

### 03. Create or Load a Program

Create a new learning program or load the available sample program.

### 04. Build the Program Structure

Add Groups and Steps to organize the learning activities.

Experiment with:

- Nested Groups.
- `InOrder` groups.
- `Choice` groups.
- Course activities.
- Session activities.
- Project activities.

### 05. Save the Program

Click:

**Create via API**

The frontend sends a request to the backend to create and store the program.

### 06. Retrieve the Program

Use the returned program ID to retrieve the saved program.

This verifies that the application can successfully store and retrieve program data.

### 07. Validate the Program

Click:

**Validate**

The frontend sends a validation request to the backend.

The validation engine analyzes the program and returns the validation result.

### 08. Review the Results

Inspect the validation response to understand whether the program is valid and whether any impossible prerequisites or reachability warnings were detected.

---

# 🧩 Data Storage

The backend currently uses an **In-Memory Repository**.

This means:

- No external database installation is required.
- No database connection string is needed.
- Programs are stored in application memory.
- Programs can be created and retrieved while the backend is running.
- Restarting the backend removes previously stored programs.

This approach simplifies local development and allows the application's core functionality to be tested without configuring a database server.

---

# 🧪 Automated Tests

The project includes an xUnit testing project for validating program behavior.

The test suite includes:

    Octo.ProgramDesigner.Tests/
    │
    └── ProgramValidationServiceTests.cs

The validation tests are designed to cover the main validation scenarios and verify the behavior of the validation service.

### Run All Tests

From the solution directory:

    dotnet test

### Using Visual Studio

1. Open the solution.
2. Navigate to Test.
3. Open Test Explorer.
4. Select Run All Tests.

Automated testing helps ensure that the validation logic behaves consistently across different program structures and dependency scenarios.

---

# 🔧 Troubleshooting

## Frontend Displays `Failed to fetch`

Check the following:

- The backend API is running.
- The configured API Base URL is correct.
- The port matches the backend's actual running address.
- The HTTPS development certificate is trusted.
- CORS is configured correctly in the backend.

## Frontend Returns `HTTP 404`

Make sure the frontend uses the correct API routes.

Correct:

    /api/Programs

Incorrect:

    /programs

API route names must match the backend endpoint configuration.

## Scalar Does Not Open

Make sure:

- The backend is running.
- You are using the correct HTTPS port.
- You have appended `/scalar` to the backend base address.

Example:

    https://localhost:7010/scalar

## Backend Does Not Start

Try restoring and rebuilding the project:

    dotnet restore
    dotnet build

Also verify that the required .NET SDK is installed.

---

# 🤖 AI-Assisted Development

AI tools were used during development as supporting assistants for:

- Discussing implementation approaches.
- Debugging and troubleshooting.
- Reviewing validation logic.
- Understanding and explaining algorithms.
- Improving project documentation.

AI-generated suggestions were reviewed, adapted, and evaluated during development rather than being treated as automatically correct solutions.

The final implementation and testing process remained part of the development workflow.

---

# 👩‍💻 Author

<div align="center">

### Esraa Hamada

**Junior Full-Stack .NET Developer**

Interested in building structured, maintainable applications and solving software engineering problems through clean logic and practical solutions.

<br/>

<a href="https://github.com/esraahamada260">
  <img src="https://img.shields.io/badge/GitHub-Follow-181717?style=for-the-badge&logo=github&logoColor=white" />
</a>

<a href="https://www.linkedin.com/in/esraa-hamada-3494b6245/">
  <img src="https://img.shields.io/badge/LinkedIn-Connect-0A66C2?style=for-the-badge&logo=linkedin&logoColor=white" />
</a>

<br/><br/>

**If you find this project interesting, consider giving it a ⭐ on GitHub!**

<br/>

<sub>Designed and developed with a focus on structured learning, logical consistency, and software engineering principles.</sub>

### PROGRAM DESIGNER

**Design • Organize • Validate**

</div>
