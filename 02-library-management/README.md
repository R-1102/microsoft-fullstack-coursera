# Library Management System

A C# console application for browsing and managing a small collection of books, developed during the Microsoft Full-Stack Developer Professional Certificate on Coursera.

## Features

- Display books and their availability.
- Search for a book by title, ignoring case.
- Borrow and return books.
- Enforce a maximum of three borrowed books.
- Prevent borrowing an unavailable book or returning a book that was not borrowed.

## Technologies

C#, .NET 10, classes, collections, methods, and console I/O.

## Run

Install the .NET 10 SDK, then run from this directory:

```bash
dotnet run --project LibraryManagementSystem.csproj
```

The sample collection and borrowing state are stored in memory and reset when the program exits. There is no database or multi-user account management.
