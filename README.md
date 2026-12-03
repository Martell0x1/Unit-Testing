# Software Testing — Study Notes

## 1. Unit Testing

### 1.1 What is Unit Testing?

Unit testing is the process of testing a small, isolated piece of software, usually a single method, function, or class, to verify that it behaves as expected.

A unit test typically checks:

- The expected output of a function.
    
- How the function behaves with different inputs.
    
- Whether the function handles invalid inputs correctly.
    
- Whether the function throws the expected exceptions.
    
- Whether the function produces the expected side effects.
    

The goal is to detect bugs early and make sure that individual units behave correctly before integrating them into a larger system.

### 1.2 Unit Testing Frameworks

We use testing frameworks to write, execute, and organize automated tests.

|Language / Framework|Testing Framework|
|---|---|
|C# / .NET|xUnit, NUnit, MSTest|
|PHP / Laravel|PHPUnit, Pest|
|Java|JUnit|
|JavaScript / TypeScript|Jest, Vitest|

In .NET, we commonly use xUnit.

In Laravel, PHPUnit is the traditional testing framework, while Pest provides an alternative syntax built on top of PHPUnit.

### 1.3 Test Project Organization in .NET

For the current project, we create a separate test project in the same solution.

For example:

```
MyProject/
├── MyProject/
│   ├── Services/
│   │   └── UserService.cs
│   └── Models/
│       └── User.cs
│
└── MyProject.Tests/
    ├── Services/
    │   └── UserServiceTests.cs
    └── Models/
        └── UserTests.cs
```

Common conventions:

- Name the test project `{ProjectName}.Tests`.
    
- Add a project reference to the project being tested.
    
- Create a test class for each production class when appropriate.
    
- Name test classes `{ClassName}Tests`.
    
- Organize tests by the class or feature they test.
    

Example:

```
public class UserServiceTests
{
    // Tests for UserService
}
```

The test project should have its own dependencies, such as xUnit and a mocking framework if required.

### 1.4 Test Naming Convention

A common naming convention is:

```
MethodName_Scenario_ExpectedBehavior
```

Examples:

```
CalculateSalary_WithValidSalary_ReturnsNetSalary()

CalculateSalary_WithNegativeSalary_ThrowsArgumentException()

GetUser_WithNonExistingId_ReturnsNull()
```

The name should explain:

1. What behavior is being tested?
    
2. Under what conditions?
    
3. What is the expected result?
    

Test names should describe behavior rather than implementation details.

### 1.5 The AAA Pattern

We commonly structure unit tests using the AAA pattern:

- **Arrange:** Prepare the objects, inputs, and dependencies.
    
- **Act:** Execute the method being tested.
    
- **Assert:** Verify the expected result.
    

Example:

```
[Fact]
public void Add_WithTwoPositiveNumbers_ReturnsTheirSum()
{
    // Arrange
    var calculator = new Calculator();

    // Act
    int result = calculator.Add(2, 3);

    // Assert
    Assert.Equal(5, result);
}
```

AAA makes tests easier to read and maintain.

Each test should ideally have one clear Act step and assertions related to that behavior.

### 1.6 What Should We Test?

#### A. Normal / Happy Path

Test the expected behavior with valid inputs.

```
[Fact]
public void CalculateDiscount_WithValidPrice_ReturnsDiscountedPrice()
{
    var calculator = new DiscountCalculator();

    decimal result = calculator.CalculateDiscount(100m, 10m);

    Assert.Equal(90m, result);
}
```

#### B. Boundary Conditions

Test values at the boundaries of valid input.

For example, if a function accepts ages from 18 to 60:

- 17: Invalid.
    
- 18: Valid.
    
- 60: Valid.
    
- 61: Invalid.
    

Boundary conditions are common sources of bugs.

#### C. Invalid Inputs

Test inputs such as:

- Null values.
    
- Empty strings.
    
- Negative numbers.
    
