using System;
using System.Collections;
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
    public partial class RecieptVoucher : Form
    {
        public RecieptVoucher()
        {
            InitializeComponent();
        }
        private void comboBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            
        }
        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();
            string MemberName = comboBox1.Text;
            DateTime Date = dateTimePicker1.Value;
            string PaymentMode = comboBox2.Text;
            //string TotalTime = totaltime.Text;
            decimal ReceivedAmount = Convert.ToDecimal(receiveamount.Text); ;
            decimal BalanceAmount = Convert.ToDecimal(receiveamount.Text); ;


            string query = "INSERT INTO ReceiptVoucher    (MemberName, Date, PaymentMode, ReceivedAmount, BalanceAmount)" +
                           "VALUES   ('" + MemberName + "', '" + Date + "', '" + PaymentMode + "', '" + ReceivedAmount + "', '" + BalanceAmount + "');";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.ExecuteNonQuery();
            string selectQuery = "SELECT * FROM ReceiptVoucher";
            SqlCommand selectCmd = new SqlCommand(selectQuery, conn);
            var reder = selectCmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reder);
            dataGridView1.DataSource = dt;
            conn.Close();
            MessageBox.Show("Data Saved Successfully ");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
             
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT DISTINCT MemberID, MemberName FROM MemberMaster";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader dr = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(dr);

                comboBox1.DisplayMember = "MemberName";  // What user sees
                comboBox1.ValueMember = "MemberID";      // Internal ID

                comboBox1.DataSource = dt;
                conn.Close();




            }
        }

        private void getdata_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-PTHRQJM\SQLEXPRESS;Initial Catalog=ManagementSystem;Integrated Security=True";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = "SELECT *  FROM BookingMaster where MemberID="+comboBox1.ValueMember+"";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MemberID", comboBox1.ValueMember);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    comboBox2.Text = dr["PayMode"].ToString();
                    receiveamount.Text = dr["ReceivedAmount"].ToString();
                    balance.Text = dr["BalanceAmount"].ToString();
                }

                conn.Close();



            }
        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
