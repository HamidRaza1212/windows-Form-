using  Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Drawing;
namespace Student_Registration_form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string regid = textBox1.Text;
            string name = textBox2.Text;
            string fname = textBox3.Text;
            string cnic = textBox4.Text;
            string gender = comboBox1.SelectedItem?.ToString();
            DateTime dob = dateTimePicker1.Value;
            DateOnly dob1 = DateOnly.FromDateTime(dob);

            string address = textBox5.Text;
            string degreeprogram = comboBox2.SelectedItem?.ToString();
            string matricgrade = textBox6.Text;
            string intergrade = textBox7.Text;

            if (string.IsNullOrEmpty(regid) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(cnic) || string.IsNullOrEmpty(gender) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(degreeprogram) || string.IsNullOrEmpty(matricgrade) || string.IsNullOrEmpty(intergrade))
            {
                MessageBox.Show("Please act sincere and fill all the fields ");
                return;
            }

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-SS3E3CR\\SQLEXPRESS;Initial Catalog=Student_Management_System;Integrated Security=True;Trust Server Certificate=True");

            conn.Open();

            string query = "Insert into Students(RegId,Name,Father_Name,CNIC,Gender,DOB,Address,Degree_Program,Matric_Grade,Inter_Grade)" + "Values('" + regid + "','" + name + "','" + fname + "','" + cnic + "','" + gender + "','" + dob1 + "','" + address + "','" + degreeprogram + "','" + matricgrade + "','" + intergrade + "')";

            try
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Inserted Sucessfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            conn.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string regid = textBox1.Text;
            string name = textBox2.Text;
            string fname = textBox3.Text;
            string cnic = textBox4.Text;
            string gender = comboBox1.SelectedItem?.ToString();
            DateTime dob = dateTimePicker1.Value;
            DateOnly dob1 = DateOnly.FromDateTime(dob);

            string address = textBox5.Text;
            string degreeprogram = comboBox2.SelectedItem?.ToString();
            string matricgrade = textBox6.Text;
            string intergrade = textBox7.Text;

            if (string.IsNullOrEmpty(regid) || string.IsNullOrEmpty(name) || string.IsNullOrEmpty(fname) || string.IsNullOrEmpty(cnic) || string.IsNullOrEmpty(gender) || string.IsNullOrEmpty(address) || string.IsNullOrEmpty(degreeprogram) || string.IsNullOrEmpty(matricgrade) || string.IsNullOrEmpty(intergrade))
            {
                MessageBox.Show("Please act sincere and fill all the fields ");
                return;
            }

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-SS3E3CR\\SQLEXPRESS;Initial Catalog=Student_Management_System;Integrated Security=True;Trust Server Certificate=True");

            conn.Open();

            try
            {
                string check = "Select count(*) from Students where RegId=" + regid;

                SqlCommand checkcmd = new SqlCommand(check, conn);
                int count = (int)checkcmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("No record Found for such RegId");
                    return;
                }

                string query = "Update Students SET " + "Name='" + name + "'," + "Father_Name='" + fname + "'," + "CNIC='" + cnic + "'," + "Gender='" + gender + "'," + "DOB='" + dob1 + "'," + "Address='" + address + "'," + "Degree_Program='" + degreeprogram + "'," + "Matric_Grade='" + matricgrade + "'," + "Inter_Grade='" + intergrade + "'" + "WHERE RegId = " + regid;
                SqlCommand cmd = new SqlCommand(query, conn);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Student Upadated Successfully");

                }
                else
                {
                    MessageBox.Show("Updated Failed!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string regid = textBox1.Text;

            if (string.IsNullOrEmpty(regid))
            {
                MessageBox.Show("Please enter the Registration ID to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show("Are you sure you want to delete this student record?", "Confirm Deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm == DialogResult.No)
            {
                MessageBox.Show("Deletion cancelled.");
                return;
            }

            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-SS3E3CR\\SQLEXPRESS;Initial Catalog=Student_Management_System;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                string check = "Select count(*) from Students where RegId=" + regid;
                SqlCommand checkcmd = new SqlCommand(check, conn);
                int count = (int)checkcmd.ExecuteScalar();

                if (count == 0)
                {
                    MessageBox.Show("No record found for such RegId.");
                    return;
                }

                string query = "Delete from Students where RegId=" + regid;
                SqlCommand cmd = new SqlCommand(query, conn);
                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("Student record deleted successfully!");
                }
                else
                {
                    MessageBox.Show("Deletion failed. Please try again.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {
            SqlConnection conn = new SqlConnection("Data Source=DESKTOP-SS3E3CR\\SQLEXPRESS;Initial Catalog=Student_Management_System;Integrated Security=True;Trust Server Certificate=True");

            try
            {
                conn.Open();

                // SQL query to select all student records
                string query = "Select * from Students";

                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Bind data to DataGridView
                dataGridView1.DataSource = dt;

                MessageBox.Show("All student records loaded successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}