# Octo Program Designer Frontend

A standalone HTML/CSS/JavaScript frontend for the Program Designer .NET API.

## Run

Because the frontend calls a local HTTPS API, serve this folder through a local static server rather than opening `index.html` directly.

Examples:
- Visual Studio Code: Live Server
- Python: `python -m http.server 5500`

Then open the shown localhost URL.

## API URL

The default API base URL is:

`https://localhost:7010`

You can change it from **Configure endpoint** in the sidebar.

## Required backend endpoints

- `POST /api/Programs`
- `GET /api/Programs/{id}`
- `POST /api/Programs/{id}/validate`

## CORS

If the frontend runs on a different origin, enable CORS in the ASP.NET Core API.

Example:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .AllowAnyOrigin()
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

app.UseCors("Frontend");
```

For a production project, restrict `AllowAnyOrigin()` to the actual frontend origin.

## Notes

The frontend:
- Builds and edits a recursive program tree.
- Creates programs through the API.
- Loads an existing program by ID.
- Calls the validation endpoint.
- Displays impossible prerequisites and reachability warnings.
- Includes the Computer Science challenge scenario as a sample.
