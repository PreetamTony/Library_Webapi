# 📚 LIBRARY MANAGEMENT SYSTEM - WEB API

## Project Overview

A comprehensive RESTful Web API built with **ASP.NET Core** and **Entity Framework Core** for managing library books and members digitally. This system allows librarians to perform CRUD operations on books and members through a well-structured, layered architecture.

---

## 🎯 FEATURES

### Book Management APIs
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/books` | Add a new book |
| GET | `/api/books` | Retrieve all books |
| GET | `/api/books/{id}` | Retrieve a specific book by ID |
| GET | `/api/books/search?title={title}` | Search books by title (Bonus) |

### Member Management APIs
| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/members` | Add a new member |
| GET | `/api/members` | Retrieve all members |
| GET | `/api/members/{id}` | Retrieve a specific member by ID |

---

## 🏗️ ARCHITECTURE

The project follows a **clean layered architecture** with separation of concerns:

### Project Layers
| Layer | Project Name | Responsibility |
|-------|--------------|----------------|
| Presentation | LibraryManagement.API | Controllers, HTTP endpoints |
| Domain | LibraryManagement.Models | Entities (Book, Member) |
| Persistence | LibraryManagement.Data | DbContext, Database connection |
| Repository | LibraryManagement.Repository | Data access abstractions |
| Business | LibraryManagement.Service | Business rules, validation |

---

## 📊 DATABASE SCHEMA

### Books Table
| Column | Type | Description |
|--------|------|-------------|
| BookId | INT (PK) | Unique identifier |
| Title | NVARCHAR(200) | Book title |
| Author | NVARCHAR(100) | Author name |
| ISBN | NVARCHAR(13) | International Standard Book Number |
| PublishedYear | INT | Year of publication |
| AvailableCopies | INT | Number of copies available |

### Members Table
| Column | Type | Description |
|--------|------|-------------|
| MemberId | INT (PK) | Unique identifier |
| FullName | NVARCHAR(100) | Member's full name |
| Email | NVARCHAR(100) | Email address (unique) |
| PhoneNumber | NVARCHAR(15) | Contact number (unique) |
| MembershipDate | DATETIME | Date of joining |

---

## 📋 BUSINESS RULES

| # | Rule | Implementation |
|---|------|----------------|
| 1 | Book title cannot be empty | `ArgumentException` thrown in Service layer |
| 2 | Author name cannot be empty | `ArgumentException` thrown in Service layer |
| 3 | Available copies ≥ 0 | Validation in Service layer |
| 4 | Member full name cannot be empty | `ArgumentException` thrown in Service layer |
| 5 | Email cannot be empty | Validation in Service layer |
| 6 | Phone number cannot be empty | Validation in Service layer |
| 7 | Resource not found returns 404 | `KeyNotFoundException` → 404 response |

---