- Invalid enum values.
    
- Values outside the allowed range.
    

#### D. Different Branches

A branch is a possible path through a conditional statement.

For example:

```
public string GetCategory(int age)
{
    if (age >= 18)
        return "Adult";

    return "Minor";
}
```

We should test both branches:

```
[Theory]
[InlineData(18, "Adult")]
[InlineData(17, "Minor")]
public void GetCategory_WithAge_ReturnsExpectedCategory(
    int age,
    string expected)
{
    var service = new AgeService();

    string result = service.GetCategory(age);

    Assert.Equal(expected, result);
}
```

For complex functions, consider:

- `if` / `else` branches.
    
- `switch` cases.
    
- Loops with zero, one, and multiple iterations.
    
- Boolean conditions.
    
- Error-handling paths.
    

The objective is to test meaningful behavior, not simply execute every line of code.

#### E. Exceptions

We can test whether a method throws an expected exception using `Assert.Throws<T>()`.

```
[Fact]
public void CalculateSalary_WithNegativeSalary_ThrowsArgumentException()
{
    var calculator = new SalaryCalculator();

    Assert.Throws<ArgumentException>(
        () => calculator.CalculateSalary(-1000)
    );
}
```

The lambda expression is passed to the assertion so that the test framework can execute the method and capture the exception.

We can also check the exception's properties:

```
var exception = Assert.Throws<ArgumentException>(
    () => calculator.CalculateSalary(-1000)
);

Assert.Equal("salary", exception.ParamName);
```

For asynchronous methods, use:

```
await Assert.ThrowsAsync<ArgumentException>(
    () => service.ProcessAsync(invalidInput)
);
```

#### F. Side Effects

Some methods do more than return a value.

For example, a method might:

- Save an entity to a database.
    
- Send an email.
    
- Publish a message.
    
- Update another object.
    

We should test these effects when they are part of the method's expected behavior.

### 1.7 Testing Constructors

We can test constructors when they contain meaningful behavior, such as:

- Validating constructor arguments.
    
- Initializing important state.
    
- Applying default values.
    
- Creating required objects.
    
- Throwing exceptions for invalid input.
    

However, if a constructor only assigns values to properties, a separate test may not provide much value.

Example:

```
public class User
{
    public string Name { get; }

    public User(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException(nameof(name));

        Name = name;
    }
}
```

We should test that invalid names are rejected and valid names are stored correctly.

### 1.8 Testing Dependencies with Mocks

A class may depend on other classes or external systems.

For example:

```
public class OrderService
{
    private readonly IPaymentService _paymentService;

    public OrderService(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }
}
```

If we want to test `OrderService`, we may not want to call a real payment provider.

Instead, we can replace the dependency with a test double.

A **test double** is an object used in place of a real dependency during testing.

Common types:

|Type|Purpose|
|---|---|
|Dummy|Passed to the code but not actually used.|
|Stub|Provides predefined responses.|
|Fake|Provides a simplified working implementation.|
|Mock|Allows us to configure behavior and verify interactions.|
|Spy|Records interactions for later verification.|

In everyday development, people often use the term "mock" for all test doubles, but these are technically different concepts.

Popular .NET mocking frameworks include:

- Moq
    
- NSubstitute
    
- FakeItEasy
    

Example using Moq:

```
[Fact]
public void GetUser_WithExistingId_ReturnsUser()
{
    // Arrange
    var expectedUser = new User("Marawan");

    var repository = new Mock<IUserRepository>();

    repository
        .Setup(r => r.GetById(1))
        .Returns(expectedUser);

    var service = new UserService(repository.Object);

    // Act
    var result = service.GetUser(1);

    // Assert
    Assert.Equal(expectedUser, result);
}
```

Mocks are useful when we want to isolate the class being tested from its dependencies.

However, we should not mock everything.

Prefer real objects for simple dependencies that are inexpensive to create and have no problematic external effects.

