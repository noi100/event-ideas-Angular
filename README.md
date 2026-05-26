# Event Ideas Management System 🚀

A comprehensive Full-Stack application designed for proposing, managing, and tracking event and activity ideas. 

This project demonstrates a decoupling architecture between a modern dynamic frontend and a robust backend API, featuring live state synchronization and custom data validation.

---

## 🛠️ Tech Stack

- **Frontend:** Angular 17+, TypeScript, Bootstrap, CSS3, Core Forms Modules.
- **Backend:** ASP.NET Core Web API (.NET 8), C#, Dependency Injection.
- **Security & Networking:** Dynamic Localhost CORS Management.

---

## 📝 Features

- **Dynamic Data Grid:** Displays all event ideas fetched in real-time from the backend server.
- **Full CRUD Operations:** Supports creating new ideas, editing existing records dynamically, and removing entries.
- **Form Validation:** Client-side criteria ensuring proper lengths for names, positive values for duration fields, and category selections.
- **Visual Badges:** Color-coded status representation (`Pending Approval`, `Approved`, `Rejected`).
- **Hydration & State Protection:** Safe variable tracking designed to work seamlessly alongside Angular's modern rendering lifecycles.

---

## 🚀 Getting Started & Local Setup

### 1. Run the Backend (.NET Web API)
Navigate to your backend directory (`EventIdeasAPI`) using your terminal or open it in Visual Studio, then execute:
```bash
dotnet restore
dotnet run
