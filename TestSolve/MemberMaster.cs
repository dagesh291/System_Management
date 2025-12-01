using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TestSolve
{
    public partial class MemberMaster : Form
    {
        public MemberMaster()
        {
            InitializeComponent();
        }

        private void label6_Click(object sender, EventArgs e)
        {

        }
        private void mobileno_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, decimal point, and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }


        }
        private void mobileno_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string MemberName = membername.Text;
            string MobileNumber = mobileno.Text;
            DateTime DateOfRegistration = date.Value;
            string PlanName = planname.Text ;
             string City = city.Text;
            string State = state.Text;
            string planName = planname.Text;

  
            string getPlanID = "SELECT PlanID FROM PlanMaster WHERE PlanName = @PlanName";
            SqlCommand cmd1 = new SqlCommand(getPlanID, conn);
            cmd1.Parameters.AddWithValue("@PlanName", planName);

            object result = cmd1.ExecuteScalar();

            if (result == null)
            {
                MessageBox.Show("Invalid Plan Name! PlanID not found.");
                return;
            }

            Guid planID = (Guid)result;

            string query = "INSERT INTO MemberMaster    (MemberName, MobileNumber, DateOfRegistration, PlanName, City, State,PlanID)" +
                           "VALUES   ('" + MemberName + "', '" + MobileNumber + "', '" + DateOfRegistration + "', '" + PlanName + "',  '" + City + "', '" + State + "', '" + planID + "');";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            string selectQuery = "SELECT * FROM MemberMaster";
            SqlCommand selectCmd = new SqlCommand(selectQuery, conn);
            var reder = selectCmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reder);
            dataGridView1.DataSource = dt;
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");
            membername.Text = "";
            mobileno.Text = "";
            date.Text = "";
            planname.Text = "";
            city.Text = "";
            state.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
           
            membername.Text = "";
            mobileno.Text = "";
            date.Text = "";
            planname.Text = "";
            city.Text = "";
            state.Text = "";

        }

        private void planname_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string query = " SELECT PlanName FROM PlanMaster ";
            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader reader = cmd.ExecuteReader();

            // Clear old items
            planname.Items.Clear();

            while (reader.Read())
            {
                planname.Items.Add(reader["PlanName"].ToString());
            }

            reader.Close();
            conn.Close();
        }
    }
}
