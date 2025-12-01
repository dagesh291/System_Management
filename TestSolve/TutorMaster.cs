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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace TestSolve
{
    public partial class TutorMaster : Form
    {
        public TutorMaster()
        {
            InitializeComponent();
        }

        private void TutorMaster_Load(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string TutorName = tutorname.Text;
            string MobileNumber = mobileno.Text;
            string Address = address.Text;
            string City = city.Text ;
            string State = state.Text ;
            string Remark = remark.Text ;
            string Experience = experience.Text;
            string WorkingHours = workinghours.Text ;
            string ShiftName = shiftname.Text;
            //string TotalTime = totaltime.Text;
            string checkQuery = "SELECT COUNT(*) FROM TutorMaster WHERE MobileNumber = '" + MobileNumber + "'";
            SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
            int count = (int)checkCmd.ExecuteScalar();

            string query;

            if (count > 0)
            {
                // Update
                query =
                    "UPDATE TutorMaster SET " +
                    "TutorName = '" + TutorName + "', " +
                    "MobileNumber = '" + MobileNumber + "', " +
                    "Address = '" + Address + "', " +
                    "City = '" + City + "', " +
                    "State = '" + State + "', " +
                    "Remark = '" + Remark + "', " +
                    "Experience = '" + Experience + "', " +
                    "WorkingHours = '" + WorkingHours + "', " +
                    "ShiftName = '" + ShiftName + "' " +
                    "WHERE MobileNumber = '" + MobileNumber + "'";
            }
            else
            {

               query = "INSERT INTO TutorMaster    (TutorName, MobileNumber, Address, City, State,Remark,Experience,WorkingHours,ShiftName)" +
                           "VALUES   ('" + TutorName + "', '" + MobileNumber + "', '" + Address + "', '" + City + "', '" + State + "', '" + Remark + "', '" + Experience + "', '" + WorkingHours + "', '" + ShiftName + "');";
            }

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            string selectQuery = "SELECT * FROM TutorMaster";
            SqlCommand selectCmd = new SqlCommand(selectQuery, conn);
            var reder = selectCmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reder);
            dataGridView1.DataSource = dt;
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");
            tutorname.Text = "";
            mobileno.Text = "";
            address.Text = "";
            city.Text = "";
            state.Text = "";
            remark.Text = "";
            experience.Text = "";
            workinghours.Text = "";
            shiftname.Text = "";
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

        private void button2_Click(object sender, EventArgs e)
        {
             tutorname.Text="";
             mobileno.Text = "";
             address.Text = "";
             city.Text = "";
             state.Text = "";
             remark.Text = "";
             experience.Text = "";
             workinghours.Text = "";
             shiftname.Text = "";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string TutorName = tutorname.Text;

            string query = "SELECT * FROM TutorMaster WHERE TutorName = '" + TutorName + "';";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())    
            {
                mobileno.Text = dr["MobileNumber"].ToString();
                address.Text = dr["Address"].ToString();
                city.Text = dr["City"].ToString();
                state.Text = dr["State"].ToString();
                remark.Text = dr["Remark"].ToString();
                experience.Text = dr["Experience"].ToString();
                workinghours.Text = dr["WorkingHours"].ToString();
                shiftname.Text = dr["ShiftName"].ToString();
               
            }
            else
            {
                MessageBox.Show("No record found.");
            }

            conn.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
             string MobileNumber = mobileno.Text;

            string query = "DELETE FROM TutorMaster WHERE MobileNumber = '" + MobileNumber + "';";

            SqlCommand cmd = new SqlCommand(query, conn);
            SqlDataReader dr = cmd.ExecuteReader();

            MessageBox.Show("Record Deleted.");
 
            conn.Close();
            tutorname.Text = "";
            mobileno.Text = "";
            address.Text = "";
            city.Text = "";
            state.Text = "";
            remark.Text = "";
            experience.Text = "";
            workinghours.Text = "";
            shiftname.Text = "";
        }
    }
}
