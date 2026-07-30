# 📚 BulkyBook

A full-stack **Book Store Management System** built with **ASP.NET Core MVC**. This project demonstrates modern .NET development practices, including authentication, role-based authorization, clean architecture, payment integration, and complete e-commerce functionality.

---

## 🚀 Features

### 👤 Customer

* Browse available books
* View product details
* Add books to the shopping cart
* Secure checkout using **Stripe**
* View order history
* Track order status

### 👨‍💼 Admin

* Dashboard for managing orders
* Process and ship customer orders
* Manage products, categories, and companies
* Manage users

  * Change user roles
  * Lock/Unlock accounts
  * Reset passwords
* Upload and manage product images

---

## 🛠️ Technologies Used

* ASP.NET Core MVC
* C#
* Entity Framework Core
* SQL Server
* ASP.NET Core Identity
* Repository Pattern
* Unit of Work Pattern
* Dependency Injection
* Razor Views
* LINQ
* Async/Await
* Stripe Payment Gateway
* Bootstrap 5
* JavaScript
* HTML5 & CSS3

---

## 📂 Project Structure

```text
BulkyBook/
│
├── BulkyBookWeb/
├── BulkyBook.DataAccess/
├── BulkyBook.Models/
├── BulkyBook.Utility/
└── BulkyBook.sln
```

---

## ⚙️ Getting Started

### Clone the repository

```bash
git clone https://github.com/YOUR_USERNAME/BulkyBook.git
```

### Navigate to the project

```bash
cd BulkyBook
```

### Configure the database

Update the connection string inside:

```text
appsettings.json
```

### Apply migrations

```powershell
Update-Database
```

or

```bash
dotnet ef database update
```

### Run the project

```bash
dotnet run
```

---

## 🔐 Demo Accounts

Create your own account or register as a new user.

> Administrator accounts can be created manually through the database or by assigning the Admin role.

---

## 💳 Payment

This project integrates **Stripe** for payment processing.

To test payments, configure your own Stripe API keys in:

```text
appsettings.json
```

---

## 📚 What I Learned

Through this project, I gained practical experience with:

* Building scalable ASP.NET Core MVC applications
* Authentication & Authorization with Identity
* Repository & Unit of Work patterns
* Entity Framework Core
* SQL Server
* File uploads
* Payment integration using Stripe
* Role-based security
* Clean project architecture
* Asynchronous programming

---

## 👨‍💻 Author

**Mazen Eid**

* LinkedIn: *(https://www.linkedin.com/in/mazen-eid-3318a5413/)*
* GitHub: *(https://github.com/MazenEid1)*

---

⭐ If you found this project useful, consider giving it a star!
