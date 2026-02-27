# 🎬 Video Catalogue

A lightweight ASP.NET Core MVC application that allows users to upload,
browse and play MP4 videos directly in the browser.

This project was built as a backend-focused coding challenge demonstrating:

- Clean ASP.NET Core architecture
- Service layer separation
- File handling & validation
- Global error handling
- Structured logging
- Automated testing

---

## ✨ Overview

The application stores uploaded videos locally and exposes a simple
catalogue interface where users can immediately stream uploaded content.

Key goals of this implementation:

- keep UI minimal
- prioritise backend correctness
- demonstrate production-style structure

---

## 🏗 Architecture


Controller → Service Layer → File System
↓
Validation + Logging
↓
Global Exception Middleware


**Design principles**

- Thin Controllers
- Business logic isolated in Services
- Dependency Injection everywhere
- Centralised error handling
- Testable components

---

## ⚙️ Technology

- **ASP.NET Core MVC (.NET 8)**
- Razor Views
- Built-in Dependency Injection
- ILogger structured logging
- xUnit testing framework
- Bootstrap UI

---

## 🚀 Features

- Multiple MP4 upload
- Extension & size validation
- Video catalogue listing
- Instant browser playback
- Search filtering
- Pagination support
- Delete single video
- Delete all videos
- Integration & unit tests

---

## 🧱 Project Layout


VideoCatalogue
│
├── Controllers HTTP endpoints
├── Services Business logic
├── Middleware Global exception handling
├── Models Domain models & validators
├── Views Razor UI
└── media Local video storage (ignored by git)

VideoCatalogue.Tests xUnit test project


---

## 🛠 Running Locally

Clone repository:


git clone https://github.com/SoryaJiang617/VideoCatalogue.git

cd VideoCatalogue


Run application:


dotnet run --project VideoCatalogue


Open browser:


http://localhost:7215


Run tests:


cd VideoCatalogue.Tests
dotnet test


---

## 🧾 Logging & Error Handling

- Global exception middleware
- Centralised error responses
- Structured logging via `ILogger`
- File operations fully logged

---

## 📌 Notes

- Only `.mp4` files are accepted
- Uploaded files are excluded from source control
- Focus is backend architecture rather than UI design