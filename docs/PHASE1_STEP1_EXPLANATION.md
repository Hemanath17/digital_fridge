# Phase 1, Step 1.1 - .NET 8 Web App Skeleton Explanation

## 📁 Project Folder Structure

```
Smart chef_shopper_agent/
│
├── .gitignore                          # Git ignore rules
├── README.md                           # Project documentation
├── SmartChefShopper.sln                # Visual Studio solution file
│
├── src/                                # Source code directory
│   └── SmartChefShopper.Api/          # Main Web API project
│       ├── Controllers/                # API Controllers (not minimal APIs)
│       │   ├── BaseController.cs      # Base controller with common functionality
│       │   └── HealthController.cs    # Health check endpoint
│       │
│       ├── Properties/                 # Project properties
│       │   └── launchSettings.json    # Launch profiles (HTTP/HTTPS ports)
│       │
│       ├── wwwroot/                    # Static frontend files (served automatically)
│       │   ├── index.html             # Main HTML page
│       │   ├── styles.css             # CSS styling
│       │   └── app.js                 # Frontend JavaScript
│       │
│       ├── appsettings.json           # Production configuration
│       ├── appsettings.Development.json # Development configuration
│       ├── Program.cs                 # Application entry point & configuration
│       └── SmartChefShopper.Api.csproj # Project file with NuGet packages
│
├── database/                           # SQL scripts and migrations
├── docs/                               # Documentation files
└── tests/                              # Unit and integration tests (future)
```

---

## 🔍 Detailed Step-by-Step Explanation

### **Step 1: Solution and Project Structure**

#### **SmartChefShopper.sln**
- **Purpose**: Visual Studio solution file that organizes the project
- **Contains**: Reference to the main API project
- **Why**: Allows managing multiple projects in one solution (useful when adding test projects later)

#### **SmartChefShopper.Api.csproj**
- **Purpose**: Defines the .NET 8 Web API project
- **Key Elements**:
  - `TargetFramework`: `net8.0` - Uses .NET 8
  - **NuGet Packages**:
    - `Dapper` (v2.1.35) - Lightweight ORM for database operations
    - `Microsoft.Data.SqlClient` (v5.1.5) - SQL Server database driver
    - `Swashbuckle.AspNetCore` (v6.5.0) - Swagger/OpenAPI documentation
- **Why**: These packages are essential for Phase 1 (Dapper for DB, SqlClient for MSSQL, Swagger for API testing)

---

### **Step 2: Application Configuration**

#### **Program.cs** - The Heart of the Application
This file configures the entire application pipeline:

**Key Components:**

1. **`builder.Services.AddControllers()`**
   - Enables API Controllers (not minimal APIs)
   - Allows using `[ApiController]` and `[Route]` attributes

2. **`builder.Services.AddEndpointsApiExplorer()` & `builder.Services.AddSwaggerGen()`**
   - Enables Swagger/OpenAPI documentation
   - Creates interactive API testing UI at `/swagger`

3. **`builder.Services.AddCors()`**
   - Configures Cross-Origin Resource Sharing
   - Allows frontend (served from same origin) to call API endpoints
   - Policy allows requests from localhost:5000 and localhost:5001

4. **`app.UseStaticFiles()`**
   - **CRITICAL**: Enables serving static files from `wwwroot/` folder
   - Automatically serves `index.html`, `styles.css`, `app.js` when requested
   - No need for separate frontend server

5. **`app.MapControllers()`**
   - Maps all controllers with `[ApiController]` attribute
   - Routes follow `[Route("api/[controller]")]` pattern

6. **`app.MapFallbackToFile("index.html")`**
   - Serves `index.html` for any route not matching API endpoints
   - Enables client-side routing (if needed later)

**Request Pipeline Order:**
```
Request → Swagger (if /swagger) → Static Files → CORS → Controllers → Fallback to index.html
```

---

### **Step 3: Configuration Files**

#### **appsettings.json** (Production)
- **ConnectionStrings**: SQL Server connection string
  - Default uses LocalDB: `(localdb)\mssqllocaldb`
  - Database name: `SmartChefShopperDb`
  - `TrustServerCertificate=true` - Required for local development
- **Logging**: Log level configuration
- **AllowedHosts**: Security setting for production

#### **appsettings.Development.json** (Development Override)
- Overrides production settings when `ASPNETCORE_ENVIRONMENT=Development`
- More verbose logging for debugging

#### **Properties/launchSettings.json**
- Defines how the application runs:
  - **HTTP Profile**: Runs on `http://localhost:5000`
  - **HTTPS Profile**: Runs on `https://localhost:5001` (default)
  - **launchUrl**: Opens Swagger UI automatically
  - **Environment**: Sets to Development mode

