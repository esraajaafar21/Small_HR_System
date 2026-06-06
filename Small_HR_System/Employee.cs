using System;
using System.Collections.Generic;
using System.Text;

namespace Small_HR_System
{
    public class Employee
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public Decimal Salary { get; set; }
        public DateTime HireDate { get; set; }
        public bool IsActive { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
    }
}
 