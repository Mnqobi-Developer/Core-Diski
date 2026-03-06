# CoreDiski Web (ASP.NET Core MVC, .NET 10)

This repository contains the starter implementation of a Football (Soccer) T-shirt selling web app using **C# + ASP.NET Core MVC** and is aligned for **.NET 10**.

## Step-by-step setup in VS Code

1. Install prerequisites:
   - .NET 10 SDK (preview or newer)
   - VS Code
   - VS Code extensions: **C# Dev Kit** and **C#**
2. Open the project folder in VS Code.
3. Restore dependencies:
   ```bash
   dotnet restore
   ```
4. Run the app:
   ```bash
   dotnet run
   ```
5. Open the local URL shown in terminal (usually `https://localhost:xxxx`).

## Current app scope (Step 1)

- MVC app bootstrap and routing (`Home` as default route)
- Home/About/Error pages
- Shirt catalog page with category filtering:
  - Classic
  - Latest
  - All-Time Favorite
- In-memory product list (no database yet)

## Next suggested steps

- Step 2: Add EF Core + SQL database persistence
- Step 3: Add cart and checkout flow
- Step 4: Add authentication/authorization and admin product management
