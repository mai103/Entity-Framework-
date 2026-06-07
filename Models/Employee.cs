using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_EF.Models
{
    public class Employee
    {
        public int EmployeeID { get; set; }
        public string FName { get; set; }
        public string LName { get; set; }
        public double? Salary { get; set; }
        public int? DepartmentID { get; set; }
        public virtual Department? Department { get; set; }

        // Navigation property: Many-to-Many with Project
        public virtual ICollection<Project> Projects { get; set; } = new List<Project>();
    }
}
