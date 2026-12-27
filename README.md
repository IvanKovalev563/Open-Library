# Open Library

Open Library is an ASP.NET MVC web application for managing a library's book catalog, clients, and book checkouts and returns.

## Features

- Browse the book catalog and add books; update a book's description.
- Browse and register clients with contact details.
- Create and view checkouts, inspect checkout details, and record book returns.
- Prevent a book from being checked out while it has an active checkout.

## Technology

- C# and ASP.NET MVC 5 with Razor views
- .NET Framework 4.7.2
- PostgreSQL, accessed through Npgsql and Dapper
- Bootstrap for the user interface

## Requirements

- Visual Studio 2022 with the .NET Framework 4.7.2 developer pack
- PostgreSQL

## Setup

1. Clone the repository and open the solution in Visual Studio.
2. Restore the NuGet packages.
3. Create a PostgreSQL database named `OpenLibrary_db`.
4. Create the tables expected by the application. For a new database, this schema is compatible with the current repositories:

   ```sql
   CREATE TABLE books (
       id SERIAL PRIMARY KEY,
       title TEXT NOT NULL,
       author TEXT,
       description TEXT,
       created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
   );

   CREATE TABLE clients (
       id SERIAL PRIMARY KEY,
       full_name TEXT NOT NULL,
       phone TEXT,
       email TEXT,
       created_at TIMESTAMPTZ NOT NULL DEFAULT NOW()
   );

   CREATE TABLE loans (
       id SERIAL PRIMARY KEY,
       book_id INTEGER NOT NULL REFERENCES books(id),
       client_id INTEGER NOT NULL REFERENCES clients(id),
       loaned_at TIMESTAMPTZ NOT NULL DEFAULT NOW(),
       returned_at TIMESTAMPTZ NULL
   );

   CREATE UNIQUE INDEX ux_loans_active_book
       ON loans (book_id)
       WHERE returned_at IS NULL;
   ```

5. In `Open-Library/Web.config`, update the `OpenLibrary` connection string for your PostgreSQL setup. Replace `your_password` with the password for the configured database user. Do not commit real credentials.
6. Run the web application using IIS Express from Visual Studio.

## Main sections

- **Books** — view the catalog, add books, and edit book descriptions.
- **Clients** — view and register library clients.
- **Checkouts & Returns** — create checkouts, review checkout details, and record returns.

The application does not currently include automated database migrations; provision the database schema before running it.