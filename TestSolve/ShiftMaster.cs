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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TaskbarClock;

namespace TestSolve
{
    public partial class ShiftMaster : Form
    {
        public ShiftMaster()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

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
            string ShiftName = shiftname.Text;
            string ShiftType = selectshift.Text;
            string NumberOfSeats = noofseat.Text;
            string StartTime = starttime.Text + startampm.Text;
            string EndTime = endtime.Text + endampm.Text;
            //string TotalTime = totaltime.Text;
          

            string query = "INSERT INTO ShiftMaster    (ShiftName, ShiftType, NumberOfSeats, StartTime, EndTime)" +
                           "VALUES   ('" + ShiftName + "', '" + ShiftType + "', '" + NumberOfSeats + "', '" + StartTime + "', '" + EndTime + "');";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            string selectQuery = "SELECT * FROM ShiftMaster";
            SqlCommand selectCmd = new SqlCommand(selectQuery, conn);   
            var reder = selectCmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reder);
            dataGridView1.DataSource = dt;
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
        private void noofseat_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow digits, decimal point, and backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != '.' && !char.IsControl(e.KeyChar))
            {
                e.Handled = true;
            }


        }
        private void noofseat_TextChanged(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            shiftname.Text = "";
            selectshift.Text = "";
            noofseat.Text = "";
            starttime.Text = ""; startampm.Text = "";
            endtime.Text = ""; endampm.Text = "";
        }
    }
}
