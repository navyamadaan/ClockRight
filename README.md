# ClockRight – Workforce Scheduling & Payroll System
PROG30000 Enterprise Application – Group 1
Navya Madaan, Shehnazpreet Singh, Agnes John, Estine Chidakwa

## Tech Stack
ASP.NET Core MVC 8, ASP.NET Core Web API, Entity Framework Core, SQL Server / LocalDB, ASP.NET Core Identity, MSTest

## Setup
1. Set the connection string (LocalDB works by default on Windows).
2. `cd ClockRight`
3. `dotnet ef database update`
4. `dotnet run`, then open the URL shown.
5. Run tests from the solution folder: `dotnet test`

## Test Accounts (password: ClockRight!2026)
| Role | Email |
|---|---|
| Manager | manager@clockright.test |
| Employee | marcus.lee@clockright.test |
| Payroll Admin | payrolladmin@clockright.test |

## Features
- Role-based login and navigation (Manager, Employee, Payroll Admin)
- Weekly schedule with shift assignment
- Time-off requests with manager approval
- Clock-in / clock-out (web page + REST API, documented in Swagger at /swagger)
- Pay period processing with pay stubs
- Manager dashboard

## Business Rules
- Overtime: hours over 44/week paid at 1.5× (Ontario ESA)
- Statutory holiday pay: previous 4 weeks' wages ÷ 20
- Shift assignment checks: qualification, capacity, double-booking, minimum 8-hour rest, approved time off
- Clock-in blocked on approved time-off days or without an active shift
