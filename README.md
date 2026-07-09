# EasyShop Console Application 

##  Overview
EasyShop is a clean, modular, and professional C# console application designed to manage an E-commerce system. The primary goal of this project is to implement **Clean Architecture** patterns, **SOLID principles**, and **Dependency Injection** in a real-world scenario.

##  Key Features
- **Product Management**: Ability to add new products to the inventory.
- **Order Processing**: Users can place orders, and the system automatically calculates the total amount.
- **Customer Orders**: Ability to view full order history for a specific customer.
- **Robust Architecture**: The project is structured to be scalable and maintainable by separating concerns into distinct layers (Models, Abstractions, Services).

##  Tech Stack
- **Language**: C#
- **Framework**: .NET
- **Design Pattern**: Dependency Injection, Interface-based programming (Loose Coupling).

##  Project Structure
The project follows a clean architectural approach:
- `Models/`: Contains data entities (Product, Order, Customer, OrderItem).
- `Abstractions/`: Defines the contracts (Interfaces) for services.
- `Services/`: Implements the core business logic.
- `Program.cs`: The application entry point managing the flow and user interaction.

##  How to Run
1. Clone this repository.
2. Open the solution in **Visual Studio** or **VS Code**.
3. Build the solution to restore dependencies.
4. Run the `EasyShop.exe` or use `dotnet run` in the terminal.

##  Key Learnings
This project helped me master:
- Implementing **Interfaces** to decouple components.
- Using **Dependency Injection** to manage service lifecycles.
- Writing **Clean, Reusable Code** rather than just focusing on making it "work".

---
*Built with passion for clean code and software architecture.*
