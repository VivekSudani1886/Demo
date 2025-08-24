using System;
using System.Collections.Generic;

namespace LecDemo.ModelsS;

public partial class Employee
{
    public int EmpployeeId { get; set; }

    public string EmployeeName { get; set; } = null!;

    public int? Salary { get; set; }

    public DateTime JoingDate { get; set; }

    public string? Dept { get; set; }
}
