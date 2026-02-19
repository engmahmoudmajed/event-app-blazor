# EventEase — Blazor WebAssembly Event Management App

A modern, client-side event management platform built with **.NET 10 Blazor WebAssembly**. Users can browse events, register accounts, track attendance, and manage event check-ins — all without a backend server.

---

## ✨ Features

- **Event Browsing** — View all events with live search filtering by name, location, or description
- **User Registration** — Simple account creation with form validation
- **Event Registration** — Register or unregister for events with capacity tracking
- **Event Details** — Full event page with hero image, capacity progress bar, and registration panel
- **Attendance Tracker** — Select any event and track/check-in registered participants
- **Responsive UI** — Mobile-friendly Bootstrap 5 layout with Bootstrap Icons

---

## 🛠 Tech Stack

| Layer | Technology |
|---|---|
| Framework | .NET 10 Blazor WebAssembly |
| UI Styling | Bootstrap 5 + Bootstrap Icons |
| Fonts | Google Fonts — Inter |
| State | In-memory (`SessionStateService`) |
| Data | In-memory seeded mock data (`EventService`) |

---

## 🚀 Running Locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)

### Steps

```bash
# Clone the repo
git clone https://github.com/engmahmoudmajed/event-app-blazor.git
cd event-app-blazor/blazor-app

# Run with hot reload
dotnet watch
```

The app will open automatically in your browser (typically `http://localhost:5XXX`).

---

## 📁 Project Structure

```
blazor-app/
├── Components/
│   └── EventCard.razor          # Reusable event card component
├── Layout/
│   ├── MainLayout.razor         # App shell — navbar + footer
│   └── MainLayout.razor.css     # Layout-scoped styles
├── Models/
│   ├── Event.cs                 # Event & Registration models
│   └── User.cs                  # User model
├── Pages/
│   ├── Index.razor              # Home — browse & search events
│   ├── EventDetails.razor       # Event detail + registration
│   ├── Registration.razor       # User registration/login
│   └── AttendanceTracker.razor  # Attendance management
├── Services/
│   ├── EventService.cs          # Event data & registration logic
│   ├── AttendanceService.cs     # Attendance reports
│   └── SessionStateService.cs   # Logged-in user state
└── wwwroot/
    ├── css/app.css              # Global custom styles
    └── index.html               # Blazor WASM entry point
```

---

## 📸 Pages

| Page | Route | Description |
|---|---|---|
| Home | `/` | Browse & search all events |
| Event Details | `/event/{id}` | Full event info + register |
| Register | `/register` | Create account |
| Attendance | `/attendance` | Check-in participants |

---

## 📝 Notes

- All data is **in-memory** — refreshing the page resets state.
- No backend or database required; everything runs in the browser.
- Authentication is simulated via `SessionStateService` (no passwords).

---

## 📄 License

MIT
