<div align="center">
  <img src="assets/banner.png" alt="Drive Select - Car Rental Management System" width="100%" />

  # 🚗 Drive Select — Car Rental Management System (CRMS-2026)

  **A modern, enterprise-grade C# Windows Forms Car Rental Management System built with a strict 3-Tier Architecture, ADO.NET, and Microsoft SQL Server.**

  [![C#](https://img.shields.io/badge/Language-C%23-2563EB.svg?style=for-the-badge&logo=c-sharp)](https://docs.microsoft.com/en-us/dotnet/csharp/)
  [![.NET Framework](https://img.shields.io/badge/Framework-.NET%20Framework%204.7.2+-5B21B6.svg?style=for-the-badge&logo=.net)](https://dotnet.microsoft.com/)
  [![SQL Server](https://img.shields.io/badge/Database-MS%20SQL%20Server-DC2626.svg?style=for-the-badge&logo=microsoft-sql-server)](https://www.microsoft.com/en-us/sql-server/)
  [![Architecture](https://img.shields.io/badge/Architecture-3--Tier%20(UI%20%7C%20BL%20%7C%20DAL)-0D9488.svg?style=for-the-badge)](#%EF%B8%8F-system-architecture)
  [![UI Design](https://img.shields.io/badge/UI%20Design-Drive%20Select%20Slate--Blue-0F172A.svg?style=for-the-badge)](#-uiux-design-system)
</div>

---

## 📋 Overview

**Drive Select (CRMS-2026)** is an end-to-end vehicle rental management desktop solution engineered to streamline daily rental agency operations—from customer onboarding and real-time fleet availability tracking to reservation scheduling, vehicle return check-ins, maintenance logging, and financial transaction auditing.

Developed by **Mohamed Neifar**, this project transforms manual rental workflows into an automated, error-free desktop platform with strict data validation, culture-safe financial calculations, and a cohesive modern UI.

---

## 🏛️ System Architecture

The solution enforces a clean separation of concerns using a **3-Tier Architecture**, isolating user interface rendering, business rules, and parameterized SQL data access:

```mermaid
graph TD
    subgraph Presentation_Layer [Presentation Layer — WinForms UI]
        UI[frmMain / Dashboard]
        UI_Cust[Customer Management]
        UI_Veh[Fleet & Maintenance Forms]
        UI_Rent[Booking & Return Forms]
        UI_Tran[Payment Transaction Log]
    end

    subgraph Business_Logic_Layer [Business Logic Layer — BL]
        BL_Cust[clsCustomer]
        BL_Veh[clsVehicle]
        BL_Rent[clsBooking & clsReturn]
        BL_Tran[clsTransaction]
        BL_Maint[clsMaintenance]
    end

    subgraph Data_Access_Layer [Data Access Layer — DAL]
        DAL_Settings[clsDataAccessSettings]
        DAL_Cust[clsCustomerDataAccess]
        DAL_Veh[clsVehicleDataAccess]
        DAL_Rent[clsBooking & ReturnDataAccess]
        DAL_Tran[clsTransactionDataAccess]
        DAL_Maint[clsMaintenanceDataAccess]
    end

    subgraph Database_Layer [Relational Database Layer]
        DB[(SQL Server: Car_Rental)]
    end

    UI -.-> BL_Cust & BL_Veh & BL_Rent & BL_Maint & BL_Tran
    BL_Cust --> DAL_Cust
    BL_Veh --> DAL_Veh
    BL_Rent --> DAL_Rent
    BL_Maint --> DAL_Maint
    BL_Tran --> DAL_Tran

    DAL_Cust & DAL_Veh & DAL_Rent & DAL_Maint & DAL_Tran -->|Parameterized ADO.NET| DB
    DAL_Settings -.->|Connection String| DAL_Cust & DAL_Veh & DAL_Rent & DAL_Maint & DAL_Tran
```

### Layer Responsibilities
* **Presentation Layer (`CarRental`):** Custom GDI+ rendered WinForms interfaces (`Drive Select` theme) handling user interactions, live search filtering, culture-safe numeric inputs, and responsive data grids.
* **Business Logic Layer (`BusinessLayer`):** Encapsulates domain entities, manages `AddNew` / `Update` state transitions, validates vehicle availability and date overlaps, and computes rental durations, consumed mileage, penalties, and refunds.
* **Data Access Layer (`DataAccessLayer`):** Communicates with Microsoft SQL Server via parameterized **ADO.NET** (`SqlConnection`, `SqlCommand`, `SqlDataReader`) to guarantee high performance and complete protection against SQL injection.

---

## ✨ Core Features & Modules

### 👤 Customer Management
* **Complete Profiles:** Manage customer identity, contact details, driver's license numbers, and profile photos.
* **Duplicate Prevention & Instant Search:** Validates unique driver's license records and filters customers in real time.

### 🚘 Fleet (Vehicle) Management
* **Multi-Attribute Inventory:** Organize vehicles by Make, Model, Year, License Plate, Category (`Sedan`, `SUV`, `4x4`, `Luxury`, `Sports`, `Hatchback`), and Fuel Type (`Gasoline`, `Diesel`, `Electric`, `Hybrid`).
* **Real-Time Availability:** Automatically toggles `IsAvailableForRent` when a vehicle is booked, returned, or sent to maintenance.

### 📅 Smart Rental Bookings (`New Reservation`)
* **Overlap & Availability Guard:** Displays only available vehicles and prevents double-booking across conflicting date ranges.
* **Automated Cost Estimation:** Dynamically computes rental duration (days) and estimated total cost (`RentalDays × PricePerDay`) using culture-independent `decimal` precision.
* **Pickup & Drop-off Tracking:** Logs pickup/drop-off locations and initial vehicle inspection notes (`InitialCheckNotes`).

### ↩️ Vehicle Returns & Check-In
* **Odometer & Mileage Calculation:** Computes `ConsumedMileage` upon vehicle return and automatically updates the vehicle's master odometer in SQL Server.
* **Dynamic Billing & Refunds:** Recalculates actual rental days, applies additional charges (late fees or damage penalties), and determines remaining balances or customer refunds.
* **Instant Fleet Re-Integration:** Marks the vehicle as `Available` immediately upon return completion.

### 💳 Payment Transaction Archive
* **Automated Return-Linked Ledger:** Generates verified financial transaction records upon return completion, logging `BookingID`, `ReturnID`, `PaymentMethod` (Cash, Credit Card, Bank Transfer), `ActualAmount`, `RemainingAmount`, `RefundAmount`, and audit timestamps.

### 🛠️ Maintenance Pipeline & History
* **Maintenance Tickets & Fleet Lock:** Logging a vehicle for maintenance automatically locks its rental availability until repairs are completed.
* **Historical Archiving:** Completed repairs are archived into `VehicleMaintenanceHistory` for full lifecycle cost tracking.

---

## 🎨 UI/UX Design System

The desktop interface features a unified **Drive Select** visual language:
* **Color Palette:** Deep Slate Navy (`#0F172A`), Electric Royal Blue (`#2563EB`), Clean Light Canvas (`#F8FAFC`), and semantic status indicators.
* **Custom GDI+ Rendering:** Linear gradient header banners with anti-aliased vector accents and custom-styled `DataGridView` controls with alternating row highlights.
* **Culture-Safe Financial Handling:** Internal `decimal` and `Int32` backing fields eliminate locale formatting conflicts (such as French thousand-separator spaces) across all billing and mileage workflows.

---

## 🗄️ Database Schema

The SQL Server database (`Car_Rental`) is structured around normalized tables and views:
* **Core Entities:** `Customer`, `Vehicles`, `RentalBooking`, `VehicleReturns`, `RentalTransaction`
* **Fleet Maintenance:** `VehicleMaintenance`, `VehicleMaintenanceHistory`
* **Lookup & Auth Tables:** `Users`, `Makes`, `Models`, `Car_Details`, `VehicleCategories`, `FuelTypes`
* **Reporting Views:** `vw_ActiveBookings`

> **Tip:** Place your exported SQL setup scripts in `Database/schema.sql` and `Database/seed-data.sql`, and save your portfolio showcase banner image at `assets/banner.png`.

---

## 🚀 Getting Started

### Prerequisites
* **Visual Studio 2022** or **JetBrains Rider** with **.NET Framework 4.7.2 / 4.8** SDK
* **Microsoft SQL Server** (Express or Developer Edition)
* **SQL Server Management Studio (SSMS)**

### Installation Steps

1. **Clone the Repository**
   ```bash
   git clone https://github.com/Mohamed-Neifar/DriveSelect-Car-Rental-Management-System.git
   cd DriveSelect-Car-Rental-Management-System
   ```

2. **Deploy the Database**
   * Open **SSMS** and connect to your local SQL Server instance.
   * Execute `Database/schema.sql` to create the `Car_Rental` database, tables, constraints, and views.
   * Execute `Database/seed-data.sql` to populate sample vehicles, customers, and lookup records.

3. **Configure the Connection String**
   * Open `DataAccessLayer/clsDataAccessSettings.cs` and update the `ConnectionString` to match your SQL Server instance:
   ```csharp
   public static string ConnectionString = "Server=localhost;Database=Car_Rental;Integrated Security=True;TrustServerCertificate=True;";
   ```

4. **Build & Run**
   * Open `CarRental.sln` in Visual Studio or JetBrains Rider.
   * Set `CarRental` as the **Startup Project** and press `F5` (or `Shift + F10` in Rider).

---

## 🔑 Default Login Credentials

| Role | Username | Password |
| :--- | :--- | :--- |
| **Administrator** | `admin2` | `1234` |

---

## 👨‍💻 Author

**Mohamed Neifar**
* GitHub: [@Mohamed-Neifar](https://github.com/Mohamed-Neifar)
* Project Code: `CRMS-2026` — *Drive Select Car Rental Management System*
