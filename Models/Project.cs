using System;
using System.Collections.Generic;
using System.Text;

namespace FinalProject_EF.Models
{
    public class Project
    {
        public int ProjectID { get; set; }
        public string ProjectName { get; set; }

        // Navigation property: Many-to-Many with Employee
        public virtual ICollection<Employee> Employees { get; set; } = new List<Employee>();
    }

}
