using System.Globalization;
using BlazorTest.Shared;

namespace SamplesDotnet.Tests;

/// <summary>blazorの入力チェック</summary>
[TestClass]
public class EmployeeTests
{
    private static Employee Create(Action<Employee>? change = null)
    {
        var employee = new Employee { Code = "6", Name = "abe", BirthdayText = "2011/01/17", SalaryText = "3000000" };
        change?.Invoke(employee);
        return employee;
    }

    [TestMethod]
    public void 正しい入力はエラーにならず値が変換される()
    {
        var employee = Create();

        Assert.IsTrue(employee.Validation(), string.Join(", ", employee.ErrorMessage.Values));
        Assert.AreEqual("000006", employee.Code);
        Assert.AreEqual(new DateTime(2011, 1, 17), employee.Birthday);
        Assert.AreEqual(3000000, employee.Salary);
    }

    [TestMethod]
    [DataRow(nameof(Employee.Code), "abc")]
    [DataRow(nameof(Employee.Code), "-1")]
    [DataRow(nameof(Employee.Code), "+1")]
    [DataRow(nameof(Employee.Code), "")]
    [DataRow(nameof(Employee.Code), null)]
    [DataRow(nameof(Employee.Name), "")]
    [DataRow(nameof(Employee.Name), null)]
    [DataRow(nameof(Employee.Name), "1234567890123")]
    [DataRow(nameof(Employee.BirthdayText), "2011/13/45")]
    [DataRow(nameof(Employee.BirthdayText), "2999/01/01")]
    [DataRow(nameof(Employee.BirthdayText), null)]
    [DataRow(nameof(Employee.SalaryText), "abc")]
    [DataRow(nameof(Employee.SalaryText), "4000001")]
    [DataRow(nameof(Employee.SalaryText), "5000000.0")]
    [DataRow(nameof(Employee.SalaryText), "99999999999")]
    [DataRow(nameof(Employee.SalaryText), null)]
    public void 誤った入力は該当する項目のエラーになる(string property, string? value)
    {
        var employee = Create(e => typeof(Employee).GetProperty(property)!.SetValue(e, value));

        Assert.IsFalse(employee.Validation());
        Assert.IsFalse(employee.IsValid(property));
        CollectionAssert.AreEqual(new[] { property }, employee.ErrorMessage.Keys.ToArray());
    }

    [TestMethod]
    [DataRow("en-US")]
    [DataRow("de-DE")]
    [DataRow("ja-JP")]
    public void 年収は言語の設定に関係なく同じ値になる(string culture)
    {
        var current = CultureInfo.CurrentCulture;
        CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
        try
        {
            var employee = Create(e => e.SalaryText = "100.0");
            Assert.IsTrue(employee.Validation(), string.Join(", ", employee.ErrorMessage.Values));
            Assert.AreEqual(100, employee.Salary);
        }
        finally
        {
            CultureInfo.CurrentCulture = current;
        }
    }

    [TestMethod]
    public void 年齢は誕生日を迎えるまで増えない()
    {
        var today = DateTime.Today;

        Assert.AreEqual(20, new Employee { Birthday = today.AddYears(-20) }.Age);
        Assert.AreEqual(19, new Employee { Birthday = today.AddYears(-20).AddDays(1) }.Age);
    }
}
