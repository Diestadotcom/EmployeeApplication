using System;
using System.Collections.Generic;
using System.Windows.Forms;
using EmployeeNamespace;

namespace EmployeeApplication
{
    public partial class frmEmployeeDatabase : Form
    {
        private List<Employee> employeeList = new List<Employee>();
        private BindingSource bs = new BindingSource();

        public frmEmployeeDatabase()
        {
            InitializeComponent();
        }

        private void frmEmployeeDatabase_Load(object sender, EventArgs e)
        {
    
            bs.DataSource = employeeList;
            dtf.DataSource = bs;


            dtf.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dtf.AllowUserToAddRows = false;
            dtf.ReadOnly = true;


            dtf.DefaultCellStyle.BackColor = System.Drawing.Color.White;
            dtf.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            dtf.DefaultCellStyle.SelectionBackColor = System.Drawing.Color.DarkBlue;
            dtf.DefaultCellStyle.SelectionForeColor = System.Drawing.Color.White;
        }

        private void subb_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(empID.Text) ||
                string.IsNullOrWhiteSpace(fname.Text) ||
                string.IsNullOrWhiteSpace(lname.Text) ||
                string.IsNullOrWhiteSpace(pos.Text))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }


            Employee newEmployee = new Employee(
                empID.Text,
                fname.Text,
                lname.Text,
                pos.Text
            );

            employeeList.Add(newEmployee);

 
            bs.ResetBindings(false);

   
            ClearFields();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            ClearFields();
            dtf.ClearSelection();
        }

        private void ClearFields()
        {
            empID.Clear();
            fname.Clear();
            lname.Clear();
            pos.Clear();
            empID.Focus();
        }

        private void empID_TextChanged(object sender, EventArgs e)
        {

        }
    }
}


