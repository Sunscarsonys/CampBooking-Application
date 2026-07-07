# CampNest - Premium Camp & Lodging Booking Platform

**Live Running Application:** [https://campbooking.sunscar.dev/](https://campbooking.sunscar.dev/)

Welcome to **CampNest**, a modern, full-stack, and high-performance campsite reservation system. This project is built using a decoupled client-server architecture, combining a **React 19 & Vite** frontend with an **ASP.NET Core 8 Web API** backend backed by **PostgreSQL**.

> [!TIP]
> **Documentation Quick Links:**
> *   **[API Documentation (API.md)](file:///c:/Users/sansk/Desktop/Project/API.md)**: Detailed JSON payloads, request/response models, authorization rules, and endpoints reference.
> *   **[Database Schema (ERD.md)](file:///c:/Users/sansk/Desktop/Project/ERD.md)**: View the mapping of the generated EF Core migrations database tables.

---

## Project Insights & Business Logic

CampNest is designed to solve real-world campsite logistics. Unlike typical hotel bookings, campsite booking has distinct operational rules around outdoor capacity, safety policies, dynamic pricing, and promo eligibility:

1.  **Double-Booking & Overlap Prevention**:
    *   The core scheduling engine runs query verification before confirming any booking. It ensures that a specific campsite ID cannot be reserved by more than one camper for overlapping check-in/check-out dates.
2.  **Dynamic Nightly Rates & Weekend Surcharges**:
    *   Stays that cross into weekends (Friday, Saturday, or Sunday nights) are subject to a **20% surcharge** on top of the default base price per night. The system calculates these surcharges day-by-day.
3.  **Stay-Threshold Coupon System**:
    *   CampNest supports custom promo codes like `CAMP20` and `SUMMER50`. To prevent coupon abuse, each coupon is linked to a `MinimumStayNights` threshold. The checkout pipeline automatically rejects discount requests if the reservation length doesn't meet the coupon's minimum stay requirement.
4.  **Secure Future-Only Cancellations**:
    *   Stays can only be cancelled *before* the check-in date arrives. Past or currently active bookings cannot be cancelled by the user, protecting camp operators from late-notice cancellations.
5.  **Interactive Rating & Reputation Loops**:
    *   Users can leave star ratings (1-5 scale) and textual reviews for camps they have stayed at. The backend calculates `AverageRating` and `RatingCount` dynamically, which is updated instantly and displayed on the explorer dashboard.

---

## Core Working Flows (How it Works)

### 1. The Camper Check-In & Search Flow
```mermaid
sequenceDiagram
    participant Camper as Camper Client
    participant API as CampNest Web API
    participant DB as PostgreSQL DB
    
    Camper->>API: GET /api/Camps?checkIn=DATE&checkOut=DATE&capacity=NUM
    API->>DB: Query campsites not having booking overlaps in date range
    DB-->>API: Return available campsites list
    API-->>Camper: Return available camps with average star reviews
```

### 2. The Reservation & Discount Flow
*   **Step 1**: The camper chooses an available camp and proceeds to checkout.
*   **Step 2**: The client inputs billing address and contact phone number.
*   **Step 3**: Optional promo code is input. The API verifies the code exists, is active, and matches the length of stay requirement.
*   **Step 4**: The system calculates the base fee, applies a 20% premium surcharge for any weekend night (Friday-Sunday), deducts the coupon value, and returns a verified final amount.
*   **Step 5**: An 8-character unique alphanumeric booking reference code (e.g. `UPCOMING`) is generated and returned to confirm the booking.

### 3. Review & Feedback Loop
*   Stays are checked against current date parameters. Once a checkout date has passed, the booking status allows feedback.
*   The camper submits a rating (1-5 stars) and a textual review.
*   The backend database registers the review, updates the campsite's statistics, and displays it for subsequent prospective visitors.

### 4. Admin Management Flow
*   Admins authenticate using role-secured credentials.
*   The admin panel unlocks a management dashboard where new camps can be added, current listings deleted, pricing rates updated, and platform-wide bookings reviewed.

---

## Project Structure Directory Map

```text
Project/
├── Client/                             # Frontend React 19 Client
│   ├── src/
│   │   ├── api/
│   │   │   └── client.js               # Custom fetch client calling the backend REST API
│   │   ├── components/
│   │   │   ├── CampStayCard.jsx        # Component rendering individual campsite stay card
│   │   │   ├── MainNav.jsx             # Top site navigation bar component
│   │   │   ├── PageNavigator.jsx       # Custom layout search pagination buttons
│   │   │   ├── ProtectedRoute.jsx      # Route-guard checking authentication status
│   │   │   ├── RatingStars.jsx         # Interactive star display builder component
│   │   │   └── StaySearchPanel.jsx     # Landing page stay search inputs panel
│   │   ├── pages/
│   │   │   ├── AdminCampsPage.jsx      # Admin camp listing editor dashboard screen
│   │   │   ├── AuthPage.jsx            # Sign-in and Sign-up unified form screen
│   │   │   ├── BookingPage.jsx         # Date, details and coupon entry checkout screen
│   │   │   ├── ConfirmationPage.jsx    # Successful booking receipt overview screen
│   │   │   ├── DashboardPage.jsx       # Explorer campsite listings search hub screen
│   │   │   └── ManageBookingPage.jsx   # Upcoming and history bookings management screen
│   │   ├── store/
│   │   │   ├── authSlice.js            # Redux authentication slice for JWT tokens
│   │   │   └── store.js                # Core Redux Toolkit store configurations
│   │   ├── utils/
│   │   │   └── date.js                 # Javascript date helpers for stay logic
│   │   ├── App.jsx                     # Core application router maps
│   │   ├── main.jsx                    # React bootstrapping logic
│   │   └── styles.css                  # Custom Vanilla HSL design styling sheet
│   ├── .env                            # Client environment variables (API Base URL)
│   ├── package.json                    # npm dependencies and dev scripts
│   └── vite.config.js                  # Vite bundler configurations
│
└── Server/                             # Backend ASP.NET Core 8 Clean Architecture Server
    ├── CampBooking.Domain/             # Core business abstractions (no dependencies)
    │   ├── Common/
    │   │   └── BaseEntity.cs           # Core base model with ID, CreatedAt, UpdatedAt
    │   ├── Entities/
    │   │   ├── ApplicationUser.cs      # User entity extending AspNet Identity
    │   │   ├── Booking.cs              # Reservation details and checkout fields
    │   │   ├── Camp.cs                 # Campsite information, capacity, and prices
    │   │   ├── Coupon.cs               # Discount vouchers and duration conditions
    │   │   └── Rating.cs               # Customer ratings and comments left for stays
    │   └── Enums/
    │       └── BookingStatus.cs        # Booking status enumerations (Confirmed/Cancelled)
    │
    ├── CampBooking.Application/        # Use cases, DTO definitions, and mapping rules
    │   ├── Common/
    │   │   ├── Exceptions/             # Standardized bad requests and not found errors
    │   │   ├── Mappings/               # AutoMapper mapping profile configurations
    │   │   └── JwtSettings.cs          # Token parameters settings mapper configuration
    │   ├── Features/
    │   │   ├── Authentication/         # Sign-in and registration models and interfaces
    │   │   ├── Bookings/               # Booking queries and creation models and interfaces
    │   │   ├── Camps/                  # Campsite query models and interfaces
    │   │   └── Ratings/                # Stars scoring models and interfaces
    │   └── Interfaces/
    │       └── IRepository.cs          # Generic database repository interface definition
    │
    ├── CampBooking.Infrastructure/     # Persistence repository implementations & identity
    │   ├── Data/
    │   │   ├── ApplicationDbContext.cs # EF Core DB context configuration
    │   │   └── DbInitializer.cs        # Baseline database tables seed initializer
    │   ├── DependencyInjection/
    │   │   └── ServiceCollectionExtensions.cs # Middleware extensions loading infrastructure
    │   ├── Identity/
    │   │   └── AuthService.cs          # User registration and token issuer implementations
    │   ├── Migrations/                 # EF Core generated database schema files
    │   ├── Repositories/
    │   │   ├── BookingRepository.cs    # Custom database reservation queries
    │   │   ├── CampRepository.cs       # Custom database campsite queries
    │   │   ├── CouponRepository.cs     # Custom database discount queries
    │   │   ├── RatingRepository.cs     # Custom database reviews queries
    │   │   └── Repository.cs           # Generic DB queries repository implementation
    │   └── Services/
    │       ├── BookingService.cs       # Stays pricing, surcharges, and date limits logic
    │       ├── CampService.cs          # Camps database updates and details logic
    │       └── RatingService.cs        # Reviews insertions and average calculations logic
    │
    └── CampBooking.API/                # API Presentation controller entry endpoints
        ├── Controllers/
        │   ├── AuthController.cs       # Authentication API endpoints handler
        │   ├── BookingsController.cs   # Stays and cancellations API endpoints handler
        │   ├── CampsController.cs      # Campsites CRUD and listings API endpoints handler
        │   ├── CouponsController.cs    # Discounts query API endpoints handler
        │   └── RatingsController.cs    # Stars reviews query API endpoints handler
        ├── Extensions/
        │   └── AuthenticationExtensions.cs # Identity and token validation setup extensions
        ├── Middleware/
        │   └── ExceptionHandlingMiddleware.cs # Global endpoint errors handler
        ├── Program.cs                  # Web application builder and pipeline starter
        └── appsettings.json            # Database connections and JWT tokens keys
```


---

## Core Features

### For Campers (Users)
1.  **Campsite Explorer Dashboard**: Browse available destinations (e.g. Redwoods, Lake Tahoe, Yosemite).
2.  **Stay Search Filter**: Query active inventory based on check-in/check-out dates and guest headcounts.
3.  **Booking Management & Promo Codes**:
    *   Create, view, and detail reservations.
    *   Apply coupons (`CAMP20`, `SUMMER50`) which dynamically apply discounts if stay criteria (minimum nights) are satisfied.
4.  **Cancellation Policy**: Built-in rules restricting/allowing cancellations inside the client dashboard.
5.  **Reviews & Star Ratings**: Submit visual ratings and reviews for completed stays.

### For Administrators
1.  **Inventory Management**: Full CRUD panel to add, edit, or remove campsites and prices.
2.  **Overview Tools**: View all booking requests in the system.
3.  **Discount Management**: Introduce new promo codes with criteria.



---

## Complete Setup & Configuration

### Prerequisites
Ensure the following development environments are installed on your local machine:
*   [Node.js (v18.0.0 or higher)](https://nodejs.org/)
*   [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
*   [PostgreSQL Database instance](https://www.postgresql.org/) (or use the preconfigured Supabase PostgreSQL cloud instance in `appsettings.json`).

---

### 1. Backend Server Setup

#### Step A: Configure appsettings.json
Open [Server/CampBooking.API/appsettings.json](file:///c:/Users/sansk/Desktop/Project/Server/CampBooking.API/appsettings.json) and ensure your credentials are correct.

> [!NOTE]
> The backend comes pre-configured with a live **Supabase PostgreSQL instance**. If you wish to use local PostgreSQL, update the connection string to:
> `Host=localhost;Port=5432;Database=campnest_db;Username=YOUR_USERNAME;Password=YOUR_PASSWORD`

```json
{
  "ConnectionStrings": {
    "DefaultConnection": ""
  },
  "Jwt": {
    "Secret": "REPLACE_WITH_A_STRONG_KEY",
    "Issuer": "CampBookingAPI",
    "Audience": "CampBookingClient",
    "ExpiryMinutes": 60
  }
}
```

#### Step B: Migrating & Initializing Database
The project automatically runs migration applications and baseline seeding at startup in [Program.cs](file:///c:/Users/sansk/Desktop/Project/Server/CampBooking.API/Program.cs#L61-L65):
```csharp
using (var scope = app.Services.CreateScope())
{
    await CampBooking.Infrastructure.Data.DbInitializer.SeedAsync(scope.ServiceProvider);
}
```
Hence, you **do not** need to manually execute migrations on your command line! Setting up connection parameters and launching the program will auto-populate the database.

#### Step C: Running the Backend
Navigate to the server directory and run the application:
```powershell
cd Server/CampBooking.API
dotnet run
```
*   **Local URL**: `http://localhost:5227` or `https://localhost:7198`
*   **Swagger API Sandbox**: `http://localhost:5227/swagger` or `https://localhost:7198/swagger`

---

### 2. Frontend Client Setup

#### Step A: Configure Environment Variables
Open [Client/.env](file:///c:/Users/sansk/Desktop/Project/Client/.env). You can switch between the live Azure-deployed API URL or your local backend API endpoint:

```env
# Local Development API Endpoint
VITE_API_BASE_URL=http://localhost:5227/api

# Production Live API Endpoint (Default)
# VITE_API_BASE_URL=https://campbooking-sunscar-guh9cddtagdbczh3.centralindia-01.azurewebsites.net/api
```

#### Step B: Install dependencies & Run
Open a terminal in the `Client` directory and run:
```powershell
cd Client
npm install
npm run dev
```
*   **Local UI URL**: `http://localhost:5173`

---

## Pre-seeded Credentials (Demo Accounts)

You can use the following default accounts populated by the [DbInitializer](file:///c:/Users/sansk/Desktop/Project/Server/CampBooking.Infrastructure/Data/DbInitializer.cs) script:

### Regular Customer Account
*   **Email**: `user@campbooking.com`
*   **Password**: `User@123`
*   *Pre-seeded Data*:
    *   Has an upcoming booking (Reference Code: `UPCOMING`)
    *   Has a completed stay history (Reference Code: `HISTORY1`)

### Administrator Account
*   **Email**: `admin@campbooking.com`
*   **Password**: `Admin@123`
*   *Privileges*: Access to the camp CRUD editor on the UI dashboard.

### Pre-seeded Coupons
Apply these checkout coupon codes for extra savings:
*   `CAMP20`: Gives **$20.00** discount (Minimum stay requirement: **2 nights**).
*   `SUMMER50`: Gives **$50.00** discount (Minimum stay requirement: **3 nights**).

---

## REST API Endpoints Reference

| Controller | HTTP Verb | Route | Auth Role | Description |
| :--- | :--- | :--- | :--- | :--- |
| **Auth** | POST | `/api/Auth/register` | Open | Create a user account |
| | POST | `/api/Auth/login` | Open | Authenticate user & receive JWT token |
| **Camps** | GET | `/api/Camps` | Open | Search/list campsites with query filters |
| | GET | `/api/Camps/{id}` | Open | Retrieve camp by unique ID |
| | GET | `/api/Camps/admin` | Admin | Get list of camps with inventory metrics |
| | POST | `/api/Camps` | Admin | Insert new camp to database |
| | PUT | `/api/Camps/{id}` | Admin | Edit specific camp parameters |
| | DELETE | `/api/Camps/{id}` | Admin | Remove camp from database |
| **Bookings** | POST | `/api/Bookings` | Authenticated | Request/create a campsite booking |
| | GET | `/api/Bookings/{ref}` | Open | Get details of a booking using reference |
| | PUT | `/api/Bookings/{ref}/cancel`| Open | Cancel booking |
| | GET | `/api/Bookings/user` | Authenticated | Retrieve bookings made by logged-in user |
| | GET | `/api/Bookings` | Admin | Review all platform bookings |
| **Coupons** | GET | `/api/Coupons/validate/{code}`| Open | Check if coupon code is valid & get info |
| | GET | `/api/Coupons` | Admin | List all active/inactive coupons |
| | POST | `/api/Coupons` | Admin | Register new coupon codes |
| **Ratings** | GET | `/api/Ratings/camp/{id}`| Open | Fetch customer reviews of a campsite |
| | GET | `/api/Ratings/user` | Authenticated | List all reviews submitted by active user |
| | POST | `/api/Ratings` | Authenticated | Review/rate a completed campsite stay |

---

## Developed By
*   **Sanskar Soni**
*   **Portfolio**: [sunscar.dev](https://sunscar.dev)
*   **GitHub**: [@sunscarsonys](https://github.com/sunscarsonys)
