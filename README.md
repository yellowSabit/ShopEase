# ShopEase: Login, Registration, Roles and Security

A Windows Forms application (C# and SQL Server) that implements a secure sign-in system with three roles: **Super Admin**, **Shop Owner** and **Customer**. Built for **Lab 09** of CSC 2210 (Object Oriented Programming 2), AIUB.

| | |
|---|---|
| **Author** | Sabit Uzzaman |
| **ID** | 25-63865-3 |
| **Course / Section** | CSC 2210 OOP2, Section P |
| **Semester** | Fall 2026-2027 |
| **Tech** | C# (.NET WinForms), SQL Server (Express), ADO.NET |

---

## Features

### 1. Registration
- Customers are **Active** immediately and can sign in at once.
- Shop Owners are **Pending** until the Super Admin approves them. A Shop Owner also enters a shop name and a location.
- Input is validated with `ErrorProvider` (for example, the phone number must be a valid 11-digit Bangladeshi mobile number).
- Duplicate **username** and duplicate **email** are rejected.

### 2. Login
- Passwords are never stored in plain text. They are stored as **SHA-256 hashes**.
- The login query is **parameterized** (`@username`, `@hash`), so it is safe against SQL injection.
- A **Pending** or **Suspended** account is refused with a clear message.
- After **3 failed attempts** the Login button is disabled.

### 3. Roles with OOP
- An abstract `User` base class, with `SuperAdmin`, `ShopOwner` and `Customer` subclasses.
- The correct dashboard is opened through **polymorphism** (`CreateDashboard()`), not an if-else chain.
- A `Session` class holds the current user. Logout clears it.

### 4. Super Admin dashboard
- Counters for total users and pending approvals.
- **Search** by name, username or email, and filter by **Role** and **Status**.
- **Approve / Activate** and **Suspend** buttons, each with a confirmation box.
- Pending rows are highlighted.

### 5. SQL injection demo
A separate form shows an unsafe login (string concatenation) next to the safe one (parameters). It proves why the real login uses parameters. See [Security](#security).

---

## Screenshots

| Login | Registration |
|---|---|
| ![Login](screenshots/01-login.png) | ![Registration](screenshots/02-registration.png) |

| Customer dashboard | Shop Owner dashboard |
|---|---|
| ![Customer](screenshots/03-customer-dashboard.png) | ![Shop Owner](screenshots/04-shopowner-dashboard.png) |

**Super Admin dashboard**

![Super Admin](screenshots/05-superadmin-dashboard.png)

**Search and filter**

![Search](screenshots/06-superadmin-search.png)

---

## Security

| Protection | How it is done |
|---|---|
| Password storage | SHA-256 hash only; no plain-text password in the database |
| SQL injection | Parameterized queries (`@username`, `@hash`) in the real login |
| Account control | Status check (Active / Pending / Suspended) before sign-in |
| Brute force | Login button is disabled after 3 failed attempts |

### SQL injection demo

Input: username `admin'--`, any password.

**Unsafe login** (string concatenation): the `--` comments out the password check, so the attacker is signed in as Super Admin.

![Unsafe](screenshots/07-injection-unsafe.png)

**Safe login** (parameters): the same input is treated as plain data, so the login is refused.

![Safe](screenshots/08-injection-safe.png)

The unsafe form exists only for this demonstration. The real login form never builds SQL from user text.

---

## Database

Two tables, defined in [`schema.sql`](schema.sql):

**Users**

| Column | Type | Notes |
|---|---|---|
| UserId | INT IDENTITY | Primary key |
| FullName | NVARCHAR(100) | |
| Username | NVARCHAR(50) | UNIQUE |
| PasswordHash | NVARCHAR(64) | SHA-256, hex |
| Email | NVARCHAR(100) | UNIQUE |
| Phone | NVARCHAR(20) | Optional |
| Role | NVARCHAR(20) | `SuperAdmin`, `ShopOwner` or `Customer` (CHECK) |
| Status | NVARCHAR(20) | `Active`, `Pending` or `Suspended` (CHECK), default `Active` |
| CreatedAt | DATETIME | Default `GETDATE()` |

**Shops**

| Column | Type | Notes |
|---|---|---|
| ShopId | INT IDENTITY | Primary key |
| OwnerId | INT | Foreign key to `Users.UserId`, UNIQUE (one shop per owner) |
| ShopName | NVARCHAR(100) | |
| Location | NVARCHAR(100) | |

![Users table](screenshots/09-database-users.png)

---

## How to run

1. Install **Visual Studio** (with the .NET desktop workload) and **SQL Server Express** with **SSMS**.
2. Open SSMS and run [`schema.sql`](schema.sql). It creates `ShopEaseDB`, both tables and the seed users.
3. Clone the repository and open the solution:
   ```
   git clone https://github.com/yellowSabit/ShopEase.git
   ```
4. In `App.config`, set the connection string to your own server name, for example:
   ```xml
   <add name="ShopEaseDB"
        connectionString="Server=.\SQLEXPRESS;Database=ShopEaseDB;Trusted_Connection=True;" />
   ```
5. Press **F5**. The login form has a **Test DB connection** link to check the connection first.

### Test accounts

| Role | Username | Password |
|---|---|---|
| Super Admin | `admin` | `1234` |
| Shop Owner | `karim` | `1234` |
| Customer | `rafi` | `1234` |

To try the approval flow, register a new Shop Owner, then sign in as `admin` and click **Approve / Activate**.

---

## Project structure

```
ShopEase/
├── README.md
├── schema.sql
├── screenshots/
├── ShopEase.slnx
└── ShopEase/
    ├── Program.cs
    ├── App.config
    ├── Data/      DbHelper, UserRepository
    ├── Models/    User (abstract), SuperAdmin, ShopOwner, Customer
    ├── Utils/     PasswordHasher, Session, Validator
    └── Forms/     LoginForm, RegisterForm, SuperAdminForm,
                   ShopOwnerForm, CustomerForm, InjectionForm
```

---

## Lab 09 checklist

- [x] Users table with hashed passwords and one seed user per role
- [x] Registration with validation and duplicate checks (Customer Active, Shop Owner Pending)
- [x] Parameterized login, 3-attempt limit, Pending/Suspended messages
- [x] Abstract `User` class, polymorphic dashboards, `Session`, logout
- [x] Super Admin screen (search, filter, approve, suspend) and SQL injection demo
