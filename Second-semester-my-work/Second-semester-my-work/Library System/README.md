# Library System

A C# console application demonstrating object-oriented design principles with a complete library management system.

## Overview and my improvment to the Library System

This project implements a library system with user authentication, role-based access control, and comprehensive loan management. It includes 40+ seeded library items across multiple formats (books, audiobooks, ebooks, periodicals) and demonstrates professional-grade C# architecture patterns.

## Development Process

This project was developed using professional software engineering practices based on previous experience with designing in Miro swimlanes.

- **Design Phase:** Used Miro to create swimlane diagrams for workflow planning
- **Planning:** Applied Kanban methodology for task management and sprint execution
- **Architecture:** Followed domain-driven design principles during implementation

## AI Assistance

Copilot and Claude AI tools were used sparingly to assist with specific tasks: architecture suggestions, XML documentation generation, ID generation patterns, and small example implementations. Prettify my english. All outputs were reviewed and adapted by the author; final design and code decisions are the author's work.Gokstad lessons, Other resources: <https://www.linkedin.com/learning-login/share?account=57077761&forceAccount=false&redirect=https%3A%2F%2Fwww.linkedin.com%2Flearning%2Flearning-c-sharp-8581491%3Ftrk%3Dshare_ent_url%26shareId%3DoPoG4DjAQdeRyTUkdDNAYw%253D%253D>


## Key Features

- **User Management:** Two user roles (Members: max 5 loans, Employees: max 10 loans)
- **Item Management:** Polymorphic library item hierarchy with specialized loan periods
- **Authentication:** Password-based login with role-based authorization
- **Thread-Safe ID Generation:** Atomic counter operations for sequential IDs
- **LINQ-Based Queries:** Efficient data filtering and search functionality
- **Input Validation:** Comprehensive business rule enforcement
- **Interactive Console UI:** Role-based menu system with multi-step workflows

## Architecture

**Domain-Driven Design** with organized namespaces:

- **Domain:** Core business objects (LibraryItems, Users, Loans)
- **Application:** Services (Library, IdGenerator, Authenticator)
- **UI:** Console interface with menu navigation

**Design Patterns:** Abstract base classes with inheritance, sealed subclasses, factory pattern for ID generation, repository pattern for collections.

**Quality:** 100% XML documentation on public APIs, comprehensive validation, graceful error handling.

## Project Structure

```
LibrarySystem/
├── Program.cs                      # Entry point, seeding (10 employees, 10 members, 40 items)
├── Domain/
│   ├── LibraryItems/              # Book, Audiobook, Ebook, Periodical
│   ├── Users/                     # Member, Employee
│   └── Loans/                     # Loan transactions
├── Application/
│   ├── Library.cs                 # Core business logic
│   ├── IdGenerator.cs             # Thread-safe ID generation
│   └── Authenticator.cs           # Authentication service
└── UI/ConsoleApp/
    └── Menu.cs                    # User interface
```

## Login Guide

**Default Password:** `1234`

### Employee Login

1. Select **"3) Employee login"** from main menu
2. Search by employee name or email (e.g., `Employee1`) for better searach result with start with capital letter.
3. Select the employee
4. Enter password: `1234`

### Member Login

1. Select **"2) Borrow item (requires login)"** from main menu
2. Search by member name or email (e.g., `Member1`) for better searach result with start with capital letter.
3. Select the member
4. Enter password: `1234`

### Pre-seeded Test Accounts

- **Employees:** Employee1–Employee10 (email: `employee1@example.com`, etc.)
- **Members:** Member1–Member10 (email: `member1@example.com`, etc.)
- **Default password for all:** `1234`

## Future Enhancements

- Database integration (EF Core)
- Async/await operations
- REST API endpoints
- Unit tests
- Logging and monitoring
- Seartvhing with small and capital letters
- English and Norwergian menu
- Automation with scanner for book returning, sms and email as a reminder