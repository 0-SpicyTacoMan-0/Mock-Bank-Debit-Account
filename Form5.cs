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
    public partial class Form5 : Form
    {
        private string _accountID;
        private string _accountHolderID; 
        public Form5(string AccountID, string AccountHolderID)
        {
            _accountID = AccountID;
            _accountHolderID = AccountHolderID;
            InitializeComponent();
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            //label1.Show();
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                   
                    string Balance = $@"SELECT Balance FROM Account WHERE AccountID = @accountID;";
                    using (SQLiteCommand command = new SQLiteCommand(Balance, connection))
                    {
                        command.Parameters.AddWithValue("@accountID", _accountID);
                        object balance = command.ExecuteScalar();

                        label1.Text = balance.ToString();
                    }
                    
                    
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
            
        }




        private void button1_Click(object sender, EventArgs e)
        {
            string AccountID = _accountID;
            TopUp TP = new TopUp(AccountID);
            TP.Show();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button2_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Balance = $@"SELECT Balance FROM Account WHERE AccountID = @accountID;";
                    using (SQLiteCommand command = new SQLiteCommand(Balance, connection))
                    {
                        command.Parameters.AddWithValue("@accountID", _accountID);
                        object balance = command.ExecuteScalar();

                        label1.Text = balance.ToString();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string AccountID = _accountID;
            DebitPay DP = new DebitPay(AccountID);
            DP.Show();
             
        }

        private void button4_Click(object sender, EventArgs e)
        {
             string AccountID = _accountID;
            string AccountHolderID = _accountHolderID;
            DebitST DST = new DebitST(AccountID, AccountHolderID);
            DST.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            string AccountID = _accountID;
            string AccountHolderID = _accountHolderID;
            Expense Exp = new Expense(AccountID, AccountHolderID);
            Exp.Show();

        }

        private void button6_Click(object sender, EventArgs e)
        {
            string AccountID = _accountID;
            Exp_Delete EXp = new Exp_Delete(AccountID);
            EXp.Show();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            string AccountID = _accountID;
            Saving saving = new Saving(AccountID);
            saving.Show();
        }
    }
    }

