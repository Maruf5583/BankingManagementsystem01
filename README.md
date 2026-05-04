# 🏦 Banking Management System

A secure web-based banking management system built with **ASP.NET Core MVC** and **SQL Server**. Supports **Admin** and **User** roles with separate dashboards. Users can deposit, withdraw, transfer money, and request account closure by uploading ID card or birth certificate.

---

## 📋 Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Installation](#installation)
- [Database Setup](#database-setup)
- [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [User Roles](#user-roles)
- [Screenshots](#screenshots)
- [Folder Structure](#folder-structure)
- [Future Enhancements](#future-enhancements)
- [License](#license)

---

## 🚀 Features

### 👤 User Features
- Register/Login with identity validation
- View account balance and transaction history
- Deposit money into own account
- Withdraw money (with balance check)
- Transfer money to other registered users
- Request account closure (upload ID card or birth certificate)
- View personal profile

### 👨‍💼 Admin Features
- Separate Admin Dashboard
- View all registered users
- Approve or reject account closure requests
- View all transactions (deposit, withdraw, transfer)
- Enable/disable user accounts
- View uploaded documents (ID card / birth certificate)

### 🔐 Security & Validation
- Role-based authentication (Admin/User)
- Password hashing using ASP.NET Core Identity
- File upload validation (only `.pdf`, `.jpg`, `.png` files, max 5MB)
- Balance validation before withdrawal/transfer
- Transaction logging for audit

---

## 🛠️ Tech Stack

| Technology         | Purpose                          |
|--------------------|----------------------------------|
| ASP.NET Core MVC   | Web framework                    |
| Entity Framework Core | ORM for database operations  |
| SQL Server         | Relational database              |
| ASP.NET Core Identity | User & role management       |
| Bootstrap 5        | Frontend UI                      |
| jQuery & DataTables| Interactive tables               |
| SweetAlert2        | Stylish alerts                   |

---

## 📦 Prerequisites

- [.NET 6 SDK](https://dotnet.microsoft.com/download) (or later)
- [SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (Express or Developer edition)
- [SQL Server Management Studio (SSMS)](https://docs.microsoft.com/en-us/sql/ssms/download-sql-server-management-studio-ssms)
- Visual Studio 2022+ / VS Code

---

## ⚙️ Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/BankingManagementSystem.git
   cd BankingManagementSystem
