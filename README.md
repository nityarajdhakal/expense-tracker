# Expense Tracker

A cross-platform expense tracking application built with .NET MAUI and Blazor Hybrid.

## Overview

Expense Tracker acts as a personal finance manager, allowing users to track their daily transactions, manage debts, and categorize expenses with custom tags. Built using the power of .NET MAUI and Blazor, it runs seamlessly on Windows, Android, iOS, and macOS.

## Features

- **Transaction Management**: Record income and expenses with details like title, amount, source, and notes.
- **Debt Tracking**: Keep track of money owed to you or debts you owe to others.
- **Tagging System**: Categorize transactions for better financial insights (e.g., Food, Travel, Salary).
- **Cross-Platform**: Run on your preferred device (Desktop or Mobile).
- **Data Persistence**: Uses JSON files for simple local data storage.

## Tech Stack

- **Framework**: .NET MAUI (Multi-platform App UI)
- **UI Architecture**: Blazor Hybrid (Razor Components)
- **Language**: C#
- **Services**: Dependency Injection for Transaction and Debt services.

## Getting Started

### Prerequisites

- [.NET 7 SDK](https://dotnet.microsoft.com/download) or later
- Visual Studio 2022 (with .NET MAUI workload) or VS Code

### Installation

1. Clone the repository:
   ```bash
   git clone https://github.com/nityarajdhakal/expense-tracker.git
   ```
2. Navigate to the project directory:
   ```bash
   cd expense-tracker
   ```
3. Restore dependencies:
   ```bash
   dotnet restore
   ```

### Running the App

**Visual Studio:**
- Open `ExpenseTracker.sln`.
- Select your target device (Windows Machine, Android Emulator, etc.).
- Press F5 to run.

**CLI:**
- Run the following command to start the app on Windows:
  ```bash
  dotnet build -t:Run -f net7.0-windows10.0.19041.0
  ```

## Project Structure

- **ExpenseTracker**: Main MAUI project.
  - **Components**: Blazor shared components.
  - **Models**: Data models (Transaction, Debt, Tag, User).
  - **Service**: Business logic and data access services.
  - **wwwroot**: Static assets (CSS, images).