### 1.9 Testing Private Methods and Reflection

Reflection allows a program to inspect and interact with types, methods, properties, and other members at runtime.

In .NET, reflection is available through the `System.Reflection` namespace.

We can use reflection to access private methods, but this is generally not recommended for ordinary unit testing.

Why?

- Private methods are implementation details.
    
- Tests become tightly coupled to the internal structure of the class.
    
- Refactoring a private method may break tests without changing public behavior.
    
- Private methods are usually tested indirectly through public methods.
    

**Preferred approach:** Test the public behavior that depends on the private method.

If a private method contains complex logic that deserves independent testing, consider extracting that logic into a separate class with an appropriate public interface.

Reflection may still be useful in specialized situations, such as testing legacy code that cannot easily be changed.

#### Example: Testing a Private Method Using Reflection

```
MethodInfo? methodInfo = typeof(Issue).GetMethod(
    "GenerateKey",
    BindingFlags.NonPublic | BindingFlags.Instance
);

var actual = methodInfo!.Invoke(sut, null);
```

This code retrieves a non-public instance method and invokes it.

The flags mean:

- `BindingFlags.NonPublic`: Include private and protected members.
    
- `BindingFlags.Instance`: Include instance members.
    
- `BindingFlags.Public`: Include public members.
    
- `BindingFlags.Static`: Include static members.
    
- `BindingFlags.DeclaredOnly`: Include only members declared directly in the specified type.
    

The `|` operator combines flags using a bitwise OR operation.

Note that `MethodInfo.Invoke()` wraps exceptions thrown by the invoked method in a `TargetInvocationException`.

### 1.10 Theory and InlineData in xUnit

Sometimes we want to test the same behavior with multiple inputs.

Instead of writing multiple tests, we can use `[Theory]` and `[InlineData]`.

```
[Theory]
[InlineData(2, 3, 5)]
[InlineData(10, 20, 30)]
[InlineData(-2, 2, 0)]
public void Add_WithTwoNumbers_ReturnsTheirSum(
    int a,
    int b,
    int expected)
{
    var calculator = new Calculator();

    int result = calculator.Add(a, b);

    Assert.Equal(expected, result);
}
```

- `[Fact]`: A test that does not require input parameters.
    
- `[Theory]`: A test that runs with multiple sets of data.
    
- `[InlineData]`: Supplies a set of arguments to a theory.
    

Each data row is executed as a separate test case.

For larger or more complex datasets, xUnit also supports `[MemberData]` and `[ClassData]`.

### 1.11 Code Coverage

Code coverage measures how much of the source code is executed when tests run.

Common metrics include:

- **Line coverage:** Percentage of executable lines executed.
    
- **Branch coverage:** Percentage of conditional branches executed.
    
- **Method coverage:** Percentage of methods executed.
    

A tool commonly used in .NET is Coverlet.

It integrates with the .NET test ecosystem and can collect coverage information.

Example:

```
dotnet test --collect:"XPlat Code Coverage"
```

Coverage reports can be generated and viewed using additional tools.

Important:

**100% code coverage does not mean 100% bug-free software.**

A line can execute without its behavior being properly verified.

For example:

```
int result = calculator.Add(2, 3);
```

The line is covered, but without an assertion, the test does not verify that the result is correct.

Coverage is a useful measurement, but it should not be treated as the sole indicator of test quality.

---

## 2. Additional Unit Testing Concepts

### 2.1 Test-Driven Development (TDD)

Test-Driven Development is a development approach in which we write tests before implementing the production code.

The process follows the Red-Green-Refactor cycle:

1. **Red:** Write a test that fails.
    
2. **Green:** Write the minimum code required to make the test pass.
    
3. **Refactor:** Improve the code while keeping the tests passing.
    

TDD helps us think about expected behavior before implementation.

### 2.2 Test Isolation

A unit test should ideally run independently of other tests.

A test should not depend on:

