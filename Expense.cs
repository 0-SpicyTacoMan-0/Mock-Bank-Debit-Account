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
using static NEA_project_windows_form.DebitST;

namespace NEA_project_windows_form
{
    public partial class Expense : Form
    {
        private string _accountID;
        private string _accountHolderID;

        public Expense(string AccountID, string AccountHolderID)
        {
            _accountID = AccountID;
            _accountHolderID = AccountHolderID;
            InitializeComponent();
        }
       
        public class Expensew
        {
            public long ThisExpeseID { get; set; }
            public System.Windows.Forms.Timer timer { get; set; }
        }
        private List<Expensew> ListExpense = new List<Expensew>();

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
            label1.Text += ".";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (label1.Text.Length > 0)
            {
                string Label1 = label1.Text.ToString();
                Label1 = Label1.Substring(0, Label1.Length - 1);
                label1.Text = Label1;
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            label1.Text += "0";
        }










        
        private void Timertick(long ExpID)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";


            decimal number;
            decimal.TryParse(label1.Text, out number); 

            try   // i want to make balance depreciate over each tick 
            {
                //1st get current balance
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();


                    
                    int currentbalance;
                    string currentbalancequery = $@"SELECT Balance FROM Account WHERE AccountID =@accID;";
                    using (SQLiteCommand command = new SQLiteCommand(currentbalancequery, connection))
                    {
                        command.Parameters.AddWithValue("@accID", _accountID);
                        currentbalance = Convert.ToInt32((object)command.ExecuteScalar());
                    }
                    

                    int Examount;
                    string STamountQuery = $@"SELECT Amount FROM ExpenseVault WHERE ExpenseID = @ExpID;";
                    using (SQLiteCommand command = new SQLiteCommand(STamountQuery, connection))
                    {
                        command.Parameters.AddWithValue("@ExpID", ExpID);
                        Examount = Convert.ToInt32((object)command.ExecuteScalar());


                    }

                   
                    int NewBalance = currentbalance - Examount;
                    string UpBalance = $@"UPDATE Account SET Balance = @balance WHERE AccountID = @accID;";
                    using (SQLiteCommand command = new SQLiteCommand(UpBalance, connection))
                    {
                        command.Parameters.AddWithValue("@accID", _accountID);

                        command.Parameters.AddWithValue("@balance", NewBalance);
                        int rowsAffected = command.ExecuteNonQuery(); // Check if rows are updated

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Balance updated successfully for AccountID: {_accountID}. New Balance: {NewBalance}");
                        }
                        else
                        {
                            MessageBox.Show("Error: No rows were updated. Check if AccountID is correct.");
                        }

                    }

                    string ExpName = $@";";   
                    MessageBox.Show("Expense Order Placed!");
                    
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }
        
        private void button12_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";



