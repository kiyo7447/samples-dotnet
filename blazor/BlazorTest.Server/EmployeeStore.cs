using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using BlazorTest.Shared;

namespace BlazorTest.Server
{
    /// <summary>
    /// 従業員の保存先。サンプルのため、メモリーに保存する（サーバーを再起動すると、最初のデータに戻る）。
    /// </summary>
    public class EmployeeStore
    {
        private readonly object gate = new object();
        private readonly SortedDictionary<string, Employee> employees = new SortedDictionary<string, Employee>();

        public EmployeeStore()
        {
            Save(new[]
            {
                Create("000001", "山田 太郎", "1990-04-01", "3000000"),
                Create("000002", "佐藤 花子", "1985-12-24", "3500000"),
                Create("000003", "鈴木 一郎", "2000-02-29", "2500000"),
            });
        }

        public List<Employee> GetAll()
        {
            lock (gate)
            {
                return employees.Values.Select(Copy).ToList();
            }
        }

        /// <summary>従業員を返す。いないときはnullを返す。</summary>
        public Employee Get(string code)
        {
            lock (gate)
            {
                return employees.TryGetValue(code, out var employee) ? Copy(employee) : null;
            }
        }

        /// <summary>従業員コードが同じ従業員を更新する。いないときは追加する。IDは、ここで決めて引数に設定する。</summary>
        public void Save(IEnumerable<Employee> changed)
        {
            lock (gate)
            {
                foreach (var employee in changed)
                {
                    employee.Id = employees.TryGetValue(employee.Code, out var current) ? current.Id : employees.Count + 1;
                    employees[employee.Code] = Copy(employee);
                }
            }
        }

        private static Employee Create(string code, string name, string birthday, string salary)
        {
            var employee = new Employee { Code = code, Name = name, BirthdayText = birthday, SalaryText = salary };
            employee.Validation();
            return employee;
        }

        // 渡した後や受け取った後に変更されても、保存した内容が変わらないようにする。
        private static Employee Copy(Employee e) => new Employee
        {
            Id = e.Id,
            Code = e.Code,
            Name = e.Name,
            // 画面のtype="date"の入力欄は、この形式でないと空になる。
            BirthdayText = e.Birthday.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
            Birthday = e.Birthday,
            SalaryText = e.SalaryText,
            Salary = e.Salary,
        };
    }
}
