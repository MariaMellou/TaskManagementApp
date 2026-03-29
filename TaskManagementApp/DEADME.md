# Task Management Web Application

## Technologies
- ASP.NET Core (.NET 8)
- MVC
- Bootstrap 5

## Features
- View all tasks
- Create task
- Edit task
- Delete task with confirmation
- Server-side validation
- In-memory storage
- Service layer with dependency injection
- 404 handling for missing tasks

## Run Instructions
1. Open the solution in Visual Studio
2. Build the project
3. Run the application
4. The application opens on the Tasks page by default

## Design Choices
- Used ASP.NET Core MVC for separation of concerns
- Used a service layer to keep business logic outside the controller
- Used in-memory storage instead of a database, as required
- Used Data Annotations for validation
- Used Bootstrap 5 for responsive UI
- Returned 404 when a task does not exist