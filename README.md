# 1. Unit testing
- testing indicidual functions and method of the component / module
- we use unit testing framewroks
	- xunit in .net
	- phpunit in laravel (php composer)
- naming conventions in .net
	- for the current project we create another project in the same solution callend {projectName}.Tests
	- for the files , we take each class and create a file that tests that class {classfileName}Tests
	- for the methods inside the class in test we name it like this `Method_Scenario_Outcome`
	- we follow `AAA` pattern (Arrange - Act - Assert)
	- we can test the consturctor , but if it's just doing assigment for the data we just skip it

## Notes 
- in unit tests we must cover all branches of the function
- to test a function throwing exception or not , we make an anonymous function (lambda) or deligate (in .net) that points to this function , and in assertion we assert that this function will throw an exception of type x when we call that lambda / deligate `see SalarySlip processing for examples`.
- when testing a class that has another dependency , we can then MOCK that depedency , Mock = fake it , there's alos frameworks for that.
- if the method being test is private , we use reflection to reflect it and test it
- we can combine multible scinarios in one test function 
	- we can use `[Theory]` and `[InlineData]` to mark this test as a theory we pass the parameters to the function param and the test data with inlineData attribute
	```c#
	
    [Theory]
    [InlineData("Issue #1", Priority.Urgent, Category.Software, "2000-10-10", "SW-2000-U-ABC01234")]
    [InlineData("issue #1", Priority.Low, Category.Software, "2022-10-10", "SW-2022-L-ABCD1234")]
    [InlineData("issue #1", Priority.Low, Category.UnKnown, "2018-10-10", "NA-2018-L-ABCD1234")]
    [InlineData("issue #1", Priority.Low, Category.Hardware, "1992-10-10", "HW-1992-L-ABCD1234")]
    [InlineData("issue #1", Priority.Medium, Category.Hardware, "2003-10-10", "HW-2003-M-ABCD1234")]
    [InlineData("issue #1", Priority.High, Category.Hardware, "2015-10-10", "HW-2015-H-ABCD1234")]
    [InlineData("issue #1", Priority.Urgent, Category.Hardware, "1980-10-10", "HW-1980-U-ABCD1234")]
    public void GenerateKey_WithValidIssueProperties_ReturnsExpectedKey(
        string desc,
        Priority priority,
        Category cat,
        string createdAt,
        string expected
    )
    {
        var sut = new Issue(desc, priority, cat, DateTime.Parse(createdAt));

        MethodInfo methodInfo = typeof(Issue).GetMethod(
            "GenerateKey",
            BindingFlags.NonPublic | BindingFlags.Instance
        );

        var actual = methodInfo.Invoke(sut, null).ToString();

        Assert.Equal(expected.Substring(0, 10), actual.Substring(0, 10));
    }
	```
	- we can also check for unit test coverage just like 'Coverlet.console' tool in .net
	- search for it for your own framework
### Reflection
- the ability of a program to to inspect information about itself while it is running.
You can ask the program:
- What methods does this class have?
- What properties does it contain?
- What is the type of this object?
- Does this method have a specific attribute?
- Can I invoke a method by its name?-

- in .NET we have `System.Reflection` namespace
```c#
MethodInfo[] methods = type.GetMethods(
    BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly
);
```
- calling methods in reflection
```c#
var service = new UserService();

Type type = typeof(UserService);

MethodInfo? method = type.GetMethod("CreateUser");

method?.Invoke(service, null);
```


# 2. Component testing
- testing individual components of larger modules i.e cart of amazon
# 3. Integration testing
- testing different modules / third-party behaviour with my system
# 4. End-to-end testing (e2e)
- testing the system as a normal user , scans the full enviroment a-z as a normal user
# 5. Acceptance testing
- testing for business requirements to deliver the software to the client / user
# 6. Performance testing
- testing for the sake of scalability and system performance and benchmarketing
# 7. Smoke testing
- testing fastly the application to see if it's work under the normal usage , no edge cases
# 8. Regression testing
- testing piece of software multiple times
# 9 UI testing
- QA interact with GUI 
# 10. Production testing
- testing the sofwtare on production.