- Another test running first.
    
- A specific database state.
    
- The current system time.
    
- A network connection.
    
- Shared mutable state.
    

Tests should produce consistent results regardless of execution order.

### 2.3 Deterministic Tests

A deterministic test produces the same result every time it runs with the same inputs and environment.

Avoid unnecessary dependencies on:

- Random values.
    
- Current time.
    
- External APIs.
    
- Network availability.
    
- Environment-specific settings.
    

If a method depends on time, consider injecting a clock or time provider so that tests can control the current time.

### 2.4 Arrange, Act, Assert vs. Given, When, Then

AAA and Given-When-Then describe similar testing structures.

|AAA|Given-When-Then|
|---|---|
|Arrange|Given|
|Act|When|
|Assert|Then|

Given-When-Then is commonly used in Behavior-Driven Development (BDD).

### 2.5 What Makes a Good Unit Test?

A good unit test should be:

- **Fast:** Runs quickly.
    
- **Isolated:** Does not depend on unrelated tests or external systems.
    
- **Repeatable:** Produces consistent results.
    
- **Readable:** Clearly communicates the behavior being tested.
    
- **Focused:** Tests one logical behavior.
    
- **Maintainable:** Does not break unnecessarily when implementation details change.
    

---

## 3. Component Testing

Component testing verifies a component as an individual part of a larger system.

A component may contain several classes or internal dependencies.

For example, in an e-commerce application, we might test the shopping cart component, including:

- Adding products.
    
- Removing products.
    
- Updating quantities.
    
- Calculating the total price.
    
- Applying discounts.
    

Component testing may use real internal dependencies while replacing external systems with test doubles.

The exact boundary between component testing and integration testing depends on the architecture and testing strategy.

---

## 4. Integration Testing

Integration testing verifies that multiple components or modules work correctly together.

Examples:

- Testing a service together with a real database.
    
- Testing communication between two microservices.
    
- Testing a repository together with Entity Framework Core.
    
- Testing whether a message consumer correctly processes messages from a queue.
    

Integration tests are useful for detecting problems such as:

- Incorrect database mappings.
    
- Incorrect dependency injection configuration.
    
- Serialization and deserialization problems.
    
- Incorrect communication between services.
    
- Transaction and persistence issues.
    

Unlike unit tests, integration tests may require external resources such as databases, containers, or message brokers.

---

## 5. End-to-End (E2E) Testing

End-to-end testing verifies a complete system workflow from the perspective of a user or external system.

For example, in an e-commerce application:

1. A user logs in.
    
2. The user adds a product to the cart.
    
3. The user completes checkout.
    
4. The system processes the payment.
    
5. The order is created.
    
6. The user receives an order confirmation.
    

E2E testing verifies that the entire workflow works across the relevant system components.

E2E tests are usually slower and more expensive than unit tests.

They may also be more sensitive to environmental issues.

---

## 6. Acceptance Testing

Acceptance testing verifies whether the software satisfies the business requirements and is ready for acceptance by the client or intended users.

Examples:

- A user can successfully register an account.
    
- A customer can complete a purchase.
    
- An administrator can generate a report.
    
- A system satisfies the agreed business rules.
    

Acceptance testing may be performed by:

- Clients.
    
- Product owners.
    
- Business stakeholders.
    
- QA engineers.
    
- End users.
    

Acceptance tests can be manual or automated.

User Acceptance Testing (UAT) is a common form of acceptance testing.

---

## 7. Performance Testing

Performance testing evaluates how a system behaves under different workloads.

It helps us understand:

- Response times.
    
- Throughput.
    
- Resource consumption.
    
- Scalability.
    
- System stability.
    

Common types:

|Type|Description|
|---|---|
|Load testing|Tests the system under an expected workload.|
|Stress testing|Pushes the system beyond its expected capacity.|
|Spike testing|Tests sudden increases or decreases in workload.|
|Endurance testing|Tests the system under sustained load over time.|
|Scalability testing|Evaluates how performance changes as resources or workload increase.|

