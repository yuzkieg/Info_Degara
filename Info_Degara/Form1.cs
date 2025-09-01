using DatabaseProject;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;
namespace Info_Degara
{
    public partial class Form1 : Form
    {
        DbConnections objdbConnections = new DbConnections();
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string studName = txtName.Text;
            int age = int.Parse(txtAge.Text);
            string address = txtAddress.Text;
            string contact = txtContact.Text;
            if (studName.Equals(""))
            {
                MessageBox.Show("Required Student's Name");
            }
            else if (age.Equals(""))
            {
                MessageBox.Show("Required Student's Age");
            }
            else if (address.Equals(""))
            {
                MessageBox.Show("Required Student's Address");
            }
            else if (contact.Equals(""))
            {
                MessageBox.Show("Required Student's Contact Number");
            }
            else
            {
                SqlCommand insertCommand = new SqlCommand("insert into tbl_studinfo_degara(Name, Age, Address, Contact) values(@studName, @age, @address, @contact)");
            // insertCommand.Parameters.AddWithValue("@ID", ID);
insertCommand.Parameters.AddWithValue("@studName", studName);
                insertCommand.Parameters.AddWithValue("@age", age);
                insertCommand.Parameters.AddWithValue("@address", address);
                insertCommand.Parameters.AddWithValue("@contact", contact);
                int row = objdbConnections.executeQuery(insertCommand);
                if (row == 1)
                {
                    MessageBox.Show("The Record has been Added!");
                    txtName.Text = "";
                    txtAge.Text = "";
                    txtAddress.Text = "";
                    txtContact.Text = "";
                }
            }
        }
    }
}
