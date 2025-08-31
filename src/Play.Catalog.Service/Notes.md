# Play.Catalog.Service Notes

---

## 1. Create a .NET Microservice from Scratch
A microservice is a small, independently deployable service that performs a specific business function.  
**Example:**  
Use the following command to create a new ASP.NET Core Web API project:
```bash
dotnet new webapi -n Play.Catalog.Service
```

---

## 2. Define Microservice REST API Endpoints
REST API endpoints allow clients to interact with your service using HTTP verbs like GET, POST, PUT, and DELETE.  
**Example:**  
A simple GET endpoint in a controller:
```csharp
[HttpGet]
public IActionResult GetItems()
{
    // Returns a list of items
    return Ok(items);
}
```

---

## 3. Define the Data Transfer Objects (DTOs)
Data Transfer Objects (DTOs) are simple, serializable objects used to transfer data between different layers of an application, especially between the server and client in web APIs. DTOs help decouple the internal domain models from the data exposed externally, improving security and flexibility.

**Key Points:**
- DTOs contain only the data you want to expose, not business logic.
- They help prevent over-posting and leaking sensitive information.
- DTOs can be shaped differently from your domain models to fit API requirements.

**Example:**
Suppose your domain model is:
```csharp
public class Item
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public DateTime CreatedDate { get; set; }
}
```
But you only want to expose `Id`, `Name`, and `Price` to API consumers. You define a DTO:
```csharp
public record ItemDto(Guid Id, string Name, decimal Price);
```

**Usage in Controller:**
```csharp
[HttpGet]
public IEnumerable<ItemDto> GetItems()
{
    return items.Select(item => new ItemDto(item.Id, item.Name, item.Price));
}
```
This ensures only the intended data is sent to client.

# Repository Pattern and Decoupling Data Access: 

## 1. Use the repository pattern to store and query data.
- What is repository?
- A Repository is an abstraction between the data layer and the business layer of an application.
## 2. Use a mongoDB database as the data store.
- MongoDB is a document-oriented NoSQL database which stores data in JSON-like documents with dynamic schema
- A NoSQL solution is preferred for our microservices because:
    - Won't need relationships across the data
    - Don't need ACID guarantees
    - Won't need to write complex queries
    - Need low latency, high availability and high scalability

## 3. Use docker to run infrastructure services like MongoDB.
Docker provides the ability to package and run an application in a loosely isolated environment called container.
## 4. Use Dependency Injection

- **Dependency Injection (DI)** is a design pattern that allows you to inject dependencies (services or objects) into a class, rather than creating them inside the class. This promotes loose coupling and makes your code easier to test and maintain.
- In ASP.NET Core, DI is built-in and you can register your services (like repositories, database contexts, etc.) in the `Program.cs` or `Startup.cs` file using methods like `AddSingleton`, `AddScoped`, or `AddTransient`.
- **Example:**
    ```csharp
    builder.Services.AddSingleton<IItemsRepository, ItemsRepository>();
    ```
    This registers `ItemsRepository` as the implementation for the `IItemsRepository` interface.

- **Benefits:**
    - Promotes loose coupling between classes.
    - Makes unit testing easier by allowing you to inject mock dependencies.
    - Centralizes configuration of dependencies.

### Dependency Inversion Principle
Definition:
Dependency Injection is a design pattern used to give a class its dependencies from outside, rather than the class creating them itself.
Why use DI?
Makes code more modular and testable.
Reduces tight coupling between classes.
Dependency Inversion Principle (DIP)
- The **Dependency Inversion Principle** is one of the SOLID principles of object-oriented design.
- It states that:
    - High-level modules should not depend on low-level modules. Both should depend on abstractions.
    - Abstractions should not depend on details. Details should depend on abstractions.
- In practice, this means you should program to interfaces or abstract classes, not concrete implementations.

Why it matters:
Reduces tight coupling.
Allows you to swap implementations easily without changing the high-level code.
- **Example:**
    ```csharp
    public interface IItemsRepository
    {
        Task<Item> GetItemAsync(Guid id);
        // Other methods...
    }

    public class ItemsRepository : IItemsRepository
    {
        // Implementation...
    }
    ```
   Your controllers depend on `IItemsRepository`, not directly on `ItemsRepository`.
    
## 5. use .NET configuration system
### Service Container in the Context of Dependency Injection
Definition:
- A Service Container (also called a DI container) is a central place where all dependencies (services) are registered and managed.

    - It is responsible for creating, storing, and providing instances of services to the classes that need them.

    - You register services once, and the container injects them automatically      wherever they are needed.
### How it works in C# / ASP.NET Core

1. Register services in the container (usually in Program.cs or Startup.cs):
    - // Register service in container
    - builder.Services.AddSingleton<IMessageService, EmailService>();
    - builder.Services.AddTransient<Notification>();
2. Tyeps of service registration or lifecycle management
    - AddSingleton → Single instance for the entire application.
    - AddTransient → New instance every time it’s requested.
    - AddScoped → One instance per request (useful in web apps).

3. The container resolves dependencies recursively.
4. Why Service Container is useful
    - Centralized dependency management.
    - Makes testing and swapping implementations easy.
    - Automatically handles lifecycle management (singleton, transient, scoped).
    - Promotes loose coupling (high-level modules depend on abstractions, not concrete implementations).