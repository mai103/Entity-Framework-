using FinalProject_EF.Data;
using FinalProject_EF.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace FinalProject_EF
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Automatically creates the database file and tables if they don't exist yet
            using (var db = new ProjectDBContext())
            {
                db.Database.EnsureCreated();
            }
            while (true)
            {
                Console.Clear();
                Console.WriteLine("--- EMPLOYEE / PROJECT MANAGEMENT SYSTEM ---");
                Console.WriteLine("1. Add Menu");
                Console.WriteLine("2. Edit Menu");
                Console.WriteLine("3. Display Menu");
                Console.WriteLine("4. Exit");
                Console.Write("Select an option: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": ShowAddMenu(); break;
                    case "2": ShowEditMenu(); break;
                    case "3": ShowDisplayMenu(); break;
                    case "4": return;
                    default:
                        Console.WriteLine("Invalid option. Press any key to try again...");
                        Console.ReadKey();
                        break;
                }
            }
        }

        //----------------Show Add Menu-----------------
        static void ShowAddMenu()
        {
            Console.Clear();
            Console.WriteLine("--- ADD MENU ---");
            Console.WriteLine("1. Add Employee ");
            Console.WriteLine("2. Add Department");
            Console.WriteLine("3. Add Project");
            Console.Write("Choice: ");
            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1": AddEmployee(); break;
                case "2": AddDepartment(); break;
                case "3": AddProject(); break;
                default:
                    Console.WriteLine("Invalid option. Press any key to try again...");
                    Console.ReadKey();
                    break;
            }
            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        //1- Add Employee
        static void AddEmployee()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Employee ---");

            var e = new Employee();
            Console.Write("Enter First Name: ");
            e.FName = Console.ReadLine();

            Console.Write("Enter Last Name: ");
            e.LName = Console.ReadLine();

            Console.Write("Enter Salary: ");
            string salaryInput = Console.ReadLine();
            if (double.TryParse(salaryInput, out double parsedSalary))
            {
                e.Salary = parsedSalary;
            }
            else
            {
                e.Salary = null;
            }

            using (var db = new ProjectDBContext())
            {
                db.Employees.Add(e);
                db.SaveChanges();
            }
            Console.WriteLine("\nEmployee added successfully!");
        }

        //2- Add Department
        static void AddDepartment()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Department ---");

            var d = new Department();
            Console.Write("Enter Department Name: ");
            d.DepartmentName = Console.ReadLine();

            using (var db = new ProjectDBContext())
            {
                db.Departments.Add(d);
                db.SaveChanges();
            }
            Console.WriteLine("\nDepartment added successfully!");
        }

        //3- Add Project
        static void AddProject()
        {
            Console.Clear();
            Console.WriteLine("--- Add New Project ---");

            var p = new Project();
            Console.Write("Enter Project Name: ");
            p.ProjectName = Console.ReadLine();

            using (var db = new ProjectDBContext())
            {
                db.Projects.Add(p);
                db.SaveChanges();
            }
            Console.WriteLine("\nProject added successfully!");
        }

        //-----------------Show Edit Menu-----------------
        static void ShowEditMenu()
        {
            Console.Clear();
            Console.WriteLine("=== EDIT MENU ===");
            Console.WriteLine("1. Edit Employee Options (Data, Department, or Projects)");
            Console.WriteLine("2. Edit Department Data");
            Console.WriteLine("3. Edit Project Data");
            Console.Write("Choice: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1") EditEmployeeMenu();
            else if (choice == "2") EditDepartmentData();
            else if (choice == "3") EditProjectData();

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        // 1- Employee Sub-Menu Router
        static void EditEmployeeMenu()
        {
            Console.Clear();
            Console.WriteLine("--- Edit Employee Selection ---");

            List<Employee> localList;
            using (var db = new ProjectDBContext())
            {
                localList = db.Employees.ToList();
            }

            if (!localList.Any())
            {
                Console.WriteLine("No employees available to select.");
                return;
            }

            for (int i = 0; i < localList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {localList[i].FName} {localList[i].LName}");
            }

            Console.Write("\nSelect Employee Serial Number: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= localList.Count)
            {
                int selectedEmployeeId = localList[index - 1].EmployeeID;

                Console.Clear();
                Console.WriteLine("--- Employee Operations Sub-Menu ---");
                Console.WriteLine("1. Edit Basic Info (Name / Salary)");
                Console.WriteLine("2. Assign Employee to a Department");
                Console.WriteLine("3. Assign Employee to a Project");
                Console.WriteLine("4. Remove Employee from a Project");
                Console.Write("Choice: ");
                string subChoice = Console.ReadLine() ?? "";

                if (subChoice == "1") EditEmployeeData(selectedEmployeeId);
                else if (subChoice == "2") AssignEmployeeToDepartment(selectedEmployeeId);
                else if (subChoice == "3") AssignEmployeeToProject(selectedEmployeeId);
                else if (subChoice == "4") RemoveEmployeeFromProject(selectedEmployeeId);
            }
        }

        // Edit Employee Data Fields
        static void EditEmployeeData(int employeeId)
        {
            Console.Clear();
            Console.WriteLine("--- Update Employee Fields ---");

            using (var db = new ProjectDBContext())
            {
                var emp = db.Employees.Find(employeeId);
                if (emp == null) return;

                Console.Write($"First Name [{emp.FName}]: ");
                string fName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(fName)) emp.FName = fName;

                Console.Write($"Last Name [{emp.LName}]: ");
                string lName = Console.ReadLine();
                if (!string.IsNullOrWhiteSpace(lName)) emp.LName = lName;

                string currentSalaryText = emp.Salary.HasValue ? emp.Salary.Value.ToString() : "Not Set";
                Console.Write($"Salary [{currentSalaryText}]: ");
                string salInput = Console.ReadLine();
                if (double.TryParse(salInput, out double sal)) emp.Salary = sal;

                db.SaveChanges();
            }
            Console.WriteLine("\nEmployee data updated successfully.");
        }

        // Assign Employee To a Department
        static void AssignEmployeeToDepartment(int employeeId)
        {
            Console.Clear();
            Console.WriteLine("--- Assign Employee to Department ---");

            List<Department> departmentsList;
            using (var db = new ProjectDBContext())
            {
                departmentsList = db.Departments.ToList();
            }

            if (!departmentsList.Any())
            {
                Console.WriteLine("No departments found. Create a department first.");
                return;
            }

            for (int i = 0; i < departmentsList.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {departmentsList[i].DepartmentName}");
            }

            Console.Write("\nSelect Department Serial Number: ");
            if (int.TryParse(Console.ReadLine(), out int dIdx) && dIdx > 0 && dIdx <= departmentsList.Count)
            {
                int targetDepartmentId = departmentsList[dIdx - 1].DepartmentID;

                using (var db = new ProjectDBContext())
                {
                    var emp = db.Employees.Find(employeeId);
                    if (emp != null)
                    {
                        emp.DepartmentID = targetDepartmentId;
                        db.SaveChanges();
                        Console.WriteLine("\nEmployee assigned to department successfully.");
                    }
                }
            }
        }

        // Assign Employee To a Project
        static void AssignEmployeeToProject(int employeeId)
        {
            Console.Clear();
            Console.WriteLine("--- Assign Employee to Project ---");

            List<Project> availableProjects;
            using (var db = new ProjectDBContext())
            {
                availableProjects = db.Projects.ToList();
            }

            if (!availableProjects.Any())
            {
                Console.WriteLine("No projects found. Create a project first.");
                return;
            }

            for (int i = 0; i < availableProjects.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {availableProjects[i].ProjectName}");
            }

            Console.Write("\nSelect Project Number: ");
            if (int.TryParse(Console.ReadLine(), out int pIdx) && pIdx > 0 && pIdx <= availableProjects.Count)
            {
                int targetProjectId = availableProjects[pIdx - 1].ProjectID;

                using (var db = new ProjectDBContext())
                {
                    var emp = db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeID == employeeId);
                    var proj = db.Projects.Find(targetProjectId);

                    if (emp != null && proj != null)
                    {
                        if (!emp.Projects.Any(p => p.ProjectID == targetProjectId))
                        {
                            emp.Projects.Add(proj);
                            db.SaveChanges();
                            Console.WriteLine("\nEmployee assigned to project successfully.");
                        }
                        else
                        {
                            Console.WriteLine("\nEmployee is already assigned to this project.");
                        }
                    }
                }
            }
        }

        // Remove Employee From a Project
        static void RemoveEmployeeFromProject(int employeeId)
        {
            Console.Clear();
            Console.WriteLine("--- Remove Employee From Project ---");

            List<Project> assignedProjects;
            using (var db = new ProjectDBContext())
            {
                var emp = db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeID == employeeId);
                assignedProjects = emp?.Projects.ToList() ?? new List<Project>();
            }

            if (!assignedProjects.Any())
            {
                Console.WriteLine("This employee is not assigned to any projects.");
                return;
            }

            for (int i = 0; i < assignedProjects.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {assignedProjects[i].ProjectName}");
            }

            Console.Write("\nSelect Project Serial Number to Remove: ");
            if (int.TryParse(Console.ReadLine(), out int pIdx) && pIdx > 0 && pIdx <= assignedProjects.Count)
            {
                int targetProjectId = assignedProjects[pIdx - 1].ProjectID;

                using (var db = new ProjectDBContext())
                {
                    var emp = db.Employees.Include(e => e.Projects).FirstOrDefault(e => e.EmployeeID == employeeId);
                    var proj = emp?.Projects.FirstOrDefault(p => p.ProjectID == targetProjectId);

                    if (emp != null && proj != null)
                    {
                        emp.Projects.Remove(proj);
                        db.SaveChanges();
                        Console.WriteLine("\nEmployee removed from project successfully.");
                    }
                }
            }
        }

        //2- Edit Department Data
        static void EditDepartmentData()
        {
            Console.Clear();
            Console.WriteLine("--- Edit Department Name ---");
            using (var db = new ProjectDBContext())
            {
                var list = db.Departments.ToList();
                for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].DepartmentName}");

                Console.Write("\nSelect Department Number: ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= list.Count)
                {
                    Console.Write($"Enter New Name [{list[idx - 1].DepartmentName}]: ");
                    string name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        list[idx - 1].DepartmentName = name;
                        db.SaveChanges();
                        Console.WriteLine("Department updated.");
                    }
                }
            }
        }

        //3- Edit Project Data
        static void EditProjectData()
        {
            Console.Clear();
            Console.WriteLine("--- Edit Project Name ---");
            using (var db = new ProjectDBContext())
            {
                var list = db.Projects.ToList();
                for (int i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].ProjectName}");

                Console.Write("\nSelect Project Number: ");
                if (int.TryParse(Console.ReadLine(), out int idx) && idx > 0 && idx <= list.Count)
                {
                    Console.Write($"Enter New Name [{list[idx - 1].ProjectName}]: ");
                    string name = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        list[idx - 1].ProjectName = name;
                        db.SaveChanges();
                        Console.WriteLine("Project updated.");
                    }
                }
            }
        }

        //---------------Show Display Menu-----------------
        static void ShowDisplayMenu()
        {
            Console.Clear();
            Console.WriteLine("--- DISPLAY MENU ---");
            Console.WriteLine("1. Display Employees");
            Console.WriteLine("2. Display Departments");
            Console.WriteLine("3. Display Projects");
            Console.Write("Choice: ");
            string choice = Console.ReadLine() ?? "";

            if (choice == "1") DisplayEmployees();
            else if (choice == "2") DisplayDepartments();
            else if (choice == "3") DisplayProjects();

            Console.WriteLine("\nPress any key to return...");
            Console.ReadKey();
        }

        //Display Employees
        static void DisplayEmployees()
        {
            Console.Clear();
            Console.WriteLine("=== EMPLOYEES LIST ===");

            using (var db = new ProjectDBContext())
            {
                var list = db.Employees
                             .Include(e => e.Department)
                             .Include(e => e.Projects)
                             .ToList();

                if (!list.Any())
                {
                    Console.WriteLine("No employees found in the database.");
                    return;
                }

                foreach (var item in list)
                {
                    Console.WriteLine($"\nEmployee Name: {item.FName} {item.LName}");
                    Console.WriteLine($"Salary: {(item.Salary.HasValue ? item.Salary.Value.ToString() : "Not Set")}");
                    Console.WriteLine($"Department: {(item.Department != null ? item.Department.DepartmentName : "None Assigned")}");

                    if (item.Projects.Any())
                    {
                        var projectNames = item.Projects.Select(p => p.ProjectName);
                        Console.WriteLine($"Projects: {string.Join(", ", projectNames)}");
                    }
                    else
                    {
                        Console.WriteLine("Projects: None Assigned");
                    }
                    Console.WriteLine(new string('-', 40));
                }
            }
        }

        //Display Departments 
        static void DisplayDepartments()
        {
            Console.Clear();
            Console.WriteLine("--- DEPARTMENTS LIST ---");

            using (var db = new ProjectDBContext())
            {
                var list = db.Departments
                             .Include(d => d.Employees)
                             .ToList();

                if (!list.Any())
                {
                    Console.WriteLine("No departments found in the database.");
                    return;
                }

                foreach (var item in list)
                {
                    Console.WriteLine($"\nDepartment Name: {item.DepartmentName}");

                    if (item.Employees.Any())
                    {
                        var employeeNames = item.Employees.Select(e => $"{e.FName} {e.LName}");
                        Console.WriteLine($"Employees inside: {string.Join(", ", employeeNames)}");
                    }
                    else
                    {
                        Console.WriteLine("Employees inside: None");
                    }
                    Console.WriteLine(new string('-', 40));
                }
            }
        }

        //Display Projects
        static void DisplayProjects()
        {
            Console.Clear();
            Console.WriteLine("--- PROJECTS LIST ---");

            using (var db = new ProjectDBContext())
            {
                var list = db.Projects
                             .Include(p => p.Employees)
                             .ToList();

                if (!list.Any())
                {
                    Console.WriteLine("No projects found in the database.");
                    return;
                }

                foreach (var item in list)
                {
                    Console.WriteLine($"\nProject Name: {item.ProjectName}");

                    if (item.Employees.Any())
                    {
                        var memberNames = item.Employees.Select(e => $"{e.FName} {e.LName}");
                        Console.WriteLine($"Team Members: {string.Join(", ", memberNames)}");
                    }
                    else
                    {
                        Console.WriteLine("Team Members: None Assigned");
                    }
                    Console.WriteLine(new string('-', 40));
                }
            }
        }
    }
}