# FamilyERP — Native Windows Family Expense & Budget Tracker

Standalone **Windows desktop** application, not a browser application.

## Technology
- C# Windows Forms targeting .NET 8 (x64)
- SQLite via Microsoft.Data.Sqlite (local database)
- C++ native x64 DLL for savings-rate and budget-utilization calculations (optional; managed fallback included)

## Features implemented
- First-run administrator setup (no preset/default password)
- PBKDF2-SHA256 password hashing with random per-user salt
- Administrator and family-member login
- Administrator creates family accounts with separate credentials
- Admin views family transactions; family members see only their own records
- Income/expense entry with date, category, member, notes and LKR value
- Dashboard KPI cards, expense-category bars, recent transactions
- Household category budgets for current calendar month (admin)
- Monthly financial report table
- Values stored as integer cents to avoid floating-point accounting errors

## How to run
1. On Windows, install Visual Studio 2022 with **.NET desktop development** and the .NET 8 SDK.
2. Open `FamilyERP.Desktop/FamilyERP.Desktop.csproj` in Visual Studio.
3. Restore NuGet packages (internet is required the first time to restore `Microsoft.Data.Sqlite`).
4. Choose **x64** and run with **F5**.
5. First launch asks you to create the admin account; log in with it.
6. Add family members from `Family Members`, then log their incomes and expenses.

### Optional C++ DLL
1. Install **Desktop development with C++** in Visual Studio.
2. Create a C++ **Dynamic-Link Library (DLL)** project (x64) called `FamilyFinanceNative`.
3. Add `FamilyERP.Native/FamilyFinanceNative.cpp` to the project. Disable precompiled headers if the new project expects `pch.h`.
4. Compile as **Release | x64**.
5. Copy `FamilyFinanceNative.dll` beside `FamilyERP.Desktop.exe` in the C# build output folder.
6. The C# project runs without the DLL because it has equivalent managed calculations as fallback.

## Database
Database is created automatically at:
`%LOCALAPPDATA%\FamilyERP\familyerp.db`

Family members share one household dataset in this starter project. Administrators have complete family financial visibility; other family accounts have access only to their own entries. Only admins can set and view household budgets.

## Important limitations and roadmap
- Demo / portfolio MVP: **not validated for production financial data**.
- No accounting ledger, recurring transactions, CSV export, file attachments, audit log, encryption-at-rest, automated backups, account recovery or permission customization yet.
- Admin can create member passwords but cannot reset them; implement a password-change and secure reset flow before real-world use.
- Use OS-level disk encryption, restricted Windows accounts, backups and thorough testing before storing sensitive household information.
- No multi-PC sync or cloud service; this is offline single-PC software.
- Build/runtime have NOT been tested in this environment because Windows/.NET SDK is not available here.