Example:

We may test whether an API can handle 1,000 concurrent users while maintaining an acceptable response time.

Performance testing is not only about scalability; it also helps identify bottlenecks and resource limitations.

---

## 8. Smoke Testing

Smoke testing is a quick set of tests used to verify that the most important parts of an application are working.

It is commonly performed after a new build or deployment.

Examples:

- The application starts successfully.
    
- The health endpoint responds.
    
- Users can log in.
    
- The main API endpoints respond.
    
- The database connection is working.
    

Smoke tests are not intended to cover every edge case.

Their purpose is to determine whether the build is stable enough for further testing.

---

## 9. Regression Testing

Regression testing verifies that existing functionality continues to work after changes are made to the software.

For example, after modifying the payment module, we may run tests to ensure that:

- Existing payment methods still work.
    
- Orders can still be created.
    
- Discounts are still calculated correctly.
    
- Other unrelated features have not been broken.
    

Regression testing is often automated and performed as part of a CI/CD pipeline.

A regression test is not a separate type of test based on what is being tested; it describes the purpose of the test.

A unit test, integration test, or E2E test can all be regression tests.

---

## 10. UI Testing

UI testing verifies the behavior and appearance of the user interface.

It may include:

- Checking that buttons and forms work correctly.
    
- Verifying that validation messages appear.
    
- Checking navigation between screens.
    
- Verifying that elements are displayed correctly.
    
- Testing responsiveness and accessibility.
    

UI testing can be performed manually or using automation tools.

Examples of UI automation tools include:

- Playwright.
    
- Selenium.
    
- Cypress.
    

UI testing may overlap with E2E testing when the test interacts with the complete application through its user interface.

---

## 11. Production Testing

Production testing refers to testing or verifying software in the live production environment.

It requires special care because real users and real data may be affected.

Examples:

- Checking production health endpoints.
    
- Monitoring application errors.
    
- Performing synthetic transactions.
    
- Verifying that critical workflows are functioning.
    
- Testing a new feature using a limited rollout.
    

Common approaches include:

### Smoke Tests in Production

Run a small set of safe checks after deployment to verify that the application is operational.

### Canary Releases

Release a new version to a small percentage of users before making it available to everyone.

### Synthetic Monitoring

Automated scripts periodically simulate user actions to verify that important workflows are functioning.

### Observability

Monitor logs, metrics, and traces to detect errors and performance problems.

Production testing should avoid destructive actions and must respect real user data.

---

## 12. Other Important Testing Concepts

### 12.1 Static Testing

Static testing examines code or other software artifacts without executing the application.

Examples:

- Code reviews.
    
- Static code analysis.
    
- Compiler warnings.
    
- Linters.
    
- Type checking.
    

Static analysis tools can detect potential bugs, security issues, and code quality problems.

### 12.2 Manual vs. Automated Testing

**Manual testing:** A person executes test cases and verifies the results.

**Automated testing:** Tests are executed by scripts or testing frameworks.

Automation is particularly useful for repetitive tests and regression testing.

Manual testing remains valuable for exploratory testing, usability evaluation, and situations where human judgment is required.

### 12.3 Exploratory Testing

Exploratory testing involves investigating the application without following only predefined test cases.

The tester explores different workflows, inputs, and behaviors to discover unexpected problems.

It is useful for identifying issues that may not have been anticipated during test planning.

### 12.4 Negative Testing

Negative testing verifies that the application behaves correctly when given invalid or unexpected inputs.

Examples:

- Invalid passwords.
    
- Missing required fields.
    
- Unauthorized requests.
    
- Invalid file formats.
    
- Malformed API requests.
    

### 12.5 Security Testing

Security testing evaluates whether the application protects its data and functionality against security vulnerabilities.

Examples:

- Authentication and authorization testing.
    
