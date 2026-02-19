# BOXTraining Management System 🥊

A desktop-based gym management system built using **C# .NET WinForms** and **SQL Server**, designed to support a small fitness centre with essential administrative and booking operations.

This project follows a clean **3-tier architecture** and includes member management, class scheduling, bookings, reporting, and export functionality.

---

## 📌 Features

- Secure login authentication (Admin/Staff)
- Add, update, view, and delete gym members
- Manage fitness classes
- Book members into classes and manage schedules
- View daily class bookings and schedules
- Generate daily summary reports
- Export reports in **TXT** and **CSV** formats
- Display system status (logged-in user, current time, DB status)

---

## 🏗️ Architecture

The system is developed using a structured **3-Tier Architecture**:

### 1. Presentation Layer (UI) – `BOXTraining.UI`
Includes WinForms screens such as:

- LoginForm  
- MainForm  
- MemberForm  
- BookingForm  
- ReportForm  

Handles user interaction, form controls, and data display.

### 2. Business Logic Layer (BLL) – `BOXTraining.BLL`
Contains service classes such as:

- BookingService  
- DashboardService  

Responsible for validation and enforcing business rules.

### 3. Data Access Layer (DAL) – `BOXTraining.DAL`
Implements the repository pattern:

- MemberRepository  
- ClassRepository  
- BookingRepository  

Handles SQL queries, database connection, async operations, and exception handling.

---

## 💻 Tech Stack

- **Language:** C#
- **Framework:** .NET WinForms
- **Database:** Microsoft SQL Server
- **Tools:** SQL Server Management Studio (SSMS)
- **Architecture Pattern:** 3-tier layered architecture + Repository Pattern

---

## 📂 Functional Modules

### Member Management
- Register new members
- Update and remove members
- Display members using DataGridView

### Class Booking
- Assign members to available fitness classes
- View daily bookings
- Cancel or update booking status

### Reporting & Export
- Generate daily gym activity reports
- Export reports automatically into an `/Exports` folder

---

## 🚀 How to Run the Project

1. Clone the repository:

```bash
git clone https://github.com/yourusername/BOXTraining-System.git
