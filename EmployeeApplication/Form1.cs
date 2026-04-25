using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using EmployeeNamespace;
namespace EmployeeApplication
{
        public partial class frmEmployeeDatabase : Form
        {

            private List<Employee> employeeList = new List<Employee>();

            public frmEmployeeDatabase()
            {
                InitializeComponent();
            }


              
            private void button3_Click(object sender, EventArgs e)
            {
            empID.Clear();
            fname.Clear();
            lname.Clear();
            pos.Clear();
            empID.Focus();
            dtf.ClearSelection();
            }

        private void subb_Click(object sender, EventArgs e)
        {
            Employee newEmployee = new Employee(
                  empID.Text,
                  fname.Text,
                  lname.Text,
                  pos.Text

              );

            employeeList.Add(newEmployee);

            dtf.DataSource = null;
            dtf.DataSource = employeeList;


        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {

        }

        private void empID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

    
