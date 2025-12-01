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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TestSolve
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string CompanyName = Name.Text;
            string Tagline = tagline.Text;
            string ContactPerson = contactperson.Text;
            string MobileNumber = mobno.Text;
            string Address = address.Text;
            string City = city.Text;
            string State = state.Text;
            string Email = email.Text;
            string Website = website.Text;
            string checkQuery = "SELECT COUNT(*) FROM CompanyProfile WHERE MobileNumber = '" + MobileNumber + "'";
            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            int count = (int)checkCmd.ExecuteScalar();

            string query;

            if (count > 0)
            {
                // Update
                query =
                    "UPDATE CompanyProfile SET " +
                    "CompanyName = '" + CompanyName + "', " +
                    "Tagline = '" + Tagline + "', " +
                    "ContactPerson = '" + ContactPerson + "', " +
                    "MobileNumber = '" + MobileNumber + "', " +
                    "Address = '" + Address + "', " +
                    "City = '" + City + "', " +
                    "State = '" + State + "', " +
                    "Email = '" + Email + "', " +
                    "Website = '" + Website + "' " +
                    "WHERE MobileNumber = '" + MobileNumber + "'";
            }
            else
            {
                // Insert
                query =
                    "INSERT INTO CompanyProfile (CompanyName, Tagline, ContactPerson, MobileNumber, Address, City, State, Email, Website) " +
                    "VALUES ('" + CompanyName + "', '" + Tagline + "', '" + ContactPerson + "', '" + MobileNumber + "', '" + Address + "', '" + City + "', '" + State + "', '" + Email + "', '" + Website + "')";
            }

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();

          
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");
            Name.Text = "";
            tagline.Text = "";
            contactperson.Text = "";
            mobno.Text = "";
            address.Text = "";
            city.Text = "";
            state.Text = "";
            email.Text = "";
            website.Text = "";

        }

        private void button3_Click(object sender, EventArgs e)
        {
          Name.Text = "";
          tagline.Text = "";
          contactperson.Text = "";
          mobno.Text = "";
          address.Text = "";
          city.Text = "";
           state.Text = "";
           email.Text = "";
          website.Text = "";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string CompanyName = Name.Text;

            string query = "SELECT * FROM CompanyProfile WHERE CompanyName = '" + CompanyName + "';";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())   // <-- IMPORTANT
            {
                tagline.Text = dr["Tagline"].ToString();
                contactperson.Text = dr["ContactPerson"].ToString();
                mobno.Text = dr["MobileNumber"].ToString();
                address.Text = dr["Address"].ToString();
                city.Text = dr["City"].ToString();
                state.Text = dr["State"].ToString();
                email.Text = dr["Email"].ToString();
                website.Text = dr["Website"].ToString();
            }
            else
            {
                MessageBox.Show("No record found.");
            }

            conn.Close();
        }
    }
}
