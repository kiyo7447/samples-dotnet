using BlazorTest.Shared;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BlazorTest.Server.Controllers
{
    [Route("api/[controller]")]
    public class EmployeesController : Controller
    {
        private readonly EmployeeStore store;

        public EmployeesController(EmployeeStore store) => this.store = store;

        private static string[] Summaries = new[]
        {
            "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
        };

        [HttpGet("[action]")]
        public IEnumerable<Employee> GetEmployees()
        {
            var rng = new Random();
            //Thread.Sleep(10000);
            return Enumerable.Range(1, 5).Select(index => new Employee
            {
                Id = index,
                Birthday = DateTime.Today.AddYears(-20 - index),
                Name = rng.Next(-20, 55).ToString()
            });
        }

        //get api/Employee/Get
        [HttpGet("[action]")]
        public async Task<IEnumerable<Employee>> Get()
        {
			await Task.Delay(1000);
            return store.GetAll();
        }
       
        //get api/Employee/Get/000001
        [HttpGet("[action]/{code}")]
        public ActionResult<Employee> Get(string code)
        {
            var employee = store.Get(code);
            return employee is null ? NotFound() : employee;
        }

        [HttpPost("[action]")]
        public async Task<ActionResult<IEnumerable<Employee>>> Update([FromBody] List<Employee> employees)
        {
            if (employees is null || employees.Count == 0 || employees.Contains(null))
            {
                return BadRequest("従業員を1件以上指定してください。");
            }

            //エラーはサーバーで調べ直す。送られた値がnullでも動くように、空の辞書を用意する。
            employees.ForEach(e => e.ErrorMessage ??= new Dictionary<string, string>());

            //氏名や生年月日などの個人情報は、ログに出力しない。
#if true
            //DB以外の入力チェック（サーバ版）
            Debug.WriteLine("サーバの入力チェックを実施します。");
            employees.All(e => {
                e.ErrorMessage.Clear();
                e.Validation();
                return true;
            });
            Debug.WriteLine("サーバの入力チェックを実施しました。");

            //サーバエラーの証拠を入れる。そうしないとどっちで動いていたのかわからない。
            employees.All(e =>
            {
                Dictionary<string, string> em = new Dictionary<string, string>(); 
                foreach (var (key, value) in e.ErrorMessage)
                {
                    em[key] = value + "（サーバチェック）";
                }
                e.ErrorMessage = em;
                //e.ErrorMessage.Keys.All(k =>
                //{
                //    e.ErrorMessage[k] = e.ErrorMessage[k] + "（サーバ）";
                //    return true;
                //});
                /*
                 * System.InvalidOperationException: 'Collection was modified; enumeration operation may not execute.'
                 */
                return true;
            });


            await Task.Delay(400);

			//1件でもエラーがあれば、何も保存しない。
			if (employees.All(e => e.IsValid()))
			{
				store.Save(employees);
			}

			return employees;
#else
            return Enumerable.Range(1, 3).Select(index => new Employee {
                Id = index,
                Code = $"{index:D6}",
                Name = "hogehoge",
                Birthday = DateTime.Now.AddYears(-7)
            });
#endif
        }
    }
}
