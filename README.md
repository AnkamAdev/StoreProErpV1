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
- **Data Access:** Entity Framework Core  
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
```  
git clone https://github.com/AnkamAdev/StoreProErpV1.git      
   cd StoreProErp      
         
      
   
```  
1. **Configure the Database:**  
- Open SQL Server Management Studio (SSMS).  
- Run the database schema and seed scripts located in the `/Database` folder (or restore the provided `.bak` file) to create the `StoreProERP` database.  
1. **Update the Connection String:**  
- Open `appsettings.json` (or `App.config`) in the solution and update the `DefaultConnection` string with your local SQL Server instance name and credentials.  
1. **Build and Run:**  
- Open `StoreProErp.sln` in Visual Studio.  
- Restore NuGet packages, build the solution (`Ctrl + Shift + B`), and run the application (`F5`).  
  
---  
**Screenshots**  
---
    ![Screenshot 1](Screenshots/Screenshot201459.png)
![Screenshot 2](Screenshots/Screenshot201543.png)
![Screenshot 3](Screenshots/Screenshot201637.png)
![Screenshot 4](Screenshots/Screenshot201724.png)
![Screenshot 5](Screenshots/Screenshot201833.png)
![Screenshot 6](Screenshots/Screenshot201942.png)
![Screenshot 7](Screenshots/Screenshot202029.png)
   
     
  
---  
