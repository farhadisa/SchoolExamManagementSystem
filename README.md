# School Exam Management System

## Project Overview

School Exam Management System is a modern ASP.NET Core project developed for managing students, lessons, and exam results in a school environment.

The project is built using a layered architecture and includes both a Web API and a Razor Pages based Web UI. It allows users to perform full CRUD operations with validation and relational database management.

---

# Technologies Used

* ASP.NET 10
* ASP.NET Core Web API
* ASP.NET Core Razor Pages
* Entity Framework Core
* MSSQL Server
* AutoMapper
* Bootstrap 5
* jQuery
* Select2

---

# Project Architecture

The solution is divided into multiple layers for clean code structure and maintainability.

## Layers

### Entity Layer

Contains database entities and relationships.

### Data Access Layer

Handles database operations using Entity Framework Core.

### Business Layer

Contains business logic and service management.

### DTO Layer

Transfers data safely between layers.

### API Layer

Provides RESTful API endpoints.

### WebUI Layer

User interface built with Razor Pages and Bootstrap.

---

# Features

## Student Management

* Add student
* Update student
* Delete student
* List all students
* Validation support

## Lesson Management

* Add lesson
* Update lesson
* Delete lesson
* Unique lesson code validation
* 3 character lesson code restriction

## Exam Management

* Add exam result
* Update exam result
* Delete exam result
* Student selection dropdown
* Duplicate exam prevention
* Relational data display

---

# Validation Features

The project includes both client-side and server-side validation.

Examples:

* Empty fields are not allowed
* Lesson code must contain exactly 3 characters
* Class value must be between 1 and 11
* Exam score must be between 0 and 9
* Duplicate records are prevented

---

# Database Features

* Primary Keys
* Composite Keys
* Foreign Key Relationships
* Entity Relations
* Fluent API Configuration

---

# User Interface

The interface is designed using Bootstrap 5 with a clean and responsive layout.

Additional UI improvements:

* Select2 searchable dropdown
* Validation error messages
* Responsive tables
* Modern card layout

---

# API Features

The API supports:

* GET
* POST
* PUT
* DELETE

operations for all entities.

---

# Example Entities

## Student

* StudentId
* FirstName
* LastName
* Class

## Lesson

* LessonCode
* LessonName
* Class
* TeacherFirstName
* TeacherLastName

## Exam

* LessonCode
* StudentId
* ExamDate
* Score

---

# How to Run the Project

## Requirements

* Visual Studio 2022 or later
* SQL Server
* .NET 10 SDK

---

## Setup

1. Clone the repository

```bash
git clone https://github.com/yourusername/SchoolExamProject.git
```

2. Update connection string in:

```text
appsettings.json
```

3. Apply migrations

```powershell
Update-Database
```

4. Run the API project

5. Run the WebUI project

---

# Project Purpose

This project was developed for educational purposes to practice:

* ASP.NET 10
* Layered Architecture
* Entity Framework Core
* REST API Development
* Razor Pages
* Validation
* Relational Database Design

---

# Developer

Developed by: Farhad Isa

GitHub:
https://github.com/farhadisa
