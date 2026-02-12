# 📁 Smart Chef & Shopper - Folder Structure

## Complete Project Structure

```
Smart chef_shopper_agent/
│
├── 📄 .gitignore                          # Git ignore rules (build artifacts, secrets)
├── 📄 README.md                           # Project overview and documentation
├── 📄 SmartChefShopper.sln                # Visual Studio solution file
│
├── 📁 src/                                # Source code directory
│   └── 📁 SmartChefShopper.Api/          # Main Web API project (.NET 8)
│       │
│       ├── 📁 Controllers/                # API Controllers (not minimal APIs)
│       │   ├── 📄 BaseController.cs       # Base controller with [ApiController] and [Route]
│       │   └── 📄 HealthController.cs     # Health check endpoint (GET /api/health)
│       │
│       ├── 📁 Data/                       # [FUTURE] Database access layer
│       │   ├── 📁 Repositories/          # [FUTURE] Dapper repositories
│       │   └── 📁 Models/                # [FUTURE] Data models
│       │
│       ├── 📁 Services/                   # [FUTURE] Business logic services
│       │
│       ├── 📁 DTOs/                       # [FUTURE] Data Transfer Objects
│       │
│       ├── 📁 Properties/                 # Project properties
│       │   └── 📄 launchSettings.json    # Launch profiles (ports, environment)
│       │
│       ├── 📁 wwwroot/                    # Static frontend files (served automatically)
│       │   ├── 📄 index.html             # Main HTML page (Digital Fridge Dashboard)
│       │   ├── 📄 styles.css             # CSS styling (modern, responsive)
│       │   └── 📄 app.js                 # Frontend JavaScript (API calls, UI logic)
│       │
│       ├── 📄 Program.cs                  # Application entry point & configuration
│       │                                 # - Controllers setup
│       │                                 # - Swagger configuration
│       │                                 # - Static files middleware
│       │                                 # - CORS configuration
│       │
│       ├── 📄 appsettings.json           # Production configuration
│       │                                 # - Connection strings
│       │                                 # - Logging settings
│       │
│       ├── 📄 appsettings.Development.json # Development overrides
│       │
│       ├── 📄 SmartChefShopper.Api.csproj # Project file
│       │                                 # - .NET 8 target framework
│       │                                 # - NuGet packages (Dapper, SqlClient, Swagger)
│       │
│       └── 📄 .gitignore                  # Project-specific git ignore
│
├── 📁 database/                           # SQL scripts and migrations
│   └── 📄 .gitkeep                        # Placeholder (SQL scripts coming in Step 1.2)
│
├── 📁 docs/                               # Documentation files
│   ├── 📄 PHASE1_STEP1_EXPLANATION.md    # Detailed explanation of Step 1.1
│   └── 📄 FOLDER_STRUCTURE.md            # This file
│
└── 📁 tests/                              # Unit and integration tests (future)
    └── 📄 .gitkeep                        # Placeholder
```

---

## 📋 Folder Purpose Breakdown

### **Root Level**
- **`.gitignore`**: Prevents committing build artifacts, secrets, IDE files
- **`README.md`**: Project documentation for developers
- **`SmartChefShopper.sln`**: Visual Studio solution file (manages projects)

### **`src/` Directory**
Contains all source code. Separated from tests, docs, and database scripts for clarity.

### **`src/SmartChefShopper.Api/` - Main Project**

#### **`Controllers/`**
- **Purpose**: API endpoints using Controller pattern (not minimal APIs)
- **Current**: BaseController, HealthController
- **Future**: InventoryController, RecipesController, GapAnalysisController

#### **`Data/`** (Future - Phase 1, Step 1.3)
- **Purpose**: Database access layer
- **Will contain**:
  - `Repositories/` - Dapper repository implementations
  - `Models/` - Data models matching database tables

#### **`Services/`** (Future - Phase 2)
- **Purpose**: Business logic services
- **Will contain**: GapAnalysisService, GeminiService

#### **`DTOs/`** (Future - Phase 1, Step 1.5)
- **Purpose**: Data Transfer Objects for API responses
- **Will contain**: InventoryItemDto, RecipeDto, ShoppingListDto

#### **`wwwroot/`**
- **Purpose**: Static frontend files served automatically by ASP.NET Core
- **Files**:
  - `index.html` - Main dashboard page
  - `styles.css` - Styling
  - `app.js` - Frontend logic
- **Access**: Files are accessible at root URL (e.g., `/index.html`, `/styles.css`)

#### **`Properties/`**
- **Purpose**: Project configuration files
- **`launchSettings.json`**: Defines how application runs (ports, environment, launch URL)

#### **Configuration Files**
- **`Program.cs`**: Application startup and middleware configuration
- **`appsettings.json`**: Production settings (connection strings, logging)
- **`appsettings.Development.json`**: Development overrides

### **`database/` Directory**
- **Purpose**: SQL scripts, migrations, and database schema files
- **Future**: Will contain table creation scripts, seed data, migrations

### **`docs/` Directory**
- **Purpose**: Project documentation
- **Contains**: Step-by-step explanations, architecture docs, API documentation

### **`tests/` Directory**
- **Purpose**: Unit and integration tests (future)
- **Future**: Will contain test projects for API, services, repositories

---

## 🔑 Key Architectural Decisions

### **Why This Structure?**

1. **Separation of Concerns**
   - Controllers handle HTTP requests
   - Repositories handle database access
   - Services handle business logic
   - DTOs handle data transfer

2. **Scalability**
   - Easy to add new features
   - Clear where new code belongs
   - Supports future test projects

3. **.NET Conventions**
   - Follows ASP.NET Core best practices
   - Uses standard folder names
   - Compatible with Visual Studio tooling

4. **Developer Experience**
   - Clear organization
   - Easy to navigate
   - Self-documenting structure

---

## 📊 File Count Summary

**Current Phase 1, Step 1.1:**
- ✅ 1 Solution file
- ✅ 1 Project file (.csproj)
- ✅ 2 Controllers
- ✅ 3 Frontend files (HTML, CSS, JS)
- ✅ 3 Configuration files (Program.cs, appsettings.json x2)
- ✅ 1 Launch settings file
- ✅ 2 Documentation files
- ✅ 2 Git ignore files

**Total: 15 files created**

---

## 🚀 Next Steps

After Step 1.1, the structure will expand:

**Step 1.2**: Add SQL scripts to `database/` folder
**Step 1.3**: Add `Data/Repositories/` and `Data/Models/` folders
**Step 1.4**: Add more controllers to `Controllers/` folder
**Step 1.5**: Add DTOs to `DTOs/` folder
**Step 1.6**: Enhance `wwwroot/` files with more features

---

This structure follows .NET best practices and provides a solid foundation for the Smart Chef & Shopper application! 🎯

