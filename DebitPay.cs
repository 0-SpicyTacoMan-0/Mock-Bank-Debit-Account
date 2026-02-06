using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_project_windows_form
{
    public partial class DebitPay : Form
    {
        private string _accountID;
        public DebitPay(string AccountID)
        {
            _accountID = AccountID;
            InitializeComponent();
        }

        private void TopUp_Load(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            label1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            label1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            label1.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            label1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            label1.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            label1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            label1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            label1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            label1.Text += "9";
        }

        private void button10_Click(object sender, EventArgs e)
        {
            label1.Text += "0";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            label1.Text += ".";
        }

        private void button13_Click(object sender, EventArgs e)
        {
            if (label1.Text.Length > 0)
            {
                string Label1 = label1.Text.ToString();
                Label1 = Label1.Substring(0, Label1.Length - 1);
                label1.Text = Label1;
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            decimal balance;
            decimal.TryParse(label1.Text, out balance); //this gets what we wrote in the keypad

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    //must write code to retrieve current value of balance

                    String CurrentBalanceQuery = $@"SELECT Balance FROM Account WHERE AccountID = @accountID;";
                    decimal CurrentBalance;
                    using (SQLiteCommand command = new SQLiteCommand(CurrentBalanceQuery, connection))
                    {
                        command.Parameters.AddWithValue("@accountID", _accountID);
                        object result = command.ExecuteScalar();
                        CurrentBalance = Convert.ToDecimal(result);

                    }






                    string BalanceInsert = $@"UPDATE Account SET Balance = @balance WHERE AccountID = @accountID;";
                    using (SQLiteCommand command = new SQLiteCommand(BalanceInsert, connection))
                    {
                        command.Parameters.AddWithValue("@balance", CurrentBalance - balance);
                        command.Parameters.AddWithValue("@accountID", _accountID);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Updated Account Balance");
                    }
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button5_Click_1(object sender, EventArgs e)
        {
            label1.Text += "5";
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            label1.Text += "2";
        }

        private void button3_Click_1(object sender, EventArgs e)
        {
            label1.Text += "3";
        }

        private void button4_Click_1(object sender, EventArgs e)
        {
            label1.Text += "4";
        }

        private void button6_Click_1(object sender, EventArgs e)
        {
            label1.Text += "6";
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            label1.Text += "7";
        }

        private void button8_Click_1(object sender, EventArgs e)
        {
            label1.Text += "8";
        }

        private void button9_Click_1(object sender, EventArgs e)
        {
            label1.Text += "9";
        }

        private void button10_Click_1(object sender, EventArgs e)
        {
            label1.Text += "0";
        }

        private void button11_Click_1(object sender, EventArgs e)
        {
            label1.Text += ".";
        }

        private void button12_Click_1(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            decimal balance;
            decimal.TryParse(label1.Text, out balance); //this gets what we wrote in the keypad

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    //must write code to retrieve current value of balance

                    String CurrentBalanceQuery = $@"SELECT Balance FROM Account WHERE AccountID = @accountID;";
                    decimal CurrentBalance;
                    using (SQLiteCommand command = new SQLiteCommand(CurrentBalanceQuery, connection))
                    {
                        command.Parameters.AddWithValue("@accountID", _accountID);
                        object result = command.ExecuteScalar();
                        CurrentBalance = Convert.ToDecimal(result);

                    }






                    string BalanceInsert = $@"UPDATE Account SET Balance = @balance WHERE AccountID = @accountID;";
                    using (SQLiteCommand command = new SQLiteCommand(BalanceInsert, connection))
                    {
                        command.Parameters.AddWithValue("@balance", CurrentBalance - balance);
                        command.Parameters.AddWithValue("@accountID", _accountID);
                        command.ExecuteNonQuery();
                        MessageBox.Show("Updated Account Balance");
                    }
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button13_Click_1(object sender, EventArgs e)
        {
            if (label1.Text.Length > 0)
            {
                string Label1 = label1.Text.ToString();
                Label1 = Label1.Substring(0, Label1.Length - 1);
                label1.Text = Label1;
            }
        }
    }
}
