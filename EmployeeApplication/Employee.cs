using System;

namespace EmployeeNamespace
{
    public class Employee
    {
 
        public string ID { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Position { get; set; }


        public Employee()
        {
            ID = string.Empty;
            FirstName = string.Empty;
            LastName = string.Empty;
            Position = string.Empty;
        }


        public Employee(string id, string firstName, string lastName, string position)
        {
            ID = id;
            FirstName = firstName;
            LastName = lastName;
            Position = position;
        }
    }
}
