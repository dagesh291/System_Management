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
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.AxHost;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TestSolve
{
    public partial class BookNow : Form
    {
        public BookNow()
        {
            InitializeComponent();
        }


        
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
           
        }

        private void comboBox1_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            //comboBox3.Items.Clear();  // Clear existing items (optional)
            //comboBox3.Items.Add("Cash");
            //comboBox3.Items.Add("Bank");
           

            //comboBox3.SelectedIndex = 0;
        }

        private void button3_Click(object sender, EventArgs e)
        {
          
            string mobileNumber = mobileno.Text.Trim();
            string memberId = memberid.Text.Trim();

            if (string.IsNullOrEmpty(mobileNumber) && string.IsNullOrEmpty(memberId))
            {
                MessageBox.Show("Please enter Mobile Number or Member ID.");
                return;
            }

            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Query will search by Mobile Number OR Member ID depending on input
                string query = @"SELECT m.MemberName, m.MobileNumber, m.DateOfRegistration, p.MRP, p.GSTPercent,
                                (p.MRP * p.GSTPercent / 100) AS GSTAmount, (p.MRP + (p.MRP * p.GSTPercent / 100)) AS TotalAmount
                         FROM MemberMaster m
                         INNER JOIN PlanMaster p ON m.PlanID = p.PlanID
                         WHERE (@MobileNumber = '' OR m.MobileNumber = @MobileNumber)
                           AND (@MemberID = '' OR m.MemberID = @MemberID)";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MobileNumber", mobileNumber);
                cmd.Parameters.AddWithValue("@MemberID", memberId);

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    membername.Text = reader["MemberName"].ToString();
                    mobilenumber.Text = reader["MobileNumber"].ToString();
                    date.Text = Convert.ToDateTime(reader["DateOfRegistration"]).ToString("dd/MM/yyyy");
                    mrp.Text = reader["MRP"].ToString();
                    gstpercentage.Text = reader["GSTPercent"].ToString();
                    gstamount.Text = reader["GSTAmount"].ToString();
                    totalammount.Text = reader["TotalAmount"].ToString();
                    LoadTutors();


                }
                else
                {
                    MessageBox.Show("No member found with given Mobile Number or Member ID.");
                }
            }



    }
            private void LoadTutors()
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT TutorID, TutorName FROM TutorMaster", conn);

                SqlDataAdapter da = new SqlDataAdapter(cmd1);
                DataTable dt = new DataTable();
                da.Fill(dt);

                comboBox1.DataSource = dt;          // bind table to comboBox
                comboBox1.DisplayMember = "TutorName"; // what user sees
                comboBox1.ValueMember = "TutorID";     // hidden value (ID)
                SqlCommand cmd2 = new SqlCommand("SELECT ShiftID, ShiftType ,NumberOfSeats, TotalTime FROM ShiftMaster", conn);
                SqlDataAdapter da1 = new SqlDataAdapter(cmd2);
                DataTable dt1 = new DataTable();
                da1.Fill(dt1);

                comboBox2.DataSource = dt1;          // bind table to comboBox
                comboBox2.DisplayMember = "ShiftType"; // what user sees
                comboBox2.ValueMember = "ShiftID";
                SqlDataReader dr = cmd2.ExecuteReader();
                if (dr.Read())
                {
                    textBox8.Text = dr["TotalTime"].ToString();   // ← Correct
                    availableseat.Text = dr["NumberOfSeats"].ToString();
                }
                dr.Close();
            }
        }

        private void mobilenumber_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string MemberID = memberid.Text;
             string TutorID = comboBox1.Text;
            string ShiftID = comboBox2.Text;
            string TimeSlot = time.Text;
            string AvailableSeats = availableseat.Text;
            string NoOfPersons = noofperson.Text;
            string PayMode = comboBox3.Text;
            string ReceivedAmount = receiveamount.Text;
            string TotalAmount = totalammount.Text;
            DateTime DateOfBooking = DateTime.ParseExact(date.Text, "dd/MM/yyyy", null);
            DateTime DateOfJoining = dateTimePicker1.Value; // this is already DateTime
            //string TotalTime = totaltime.Text;


            string query = "INSERT INTO BookingMaster    (MemberID, DateOfBooking, TutorID, ShiftID,TimeSlot,AvailableSeats,NoOfPersons,PayMode,ReceivedAmount,TotalAmount,DateOfJoining)" +
                           "VALUES   ('" + MemberID + "', '" + DateOfBooking + "', '" + TutorID + "', '" + ShiftID + "', '" + TimeSlot + "', '" + AvailableSeats + "', '" + NoOfPersons + "', '" + PayMode + "', '" + ReceivedAmount + "', '" + TotalAmount + "', '" + DateOfJoining + "');";


            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
          
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");
            memberid.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";
            time.Text = "";
            availableseat.Text = "";
            noofperson.Text = "";
            comboBox3.Text = "";
            receiveamount.Text = "";
            totalammount.Text = "";
            date.Text = "";
            dateTimePicker1.Value = DateTime.Now;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            memberid.Text = "";
            comboBox1.Text = "";
            comboBox2.Text = "";
            time.Text = "";
            availableseat.Text = "";
            noofperson.Text = "";
            comboBox3.Text = "";
            receiveamount.Text = "";
            totalammount.Text = "";
            date.Text = "";
            dateTimePicker1.Value = DateTime.Now;   
            
        }
    }
}