---

### **Step 4: Controllers Structure**

#### **BaseController.cs**
- Abstract base class for all controllers
- Provides common functionality:
  - `[ApiController]` attribute - Enables API-specific features
  - `[Route("api/[controller]")]` - Base route pattern
  - Example: `InventoryController` → `/api/inventory`

#### **HealthController.cs**
- Simple endpoint to verify API is running
- **Endpoint**: `GET /api/health`
- **Returns**: JSON with status, timestamp, service name
- **Purpose**: Quick health check, useful for monitoring

**Why Controllers (not Minimal APIs)?**
- Better organization for complex applications
- Easier to add filters, attributes, and middleware
- More maintainable as project grows
- Better Swagger documentation support

---

### **Step 5: Frontend Files (wwwroot/)**

#### **index.html** - Digital Fridge Dashboard
- **Structure**:
  - Header with title
  - Expiring Items section (main feature)
  - Full Inventory section
  - Footer
- **Key Elements**:
  - Filter dropdown (3, 7, 14, 30 days)
  - Refresh button
  - Table for displaying expiring items
  - Loading and error message placeholders

#### **styles.css** - Modern Styling
- **Design System**:
  - CSS variables for colors (easy to theme)
  - Responsive design (mobile-friendly)
  - Card-based layout
  - Color-coded expiry warnings:
    - Red: Expiring today
    - Yellow: Expiring soon (≤3 days)
- **Features**:
  - Clean, modern UI
  - Hover effects
  - Responsive tables

#### **app.js** - Frontend Logic
- **Key Functions**:
  - `loadExpiringItems(days)` - Fetches expiring items from API
  - `loadAllInventory()` - Fetches all inventory items
  - `displayExpiringItems(items)` - Renders items in table
  - Utility functions for date formatting, HTML escaping
- **API Integration**:
  - Uses Fetch API to call backend endpoints
  - Error handling and loading states
  - Dynamic table population

**How Static Files Work:**
- Files in `wwwroot/` are served automatically
- `index.html` is accessible at root URL (`/`)
- `styles.css` is accessible at `/styles.css`
- `app.js` is accessible at `/app.js`
- No additional configuration needed!

---

### **Step 6: Git Configuration**

#### **.gitignore**
- Excludes build artifacts (`bin/`, `obj/`)
- Excludes user secrets (`secrets.json`)
- Excludes IDE files (`.vs/`, `.idea/`)
- Excludes OS files (`.DS_Store`)

---

## ✅ What's Complete

1. ✅ .NET 8 Web API project structure
2. ✅ API Controllers setup (not minimal APIs)
3. ✅ Static files configuration (`wwwroot/`)
4. ✅ Swagger/OpenAPI enabled
5. ✅ CORS configured for frontend
6. ✅ Basic frontend skeleton (HTML, CSS, JS)
7. ✅ Health check endpoint
8. ✅ Proper folder organization

---

## 🚀 How to Run

1. **Restore NuGet packages:**
   ```bash
   dotnet restore
   ```

2. **Build the project:**
   ```bash
   dotnet build
   ```

3. **Run the application:**
   ```bash
   dotnet run --project src/SmartChefShopper.Api
   ```

4. **Access the application:**
   - **Swagger UI**: `https://localhost:5001/swagger`
   - **Frontend Dashboard**: `https://localhost:5001/`
   - **Health Check**: `https://localhost:5001/api/health`

---

## 📝 Next Steps (Phase 1, Step 1.2)

The next step will be:
- Creating the database schema (Inventory, Recipes, RecipeIngredients tables)
- Setting up SQL Server connection
- Creating database initialization scripts

---

## 🔑 Key Concepts Explained

### **Why wwwroot?**
- ASP.NET Core convention for static files
- Automatically served without routing configuration
- Perfect for simple frontend applications

### **Why Controllers over Minimal APIs?**
- Better organization and maintainability
- Easier to add middleware and filters
- Better Swagger integration
- More suitable for complex applications

### **Why Dapper?**
- Lightweight and fast
- No Entity Framework overhead
- Full control over SQL queries
- Perfect for performance-critical applications

### **Request Pipeline Flow:**
```
HTTP Request
    ↓
Swagger Middleware (if /swagger)
    ↓
Static Files Middleware (if file exists in wwwroot)
    ↓
CORS Middleware
    ↓
Routing Middleware
    ↓
Controller Action
    ↓
Response
```

---

This completes **Phase 1, Step 1.1** - Your .NET 8 Web App skeleton is ready! 🎉

