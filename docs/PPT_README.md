# ዉለታ Restaurant Order Management System (RMS) — Presentation Outline (PPT)

---

## Slide 1: Title
- **Project:** ዉለታ Restaurant Order Management System (RMS)
- **Course:** Event-Driven Programming
- **Department:** Software Engineering — Debre Berhan University
- **Group:** Group 5
  - Samuel Abera (`DBU1601589`)
  - Kalkidan Behailu (`DBU1601272`)
  - Lidiya Abebaw (`DBU1601308`)

---

## Slide 2: Introduction
- **The Problem:**
  - Traditional restaurants rely on paper tickets and verbal communication.
  - This causes lost orders, wrong bills, slow kitchen updates, and no sales tracking.
- **Our Solution:**
  - A fast, simple, role-based **Restaurant Order Management System (RMS)** that connects waiters, kitchen progress, and managers in one place.

---

## Slide 3: About the Project
- **What is RMS?**
  - A desktop application built with **C# Windows Forms (.NET 10.0)** connected to an **ASP.NET Core Web API** and **SQL Server**.
- **Project Evolution:**
  - **Phase 1:** Standalone WinForms app with local JSON storage (`orders.json`, `menu.json`, `staff.json`).
  - **Phase 2 (Current):** Client-server architecture using **REST API + Entity Framework Core + SQL Server (`RMSDB`)**.

---

## Slide 4: System Architecture (Phase 2)
```text
WinForms Desktop (RMS.Desktop)
        │  HTTP / JSON (ApiClient)
        ▼
ASP.NET Core Web API (RMS.Api)
        │  EF Core (AppDbContext)
        ▼
Data Layer (RMS.Data)
        │
        ▼
SQL Server Database (RMSDB)
```
- **`RMS.Desktop`:** UI screens, user input, and API client calls (`async/await`).
- **`RMS.Api`:** REST endpoints, validation, and business rules.
- **`RMS.Data`:** Database entities, `AppDbContext`, and EF Core migrations.

---

## Slide 5: User Roles & Security
- **Staff ID Login (`LoginDialog`):**
  - Users sign in with their numeric **Staff ID**.
  - The API checks that the account exists and `IsActive == true`.
  - On startup, `RMS.Api` seeds a default **Manager** (`Staff ID = 1`) if none exists.
- **Two Roles:**
  - **Manager:** Dashboard, Reports, Manage Menu, Manage Waiters.
  - **Waiter:** Menu Catalog, New Order, Orders.

---

## Slide 6: Key Features — Waiter Workspace
- **Menu (`MenuView`):** Search food/drinks and filter by availability.
- **New Order (`NewOrderView`):** Select customer name, table number, and available items; live total in **ETB**; saves to SQL Server and gets an auto-generated **Order Number**.
- **Orders (`OrdersView`, `OrderDetailsView`, `EditOrderView`):**
  - View order details and itemized totals.
  - Edit pending orders.
  - Advance order status: **`Pending → Preparing → Ready → Completed`** (or **Cancel**).

---

## Slide 7: Key Features — Manager Workspace
- **Dashboard (`DashboardView`):** 6 live KPI cards (Total Orders, Pending, Preparing, Ready, Completed, Today's Sales) + Recent Orders table.
- **Reports (`ReportsView`):** Filter orders by Date Range (`All dates`, `Today`) and Status.
- **Menu Management (`MenuManagementView`):** Add/edit dishes, set prices, and toggle availability.
- **Staff Management (`StaffManagementView`):** Register new waiters, assign shifts, and activate/deactivate accounts.

---

## Slide 8: Database & API Overview
- **SQL Server Tables (`RMSDB`):**
  - `StaffMembers` — Id, FullName, Role, Shift, IsActive
  - `MenuItems` — Id, Name, Category, Price, IsAvailable
  - `Orders` — Id, OrderNumber, CustomerName, TableNumber, CreatedAt, Status, StaffMemberId
  - `OrderItems` — Id, OrderId, MenuItemId, ItemName, UnitPrice, Quantity
- **Main API Endpoints:**
  - `GET / POST / PUT / DELETE` → `/api/Menu` & `/api/Staff`
  - `GET / POST / PUT` + `PATCH /status` → `/api/Order`

---

## Slide 9: Live Demo Steps
1. Run **`RMS.Api`** (`https://localhost:7291`) and **`RMS.Desktop`**.
2. Log in as **Manager** (`Staff ID = 1`).
3. Add a menu item in **Manage Menu** and a new waiter in **Manage Waiters** (note their auto-assigned ID, e.g. `2`).
4. **Sign Out** and log in as **Waiter** (`Staff ID = 2`).
5. Create an order in **New Order**, view it in **Orders**, and advance its status from `Pending` → `Preparing` → `Ready` → `Completed`.
6. Log back in as **Manager** to show updated **Dashboard KPIs** and **Reports**.

---

## Slide 10: Conclusion & Future Work
- **Summary:**
  - Successfully built an event-driven, role-based Restaurant Management System migrated from local JSON to a real **Web API + SQL Server** backend.
- **Future Work (Phase 3):**
  - Web Application with a **Kitchen Display System (KDS)** and **Manager Web Portal**.