- Input validation testing.
    
- SQL injection testing.
    
- Cross-site scripting (XSS) testing.
    
- Access control testing.
    
- Dependency vulnerability scanning.
    

Security testing should be performed throughout the development lifecycle.

---

## 13. Testing Levels vs. Testing Types

It is important to distinguish between testing levels and testing types.

### Testing Levels

Testing levels describe the scope of what is being tested.

- Unit testing.
    
- Component testing.
    
- Integration testing.
    
- System testing.
    
- Acceptance testing.
    

### Testing Types / Purposes

Testing types describe what we want to evaluate.

- Functional testing.
    
- Performance testing.
    
- Security testing.
    
- Regression testing.
    
- Smoke testing.
    
- Usability testing.
    
- Compatibility testing.
    

For example, an integration test can also be a regression test.

A smoke test can be an E2E test.

A performance test can evaluate an individual component or the entire system.

These categories are not mutually exclusive.

---

## 14. The Testing Pyramid

The testing pyramid describes a common strategy for distributing automated tests.

```
            /\
           /  \
          / E2E \
         /--------\
        /Integration\
       /--------------\
      /   Unit Tests   \
     /------------------\
```

The general idea is:

- Write many fast unit tests.
    
- Write a smaller number of integration tests.
    
- Write a small number of E2E tests.
    

Unit tests are generally cheaper and faster to execute.

Integration tests verify that components work together.

E2E tests verify important complete workflows.

The exact distribution depends on the application and its architecture.

The pyramid is a guideline, not a strict rule.

---

## 15. Continuous Integration (CI)

Continuous Integration is the practice of automatically building and testing software whenever changes are submitted or integrated.

A typical CI pipeline may perform:

1. Restore dependencies.
    
2. Build the application.
    
3. Run unit tests.
    
4. Run integration tests.
    
5. Generate coverage reports.
    
6. Perform static analysis.
    
7. Build deployment artifacts.
    

Example using .NET:

```
dotnet restore
dotnet build --no-restore
dotnet test --no-build
```

Automated testing helps detect problems early and prevents broken changes from being merged.

---

## 16. Useful .NET Testing Commands

Run all tests:

```
dotnet test
```

Run tests in a specific project:

```
dotnet test MyProject.Tests
```

Run tests with a specific filter:

```
dotnet test --filter "FullyQualifiedName~UserServiceTests"
```

Run tests with coverage collection:

```
dotnet test --collect:"XPlat Code Coverage"
```

Run tests in Release configuration:

```
dotnet test --configuration Release
```

---

## 17. Recommended Testing Practices

- Test behavior, not implementation details.
    
- Prefer testing public interfaces rather than private methods.
    
- Use meaningful test names.
    
- Keep tests independent and deterministic.
    
- Avoid unnecessary mocking.
    
- Test important boundary conditions.
    
- Verify exceptions when they are part of the expected behavior.
    
- Avoid writing tests that only execute code without asserting meaningful results.
    
- Do not aim for 100% coverage at the expense of test quality.
    
- Use integration tests to verify interactions with real infrastructure.
    
- Automate repetitive regression tests.
    
- Run tests as part of the CI pipeline.
    
- Keep tests readable and maintainable.
    

## 18. Key Takeaways

|Concept|Main Purpose|
|---|---|
|Unit testing|Verify individual units of code.|
|Component testing|Verify a component as a separate part of the system.|
|Integration testing|Verify that multiple components work together.|
|E2E testing|Verify complete user workflows.|
|Acceptance testing|Verify business requirements.|
|Performance testing|Evaluate speed, capacity, and resource usage.|
|Smoke testing|Quickly verify that the application is operational.|
|Regression testing|Ensure existing functionality still works after changes.|
|UI testing|Verify the user interface.|
|Production testing|Verify and monitor behavior in the live environment.|
|Static testing|Analyze software without executing it.|
|Security testing|Identify security weaknesses.|
