using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace EmployeeNamespace
{
    public class Employee
    {

        private string empID;
        private string fname;
        private string lname;
        private string pos;



        public Employee()
        {
            this.empID = "";
            this.fname = "";
            this.lname = "";
            this.pos = "";


        }


        public Employee(string id, string fName, string lName, string pos)
        {
            this.empID = id;
            this.fname = fName;
            this.lname = lName;
            this.pos = pos;

        }

        public string ID
        {
            get { return this.empID; }
            set { this.empID = value; }
        }

        public string FirstName
        {
            get { return this.fname; }
            set { this.fname = value; }
        }

        public string LastName
        {
            get { return this.lname; }
            set { this.lname = value; }
        }

        public string Position
        {
            get { return this.pos; }
            set { this.pos = value; }
        }
    }
}
