using Moq;
using SW.Payroll;

namespace SW.Payroll.Tests;

public class SalarySlipProccessingTests
{
    [Fact]
    public void CalculateBasicSalary_ForNullEmployee_ThrowArgumentExecption_Test()
    {
        // Arrange
        Employee employee = null;

        //Act
        var salarySlipProccessor = new SalarySlipProcessor(null);
        // var actual = salarySlipProccessor.CalculateBasicSalary(employee);
        Func<Employee, decimal> func = (e) => salarySlipProccessor.CalculateBasicSalary(e);

        // Assert
        Assert.Throws<ArgumentNullException>(() => func(employee));
    }

    [Fact]
    public void CalculateBasicSalary_ForEmployeeObject_ReturnBasicSalary_Test()
    {
        // Arrange
        var employee = new Employee { Wage = 500m, WorkingDays = 20 };
        // Act
        var salarySlipProccessor = new SalarySlipProcessor(null);
        var actual = salarySlipProccessor.CalculateBasicSalary(employee);
        var expected = 10000m;

        // Assert
        Assert.Equal(actual, expected);
    }

    [Fact]
    public void CalculateTransportationAllowece_EmployeeIsNull_ThrowsArgumentNullException_Test()
    {
        Employee emp = null;

        var salarySlipProccessor = new SalarySlipProcessor(null);
        Func<Employee, decimal> func = (e) =>
            salarySlipProccessor.CalculateTransportationAllowece(e);

        Assert.Throws<ArgumentNullException>(() => func(emp));
    }

    [Fact]
    public void CalculateTransportationAllowece_ForEmployeeWorkPlatformEqualOffice_ReturnsTransportationAllowanceAmount_Constanc_Test()
    {
        var emp = new Employee { WorkPlatform = WorkPlatform.Office };

        var salarySlipProccessor = new SalarySlipProcessor(null);
        var actual = salarySlipProccessor.CalculateTransportationAllowece(emp);
        var expected = 300m;

        Assert.Equal(actual, expected);
    }

    [Fact]
    public void CalculateTransportationAllowece_ForEmployeeWorkPlatformEqualRemote_ReturnsZero_Test()
    {
        var emp = new Employee { WorkPlatform = WorkPlatform.Remote };

        var salarySlipProccessor = new SalarySlipProcessor(null);
        var actual = salarySlipProccessor.CalculateTransportationAllowece(emp);
        var expected = 0m;

        Assert.Equal(actual, expected);
    }

    [Fact]
    public void CalculateTransportationAllowece_ForEmployeeWorkPlatformNOtEqualRemoteNorOffice_ReturnsTransportaionAllowanceAmountOverTow_Test()
    {
        var emp = new Employee { WorkPlatform = WorkPlatform.Hybrid };

        var salarySlipProccessor = new SalarySlipProcessor(null);
        var actual = salarySlipProccessor.CalculateTransportationAllowece(emp);
        var expected = 150m;

        Assert.Equal(actual, expected);
    }

    [Fact]
    public void CalculateDangerPay_ForNullEmployee_ReturnArgumentNullException_Test()
    {
        Employee emp = null;

        var salarySlipProccessor = new SalarySlipProcessor(null);
        Func<Employee, decimal> func = (e) => salarySlipProccessor.CalculateDangerPay(e);

        Assert.Throws<ArgumentNullException>(() => func(emp));
    }

    [Fact]
    public void CalculateDangerPay_ForEmployeeIsDangerTrue_ReturnsDangerAmountConstant_Test()
    {
        var emp = new Employee { IsDanger = true };

        var salarySlipProccessor = new SalarySlipProcessor(null);
        var actual = salarySlipProccessor.CalculateDangerPay(emp);
        var expected = Constants.DangerPayAmount;

        Assert.Equal(actual, expected);
    }

    [Fact]
    public void CalculateDangerPay_ForEmployeeIsDangerFalseAndInDangerZone_ReturnsDangerAmountConstant_Test()
    {
        // Using Mocks
        // Arrange
        var emp = new Employee { IsDanger = false, DutyStation = "Ukraine" };
        var mock = new Mock<IZoneService>();
        var setup = mock.Setup(z => z.IsDangerZone(emp.DutyStation)).Returns(true);

        // Act
        var zoneService = new ZoneService();
        var salarySlipProccessor = new SalarySlipProcessor(mock.Object);
        var actual = salarySlipProccessor.CalculateDangerPay(emp);
        var expected = Constants.DangerPayAmount;

        // Assert
        Assert.Equal(actual, expected);
    }

    [Fact]
    public void CalculateDangerPay_ForEmployeeIsDangerFalseAndNotInDangerZone_ReturnsZero_Test()
    {
        // Arrange
        var emp = new Employee { IsDanger = false, DutyStation = "Ukraine" };
        var mock = new Mock<IZoneService>();
        var setup = mock.Setup(z => z.IsDangerZone(emp.DutyStation)).Returns(false);

        // Act
        var zoneService = new ZoneService();
        var salarySlipProccessor = new SalarySlipProcessor(mock.Object);
        var actual = salarySlipProccessor.CalculateDangerPay(emp);
        var expected = 0m;

        // Assert
        Assert.Equal(actual, expected);
    }

    //     public decimal CalculateDangerPay(Employee employee)
    // {
    //     if (employee is null)
    //         throw new ArgumentNullException(nameof(employee));
    //
    //     if (employee.IsDanger)
    //         return Constants.DangerPayAmount;
    //
    //     var isDangerZone = zoneService.IsDangerZone(employee.DutyStation);
    //
    //     if (isDangerZone)
    //         return Constants.DangerPayAmount;
    //
    //     return 0m;
    // }
    //
}
