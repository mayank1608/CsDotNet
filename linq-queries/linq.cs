// Online C# compiler (editor) for free
// Write and run C# online using this editor.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Collections;
using System.Text;
// using System.Text.Json;

public class Employee
{
    public int EmployeeId { get; set; }
    public string Name { get; set; }
    public int DepartmentId { get; set; }
    public decimal Salary { get; set; }
}

public class Department
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; }
}

public class HelloWorld {
    public static void Main(string[] args) {
        List<Employee> employees = new()
									{
										new Employee{ EmployeeId=1, Name="John", DepartmentId=1, Salary=50000 },
										new Employee{ EmployeeId=2, Name="Mary", DepartmentId=2, Salary=70000 },
										new Employee{ EmployeeId=3, Name="David", DepartmentId=1, Salary=90000 },
										new Employee{ EmployeeId=4, Name="Sara", DepartmentId=3, Salary=60000 }
									};
		var departments = new List<Department>
							{
								new Department{DepartmentId=1,DepartmentName="IT"},
								new Department{DepartmentId=2,DepartmentName="HR"},
								new Department{DepartmentId=3,DepartmentName="Finance"}
							};
		
		
		// LINQ provides many methods for querying, filtering, sorting, grouping, and aggregating data from collections.
		// Where(): Filters elements based on a condition.
		// Select(): Projects each element into a new form.
		// OrderBy(): Sorts elements in ascending order.
		// FirstOrDefault(): Returns the first matching element or the default value.
		// Any(): Checks whether at least one element satisfies a condition
		// Count(): Returns the number of elements.
		// GroupBy(): Groups elements based on a specified key.
		// Join(): Combines elements from two sequences based on matching keys.
		
        var result = employees.ToList();
        // var result1 = employees
        //     .Where(e => e.Salary > 60000)
        //     .OrderBy(e => e.Name);

        // var result1 = employees.First(); // return 1st record

        // var result1 = employees.First(e => e.EmployeeId == 2); // return emp with id 2
        
        // var result1 = employees.First(e => e.EmployeeId == 100); // return exception
        
        // var result1 = employees.FirstOrDefault(e => e.EmployeeId == 100); // return null

        // var result1 = employees.OrderBy(e => e.Salary);
        
        // var result1 = employees.OrderByDescending(e => e.Salary);
		
        var result1 = employees.OrderBy(e => e.DepartmentId).ThenBy(e => e.Name); // SQL: ORDER BY DepartmentId, Name

        foreach(var emp in result)
		{
			Console.WriteLine(
				$"{emp.EmployeeId} | {emp.Name} | {emp.DepartmentId} | {emp.Salary}" 
			);
		}
		
		Console.WriteLine("\n");
			
        foreach(var emp in result1)
		{
			Console.WriteLine(
				$"{emp.EmployeeId} | {emp.Name} | {emp.DepartmentId} | {emp.Salary}"
			);
		}

        Console.WriteLine("\n");
        
        // int count = employees.Count(); // 4
        
        int count = employees.Count(e => e.Salary > 60000); // 2

        Console.WriteLine(
				$"{count}"
			);
        
        bool exists = employees.Any(e => e.Salary > 100000); // False
		Console.WriteLine(
			$"{exists}"
		);
        bool result2 =  employees.All(e => e.Salary > 40000); // True
        Console.WriteLine(
				$"{result2}"
		);
        
        var totalSalary = employees.Sum(e => e.Salary); //270000
        Console.WriteLine(
			$"{totalSalary}"
		);
			
		var avgSalary = employees.Average(e => e.Salary);
		Console.WriteLine(
			$"{avgSalary}"
		);
			
		var minSalary = employees.Min(e => e.Salary);
		Console.WriteLine(
			$"{minSalary}"
		);
		
		var maxSalary = employees.Max(e => e.Salary);
		Console.WriteLine(
			$"{maxSalary}"
		);
		
		// EmployeeCount in each department
		// SELECT DepartmentId,
        // COUNT(*)
		// FROM Employees
		// GROUP BY DepartmentId
		 
		var result3 = employees.GroupBy(e => e.DepartmentId)
					 .Select(g => new
					 {
						 DepartmentId = g.Key,
						 EmployeeCount = g.Count()
					 });
		result3.ToList();
		foreach(var grp in result3)
        {
            Console.WriteLine(
                $"Department: {grp.DepartmentId} | Employees: {grp.EmployeeCount}"
            );
        }
		
		// second highest salary
		// SELECT MAX(Salary)
		// FROM Employees
		// WHERE Salary <
		// (
			// SELECT MAX(Salary)
			// FROM Employees
		// );
		
		// WITH SalaryRank AS
			// (
				// SELECT *,
					   // DENSE_RANK() OVER(ORDER BY Salary DESC) AS SalaryRank
				// FROM Employees
			// )
			// SELECT *
			// FROM SalaryRank
			// WHERE SalaryRank = 2;
		
		var secondHighestSalary = employees
                                    .Select(e => e.Salary)
                                    .Distinct()
                                    .OrderByDescending(s => s)
                                    .Skip(1)
                                    .FirstOrDefault();
									
		var secondHighest = employees
							.Select(e => e.Salary)
							.Distinct()
							.OrderByDescending(s => s)
							.ElementAt(1);
        
        Console.WriteLine(
                $"secondHighestSalary: {secondHighestSalary}"
        );
        
        var secondHighestSalaryEmp = employees
                                    .Where(e => e.Salary == secondHighestSalary);
        
        foreach(var emp in secondHighestSalaryEmp)
        {
            Console.WriteLine($"{emp.Name} - {emp.Salary}");
        }
		
		
		// Inner Join
		
		// SELECT e.Name,d.DepartmentName
		// FROM Employees e
		// INNER JOIN Departments d
		// ON e.DepartmentId=d.DepartmentId
		
		// Query Syntax
		var result4 =
			from e in employees
			join d in departments
			on e.DepartmentId equals d.DepartmentId
			select new
			{
				e.Name,
				d.DepartmentName
			};
		result4.ToList(); //  
		foreach(var emp in result4)
        {
            Console.WriteLine($"{emp.Name} - {emp.DepartmentName}");
        }
		
		// Method Syntax
		var result5 =
			employees.Join(
				departments,
				e => e.DepartmentId,
				d => d.DepartmentId,
				(e,d) => new
				{
					e.Name,
					d.DepartmentName
				});
			}
}