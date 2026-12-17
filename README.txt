OOP2 Lab 09 - Role with Session
================================

Project: Lab09_Role_With_Session
Technology: C# Windows Forms, .NET Framework 4.8
IDE: Visual Studio 2022

HOW TO OPEN
1. Extract this ZIP file.
2. Open Lab09_Role_With_Session.csproj in Visual Studio 2022.
3. Confirm the target framework is .NET Framework 4.8.
4. Press F5 or click Start to run.

DEMO LOGIN
Role          Username    Password
SuperAdmin    admin       123
ShopOwner     owner       123
Customer      customer    123

WHAT THIS PROJECT DEMONSTRATES
- Abstract User base class
- Inheritance: SuperAdmin, ShopOwner, Customer
- Polymorphism: CreateDashboard() opens the correct role dashboard
- Session: stores the current logged-in User object
- Logout: clears Session.CurrentUser and returns to Login Form
- Login form returns after dashboard is closed using the X button or Logout

IMPORTANT
This is a focused demonstration of Role with Session only. Login accounts are sample users
in code, not database records. Registration, SQL Server, password hashing, and Super Admin
user-management features are outside this focused version.

Files follow the Lab Manual's User/CreateDashboard and Session pattern.
