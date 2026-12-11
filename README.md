**StoreProERP — Inventory & Stock Management System**  
**StoreProERP** is a Windows desktop ERP and inventory management application built using **.NET Core (C#)** and **Microsoft SQL Server**. Designed for small and medium retail/wholesale businesses, it streamlines daily stock tracking, purchase and sales workflows, supplier management, and real-time inventory reporting.  
  
---  
**Key Features**  
- **Inventory & Stock Tracking:** Real-time monitoring of product stock levels, SKU categorization, batch/unit tracking, and low-stock reorder alerts.  
- **Purchase & Sales Management:** End-to-end recording of supplier purchase orders, goods received notes (GRN), customer billing/invoicing, and stock adjustments.  
- **Vendor & Customer Master:** Centralized management of supplier profiles, customer records, pricing tiers, and transaction histories.  
- **Database-Driven Reporting:** Structured SQL Server queries and stored procedures powering daily stock valuation, movement summaries, and sales reports.  
- **Role-Based Access & Data Integrity:** Relational database design with transactional integrity, audit logging, and user access controls.  
  
---  
**Technology Stack**  
- **Application Framework:** .NET Core / C# (Windows Desktop — WinForms)  
- **Database:** Microsoft SQL Server (T-SQL, Stored Procedures, Views, Triggers, Functions)  
- **Data Access:** Entity Framework Core -  code first
- **IDE & Version Control:** Visual Studio, Git & GitHub  
  
---  
**Architecture & Database Design**  
- **Layered Architecture:** Separation of concerns across UI presentation, business logic, and data access layers for maintainability and testability.  
- **Normalized Relational Schema:** Designed in MS SQL Server with indexed master/transaction tables, foreign-key constraints, and stored procedures for high-performance stock calculations.  
  
---  
**Getting Started**  
**Prerequisites**  
- Windows 10 / 11  
- .NET 8.0 Desktop Runtime or SDK  
- Microsoft SQL Server (Express, Developer, or Standard Edition) & SQL Server Management Studio (SSMS)  
**Setup Instructions**  
1. **Clone the repository:**  
2.   
```  
git clone https://github.com/AnkamAdev/StoreProErp.git  
 cd StoreProErp  
   
```  
3. **Configure the Database:**  
  - Open SQL Server Management Studio (SSMS).  
  - Run the database schema and seed scripts located in the `/Database` folder (or restore the provided `.bak` file) to create the `StoreProERP` database.  
4. **Update the Connection String:**  
  - Open `appsettings.json` (or `App.config`) in the solution and update the `DefaultConnection` string with your local SQL Server instance name and credentials.  
5. **Build and Run:**  
  - Open `StoreProErp.sln` in Visual Studio.  
  - Restore NuGet packages, build the solution (`Ctrl + Shift + B`), and run the application (`F5`).  
  
---  
**Screenshots** 
---
<img width="263" height="205" alt="Screenshot 2026-12-11 201724" src="https://github.com/user-attachments/assets/fcbc89c8-8cce-4209-938f-ca753dae3563" />
 <img width="262" height="205" alt="Screenshot 2026-12-11 201833" src="https://github.com/user-attachments/assets/eb69831e-01ae-4468-8257-3f637c722fac" />
 <img width="259" height="193" alt="Screenshot 2026-12-11 201942" src="https://github.com/user-attachments/assets/a208df84-c1bc-4449-abbd-695ba985ec54" />
<img width="197" height="184" alt="Screenshot 2026-12-11 201459" src="https://github.com/user-attachments/assets/d44aee86-b672-4d56-bd63-2f70c10464b3" />
<img width="260" height="199" alt="Screenshot 2026-12-11 202029" src="https://github.com/user-attachments/assets/be4fe335-eefd-4371-aba6-348a16bd7761" />
<img width="263" height="178" alt="Screenshot 2026-12-11 201637" src="https://github.com/user-attachments/assets/b3e1c931-9525-41ef-b926-4f4bf7c80478" />

  
---  
**Author**  
**Lakshmi Narayana Ankam**  
   
 Senior Full-Stack .NET & SQL Developer  
- GitHub: [@AnkamAdev](https://github.com/AnkamAdev "https://github.com/AnkamAdev")  
- Email: [ankam1701@gmail.com](mailto:ankam1701@gmail.com "mailto:ankam1701@gmail.com")  
