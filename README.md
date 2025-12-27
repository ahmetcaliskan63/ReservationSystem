# Bus Reservation System

A modern bus ticket reservation system built with Blazor WebAssembly and ASP.NET Core Web API.

## 🚀 Features

- **Trip Search**: Search for bus trips by origin, destination, and date
- **Seat Selection**: Interactive seat map with real-time availability
- **Passenger Management**: Add multiple passengers with detailed information
- **Payment Processing**: Secure payment form with auto-formatting and validation
- **Reservation Management**: Generate and track reservations with PNR codes

## 🛠️ Tech Stack

### Frontend
- Blazor WebAssembly
- C# / .NET 8
- Blazored LocalStorage
- Modern CSS with animations

### Backend
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server LocalDB
- RESTful API design

## 📦 Project Structure

```
BiletRezervasyonSistemi/
├── Pages/                  # Blazor pages
├── Components/            # Reusable components
├── Models/               # Data models
├── Services/             # Business logic services
└── wwwroot/              # Static assets

RezervasyonSistemiBackend/
├── BiletRezervasyonSistemi.API/        # Web API
├── BiletRezervasyonSistemi.Data/       # Data access layer
└── BiletRezervasyonSistemi.Shared/     # Shared DTOs
```

## 🚦 Getting Started

### Prerequisites
- .NET 8 SDK
- SQL Server LocalDB

### Running the Application

1. **Start Backend API**:
```bash
cd RezervasyonSistemiBackend
dotnet run --project BiletRezervasyonSistemi.API
```

2. **Start Frontend**:
```bash
cd BiletRezervasyonSistemi
dotnet run
```

3. **Access the application**:
- Frontend: http://localhost:5000
- Backend API: http://localhost:5235

## 🎨 Key Features

### Payment Form Enhancements
- Auto-formatting for card numbers (spaces every 4 digits)
- Auto-formatting for expiry dates (MM/YY with auto-slash)
- Real-time validation with user-friendly error messages
- Success toast notifications
- Modern, responsive design

### Seat Selection
- Visual seat map with color-coded availability
- Real-time seat reservation status
- Multi-seat selection support

### Reservation System
- Unique PNR code generation
- Reservation tracking and management
- Email notifications (planned)

## 📝 License

This project is for educational purposes.

## 👨‍💻 Author

Ahmet Çalışkan
