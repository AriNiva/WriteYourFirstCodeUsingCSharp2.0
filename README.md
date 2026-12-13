# WriteYourFirstCodeUsingCSharp2.0

# Project Overview

This project is based on the Microsoft Learn learning path *Write Your First Code Using C#*. The original learning exercises have been refactored into a Dependency Injection (DI) based architecture to practice software design principles, separation of concerns, and unit testing.

The purpose of the project is not only to learn C# syntax, but also to explore how small applications can be structured using interfaces, services, dependency injection, and automated tests.

# Architecture

The application follows a layered architecture:

UI → Interface → Service

# Interface Layer

Interfaces define the contract that services must implement.

Responsibilities:

- Define available functionality
- Decouple consumers from implementations
- Improve testability

# Service Layer

Services contain the application logic.

Responsibilities:

- Perform calculations
- Build output data
- Process values and collections
- Remain independent from the user interface

Services do **not**:

- Write to the console
- Read user input
- Call UI components

# UI Layer

The UI layer is responsible for presentation.

Responsibilities:

- Display information to the user
- Format console output
- Call services through interfaces

The UI layer does **not** contain business logic.

# Dependency Injection

Dependencies are registered in `Program.cs` and injected through constructors.

This follows Microsoft's recommended Dependency Injection pattern:

- The UI depends on interfaces
- Services implement interfaces
- The DI container creates and injects the required objects

# Project Structure

Interfaces/
Services/
UI/
Tests/
Program.cs

# Implemented Modules

# Module 1
- Write your first C# code

# Module 2
- Variables and data types

# Module 3
- String formatting
- Escape sequences
- String interpolation
- Verbatim strings
- Unicode characters

# Module 4
- Numeric operations
- Casting
- Division and remainders
- Loops
- Increment and decrement operators
- Fahrenheit to Celsius conversion

# Unit Testing

The project contains a separate xUnit test project.

Logic services are tested independently from the UI layer to ensure correctness and maintainability.

# Learning Goals

- Learn C#
- Practice Dependency Injection
- Understand interface-based design
- Write maintainable code
- Learn xUnit testing
- Explore software architecture fundamentals