            decimal Number;
            decimal.TryParse(label1.Text, out Number); //whats written in the keypad

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // this is for debit account which sadly is called account ID because i messed up before, im not going to be changing it because i would have to edit every single acccountId and that is just uneccssary if my code works
                    string NewExpenseTable = $@"CREATE TABLE IF NOT EXISTS ExpenseVault (ExpenseID INTEGER PRIMARY KEY AUTOINCREMENT, Amount INTEGER NOT NULL, CollectTime Text NOT NULL, Name TEXT NOT NULL);";
                    using (SQLiteCommand command = new SQLiteCommand(NewExpenseTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    //create table to insert into the expense table
                    if (checkBox1.Checked)
                    {
                        string InsertCommand = $@"Insert INTO ExpenseVault (Amount, CollectTime, Name) Values (@Amount, @CollectTime,@Name)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@Amount", Number);
                            command.Parameters.AddWithValue("@CollectTime", "weekly");
                            command.Parameters.AddWithValue("@Name", textBox1.Text);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localExpenseID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localExpenseID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (ExpenseID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localExpenseID);
                            command.Parameters.AddWithValue("@accID", _accountID);
                            command.ExecuteNonQuery(); 
                        }
                    }
                    if (checkBox2.Checked) 
                    {
                        string InsertCommand = $@"Insert INTO ExpenseVault (Amount, CollectTime, Name) Values (@Amount, @CollectTime,@Name)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@Amount", Number);
                            command.Parameters.AddWithValue("@CollectTime", "Biweekly");
                            command.Parameters.AddWithValue("@Name", textBox1.Text);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localExpenseID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localExpenseID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (ExpenseID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localExpenseID);
                            command.Parameters.AddWithValue("@accID", _accountID);
                            command.ExecuteNonQuery();
                        }
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                    
                        
                    }
                    if (checkBox3.Checked) 
                    {
                        string InsertCommand = $@"Insert INTO ExpenseVault (Amount, CollectTime, Name) Values (@Amount, @CollectTime,@Name)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@Amount", Number);
                            command.Parameters.AddWithValue("@CollectTime", "monthly");
                            command.Parameters.AddWithValue("@Name", textBox1.Text);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localExpenseID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localExpenseID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (ExpenseID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localExpenseID);
                            command.Parameters.AddWithValue("@accID", _accountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox4.Checked) 
                    {
                        string InsertCommand = $@"Insert INTO ExpenseVault (Amount, CollectTime, Name) Values (@Amount, @CollectTime,@Name)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@Amount", Number);
                            command.Parameters.AddWithValue("@CollectTime", "Quarterly");
                            command.Parameters.AddWithValue("@Name", textBox1.Text);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localExpenseID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localExpenseID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (ExpenseID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localExpenseID);
                            command.Parameters.AddWithValue("@accID", _accountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox5.Checked) 
                    {
                        string InsertCommand = $@"Insert INTO ExpenseVault (Amount, CollectTime, Name) Values (@Amount, @CollectTime,@Name)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@Amount", Number);
                            command.Parameters.AddWithValue("@CollectTime", "yearly");
                            command.Parameters.AddWithValue("@Name", textBox1.Text);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localExpenseID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localExpenseID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (ExpenseID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localExpenseID);
                            command.Parameters.AddWithValue("@accID", _accountID);
                            command.ExecuteNonQuery();
                        }
                    }

                    //INSERT INTO StandingOrders (StandingOrderName) VALUES ('{textBox1.Text}')
                    // the linking table is different here! BEWARE

                    string getID = $@"SELECT last_insert_rowid();";
                    long ExpenseID;
                    using (SQLiteCommand command = new SQLiteCommand(getID, connection))
                    {
                        ExpenseID = (long)command.ExecuteScalar();    
                    }

                    if (checkBox1.Checked)
                    {
                        System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                        Atimer.Interval = 60000;

                        Atimer.Tick += (s, E) => Timertick(ExpenseID);

                        Atimer.Start();
                        ListExpense.Add(new Expensew
                        {
                            ThisExpeseID = ExpenseID,
                            timer = Atimer
                        });
                    }
                    if (checkBox2.Checked)
                    {
                        System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                        Atimer.Interval = 120000;

                        Atimer.Tick += (s, E) => Timertick(ExpenseID);

                        Atimer.Start();
                        ListExpense.Add(new Expensew
                        {
                            ThisExpeseID = ExpenseID,
                            timer = Atimer
                        });
                    }
                    if (checkBox3.Checked)
                    {
                        System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                        Atimer.Interval = 180000;

                        Atimer.Tick += (s, E) => Timertick(ExpenseID);

                        Atimer.Start();
                        ListExpense.Add(new Expensew
                        {
                            ThisExpeseID = ExpenseID,
                            timer = Atimer
                        });
                    }
                    if (checkBox4.Checked)
                    {
                        System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                        Atimer.Interval = 240000;

                        Atimer.Tick += (s, E) => Timertick(ExpenseID);

                        Atimer.Start();
                        ListExpense.Add(new Expensew
                        {
                            ThisExpeseID = ExpenseID,
                            timer = Atimer
                        });
                    }
                    if (checkBox5.Checked)
                    {
                        System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                        Atimer.Interval = 300000;

                        Atimer.Tick += (s, E) => Timertick(ExpenseID);

                        Atimer.Start();
                        ListExpense.Add(new Expensew
                        {
                            ThisExpeseID = ExpenseID,
                            timer = Atimer
                        });
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
            this.Hide();
        }

























        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                while (checkBox2.Checked)
                {
                    checkBox2.Checked = false;
                }
                while (checkBox3.Checked)
                {
                    checkBox3.Checked = false;
                }
                while (checkBox4.Checked)
                {
                    checkBox4.Checked = false;
                }
                while (checkBox5.Checked)
                {
                    checkBox5.Checked = false;
                }

            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                while (checkBox1.Checked)
                {
                    checkBox1.Checked = false;
                }
                while (checkBox3.Checked)
                {
                    checkBox3.Checked = false;
                }
                while (checkBox4.Checked)
                {
                    checkBox4.Checked = false;
                }
                while (checkBox5.Checked)
                {
                    checkBox5.Checked = false;
                }

            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox3.Checked)
            {

                while (checkBox1.Checked)
                {
                    checkBox1.Checked = false;
                }
                while (checkBox4.Checked)
                {
                    checkBox4.Checked = false;
                }
                while (checkBox5.Checked)
                {
                    checkBox5.Checked = false;
                }
                while (checkBox2.Checked)
                {
                    checkBox2.Checked = false;
                }

            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox4.Checked)
            {
                while (checkBox1.Checked)
                {
                    checkBox1.Checked = false;
                }
                while (checkBox2.Checked)
                {
                    checkBox2.Checked = false;
                }
                while (checkBox3.Checked)
                {
                    checkBox3.Checked = false;
                }
                while (checkBox5.Checked)
                {
                    checkBox5.Checked = false;
                }

            }
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox5.Checked)
            {
                while (checkBox1.Checked)
                {
                    checkBox1.Checked = false;
                }
                while (checkBox2.Checked)
                {
                    checkBox2.Checked = false;
                }
                while (checkBox3.Checked)
                {
                    checkBox3.Checked = false;
                }
                while (checkBox4.Checked)
                {
                    checkBox4.Checked = false;


                }
            }
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
