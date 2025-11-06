# 🧩 BlazorCRM — Modular CRM System with Syncfusion Blazor Controls

A modern, scalable CRM web application built using **Blazor Server (.NET 8)** and **Syncfusion Blazor UI components**. This project demonstrates real-world CRM workflows including customer management, appointment scheduling, and dashboard analytics — ideal for curriculum, demos, and production use.

---

## 📁 Project Folder Structure

```plaintext
BlazorCRM/
│
├── Pages/
│   ├── Customers/          # Customer list, entry/edit modals
│   ├── Appointments/       # Scheduler and calendar views
│   ├── Dashboard/          # Charts, KPIs, and summary cards
│   └── Shared/Components/  # Reusable UI components (dialogs, forms, cards)
│
├── Data/                   # CRM models and sample data
├── Services/               # Data services and business logic
├── wwwroot/                # Static assets and Syncfusion styles
├── Shared/                 # Layouts and navigation
├── _Imports.razor          # Global component imports
├── Program.cs              # App configuration and Syncfusion setup
└── README.md               # Project documentation
