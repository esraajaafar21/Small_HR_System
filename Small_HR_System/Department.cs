using System;
using System.Collections.Generic;
using System.Text;

namespace Small_HR_System
{
    public class Department
    {
        public int ID {  get; set; }
        public string Name { get; set; }
        public ICollection<Employee> Employees { get; set; }
        
    }
}
