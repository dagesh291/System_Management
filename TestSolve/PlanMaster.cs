using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TestSolve
{
    public partial class PlanMaster : Form
    {           
        public PlanMaster()
        {
            InitializeComponent();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string PlanName = planname.Text;
            string Description = description.Text;
             string GSTType = inclusiveexclusive.Text ;
            //string TotalTime = totaltime.Text;
            decimal MRP = decimal.Parse(mrp.Text);
            decimal GSTPercent = decimal.Parse(percentage.Text);
            string checkQuery = "SELECT COUNT(*) FROM PlanMaster WHERE PlanName = '" + PlanName + "'";
            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            int count = (int)checkCmd.ExecuteScalar();

            string query;

            if (count > 0)
            {
                  query =
                         "UPDATE PlanMaster SET " +
                         "PlanName = '" + PlanName + "', " +
                         "Description = '" + Description + "', " +
                         "MRP = " + MRP + ", " +
                         "GSTType = '" + GSTType + "', " +
                         "GSTPercent = " + GSTPercent + " " +
                         "WHERE PlanName = '" + PlanName + "'";
            }
            else
            {


                  query = "INSERT INTO PlanMaster    (PlanName, Description, MRP, GSTType, GSTPercent)" +
                           "VALUES   ('" + PlanName + "', '" + Description + "', '" + MRP + "', '" + GSTType + "', '" + GSTPercent + "');";
            }
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            string selectQuery = "SELECT * FROM PlanMaster";
            SqlCommand selectCmd = new SqlCommand(selectQuery, conn);
            var reder = selectCmd.ExecuteReader();
            DataTable dt = new DataTable();

            dt.Load(reder);
            dataGridView1.DataSource = dt;
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");
            planname.Text = "";
            description.Text = "";
            inclusiveexclusive.Text = "";
            mrp.Text = "";
            percentage.Text = "";
        }
        private void mrp_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, decimal point, and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }

          
        }

        private void mrp_TextChanged(object sender, EventArgs e)
        {
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            
            planname.Text = "";
            description.Text = "";
            inclusiveexclusive.Text = "";
            mrp.Text = "";
            percentage.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string PlanName = planname.Text;

            string query = "DELETE FROM PlanMaster WHERE PlanName = '" + PlanName + "';";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            MessageBox.Show("Record Deleted.");
            planname.Text = "";
            description.Text = "";
            inclusiveexclusive.Text = "";
            mrp.Text = "";
            percentage.Text = "";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string PlanName = planname.Text;

            string query = "SELECT * FROM PlanMaster WHERE PlanName = '" + PlanName + "';";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                planname.Text = dr["PlanName"].ToString();
                description.Text = dr["Description"].ToString();
                inclusiveexclusive.Text = dr["GSTType"].ToString();
                mrp.Text = dr["MRP"].ToString();
                percentage.Text = dr["GSTPercent"].ToString();

            }
            else
            {
                MessageBox.Show("No record found.");
            }

            conn.Close();
        }
    }
}
