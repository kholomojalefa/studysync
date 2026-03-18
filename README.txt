# StudySync

A real-time study group collaboration app for students.

## Features
- Create and join study groups
- Track study progress together
- Secure JWT authentication

## Tech Stack
**Backend:** .NET 8 Web API, Entity Framework Core, SQL Server  
**Frontend:** Angular  
**Mobile (planned):** Ionic

## Project Structure
- `/studysync-api` — .NET 8 REST API
- `/studysync-client` — Angular web application

## Getting Started

### Backend
1. Clone the repo
2. Copy `appsettings.Example.json` to `appsettings.json`
3. Fill in your SQL Server connection string and JWT secret
4. Run `dotnet ef database update`
5. Run `dotnet run`

### Frontend
1. `cd studysync-client`
2. `npm install`
3. `ng serve`