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
using static NEA_project_windows_form.Expense;

namespace NEA_project_windows_form
{
    public partial class Saving : Form
    {
        private string AccountID;
        public Saving(string accountID)
        {
            InitializeComponent();
            accountID = AccountID;
        }

        public class SavingR
        {
            public long ThisSavingID { get; set; }
            public System.Windows.Forms.Timer timer { get; set; }
        }
        private List<SavingR> ListExpense = new List<SavingR>();

        private void Saving_Load(object sender, EventArgs e)
        {

        }


        private void label1_Click(object sender, EventArgs e)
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

        private void button12_Click(object sender, EventArgs e)
        {
            label1.Text += ".";
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (label1.Text.Length > 0)
            {
                string Label = label1.Text.ToString();
                Label = Label.Substring(0, Label.Length - 1);
                label1.Text = Label;
            }
        }
        private void Timertick(long savID)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";


            decimal number;
            decimal.TryParse(label1.Text, out number);

            try   
            {
                
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();



                    int currentbalance;
                    string currentbalancequery = $@"SELECT Balance FROM Account WHERE AccountID =@accID;";
                    using (SQLiteCommand command = new SQLiteCommand(currentbalancequery, connection))
                    {
                        command.Parameters.AddWithValue("@accID", AccountID);
                        currentbalance = Convert.ToInt32((object)command.ExecuteScalar());
                    }
                    //got the balance of the user


                    int SaveAmount;
                    string STamountQuery = $@"SELECT AmountToBeCollected FROM SavingVault WHERE SavingID = @savID;";
                    using (SQLiteCommand command = new SQLiteCommand(STamountQuery, connection))
                    {
                        command.Parameters.AddWithValue("@savID", savID);
                        SaveAmount = Convert.ToInt32((object)command.ExecuteScalar());


                    }
                    //got the amount that is planned to be taken to be put into savigns


                    int NewBalance = currentbalance - SaveAmount; // balance is changed to reflect the saving being taken
                    string UpBalance = $@"UPDATE Account SET Balance = @balance WHERE AccountID = @accID;";
                    using (SQLiteCommand command = new SQLiteCommand(UpBalance, connection))
                    {
                        command.Parameters.AddWithValue("@accID", AccountID);

                        command.Parameters.AddWithValue("@balance", NewBalance);
                        int rowsAffected = command.ExecuteNonQuery(); // Check if rows are updated

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show($"Balance updated successfully for AccountID: {AccountID}. New Balance: {NewBalance}");
                        }
                        else
                        {
                            MessageBox.Show("Error: No rows were updated. Check if AccountID is correct.");
                        }

                    }

                    //finally i need to put the money that was taken away an top up (update) the saving corresponding to saving ID
                    //start with a select to get the current amount in the saving vault
                    int currentsave;
                    string selectSavingAmount = $@"SELECT Balance FROM SavingVault WHERE SavingID = @savID;";
                    using (SQLiteCommand command = new SQLiteCommand(UpBalance, connection))
                    {
                        command.Parameters.AddWithValue("@savID", savID);
                        currentsave = Convert.ToInt32((object)command.ExecuteScalar());
                    }


                    int NewamountInSavingVault = currentsave + SaveAmount;
                    string UpdateSavingVault = $@"UPDATE SavingVault SET Balance = @bal WHERE SavingID = @sav;";
                    using (SQLiteCommand command = new SQLiteCommand(UpdateSavingVault, connection))
                    {
                        command.Parameters.AddWithValue("@bal", NewamountInSavingVault);
                        command.Parameters.AddWithValue("@savID", savID);
                    }

                    string ExpName = $@";";
                    MessageBox.Show("Saving Order Placed!");

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }
        private void button13_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";



            decimal Number;
            decimal.TryParse(label1.Text, out Number);
            decimal Amount;
            decimal.TryParse(label4.Text, out Amount);
            try 
            { 
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string NewSavingVault = $@"CREATE TABLE IF NOT EXISTS SavingVault (SavingID INTEGER PRIMARY KEY AUTOINCREMENT, CollectTime Text, Goal INTEGER, Balance INTEGER , Name TEXT, AmountToBeCollected TEXT);";
                    using (SQLiteCommand command = new SQLiteCommand(NewSavingVault, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    //fix below
                    if (checkBox1.Checked)
                    {
                        string InsertCommand = $@"Insert INTO SavingVault (CollectTime, Goal, Balance, Name, AmountToBeCollected) Values (@collecttime, @goal, @balance, @name, @AMNT)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@collecttime", "weekly");
                            command.Parameters.AddWithValue("@goal", Number);
                            command.Parameters.AddWithValue("@balance", Amount);
                            command.Parameters.AddWithValue("@name", textBox1.Text);
                            command.Parameters.AddWithValue("@AMNT", Amount);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localSavingID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localSavingID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (SavingID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localSavingID);
                            command.Parameters.AddWithValue("@accID", AccountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox2.Checked)
                    {
                        string InsertCommand = $@"Insert INTO SavingVault (CollectTime, Goal, Balance, Name, AmountToBeCollected) Values (@collecttime, @goal, @balance, @name, @AMNT)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@collecttime", "BiWeekly");
                            command.Parameters.AddWithValue("@goal", Number);
                            command.Parameters.AddWithValue("@balance", Amount);
                            command.Parameters.AddWithValue("@name", textBox1.Text);
                            command.Parameters.AddWithValue("@AMNT", Amount);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localSavingID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localSavingID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (SavingID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localSavingID);
                            command.Parameters.AddWithValue("@accID", AccountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox3.Checked)
                    {
                        string InsertCommand = $@"Insert INTO SavingVault (CollectTime, Goal, Balance, Name, AmountToBeCollected) Values (@collecttime, @goal, @balance, @name, @AMNT)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@collecttime", "Monthly");
                            command.Parameters.AddWithValue("@goal", Number);
                            command.Parameters.AddWithValue("@balance", Amount);
                            command.Parameters.AddWithValue("@name", textBox1.Text);
                            command.Parameters.AddWithValue("@AMNT", Amount);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localSavingID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localSavingID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (SavingID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localSavingID);
                            command.Parameters.AddWithValue("@accID", AccountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox4.Checked)
                    {
                        string InsertCommand = $@"Insert INTO SavingVault (CollectTime, Goal, Balance, Name, AmountToBeCollected) Values (@collecttime, @goal, @balance, @name, @AMNT)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@collecttime", "Quarterly");
                            command.Parameters.AddWithValue("@goal", Number);
                            command.Parameters.AddWithValue("@balance", Amount);
                            command.Parameters.AddWithValue("@name", textBox1.Text);
                            command.Parameters.AddWithValue("@AMNT", Amount);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localSavingID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localSavingID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (SavingID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localSavingID);
                            command.Parameters.AddWithValue("@accID", AccountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox5.Checked)
                    {
                        string InsertCommand = $@"Insert INTO SavingVault (CollectTime, Goal, Balance, Name, AmountToBeCollected) Values (@collecttime, @goal, @balance, @name, @AMNT)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            command.Parameters.AddWithValue("@collecttime", "Yearly");
                            command.Parameters.AddWithValue("@goal", Number);
                            command.Parameters.AddWithValue("@balance", Amount);
                            command.Parameters.AddWithValue("@name", textBox1.Text);
                            command.Parameters.AddWithValue("@AMNT", Amount);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localSavingID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localSavingID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (SavingID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localSavingID);
                            command.Parameters.AddWithValue("@accID", AccountID);
                            command.ExecuteNonQuery();
                        }
                    }
                    if (checkBox6.Checked)
                    {
                        string InsertCommand = $@"Insert INTO SavingVault (Goal, Balance, Name, AmountToBeCollected) Values (@goal, @balance, @name, @AMNT)";
                        using (SQLiteCommand command = new SQLiteCommand(InsertCommand, connection))
                        {
                            
                            command.Parameters.AddWithValue("@goal", Number);
                            command.Parameters.AddWithValue("@balance", Amount);
                            command.Parameters.AddWithValue("@name", textBox1.Text);
                            command.Parameters.AddWithValue("@AMNT", Amount);
                            command.ExecuteNonQuery();
                        }
                        string localgetID = $@"SELECT last_insert_rowid();";
                        long localSavingID;
                        using (SQLiteCommand command = new SQLiteCommand(localgetID, connection))
                        {
                            localSavingID = (long)command.ExecuteScalar();
                        }
                        string InsertIntoVault = $@"Insert INTO Vault (SavingID, AccountID) Values (@expID, @accID);";
                        using (SQLiteCommand command = new SQLiteCommand(InsertIntoVault, connection))
                        {
                            command.Parameters.AddWithValue("@expID", localSavingID);
                            command.Parameters.AddWithValue("@accID", AccountID);
                            command.ExecuteNonQuery();
                        }


                        string getID = $@"SELECT last_insert_rowid();";
                        long SavingID;
                        using (SQLiteCommand command = new SQLiteCommand(getID, connection))
                        {
                            SavingID = (long)command.ExecuteScalar();
                        }

                        if (checkBox1.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 60000;

                            Atimer.Tick += (s, E) => Timertick(SavingID);

                            Atimer.Start();
                            ListExpense.Add(new SavingR
                            {
                                ThisSavingID = SavingID,
                                timer = Atimer
                            });
                        }
                        if (checkBox2.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 120000;

                            Atimer.Tick += (s, E) => Timertick(SavingID);

                            Atimer.Start();
                            ListExpense.Add(new SavingR
                            {
                                ThisSavingID = SavingID,
                                timer = Atimer
                            });
                        }
                        if (checkBox3.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 180000;

                            Atimer.Tick += (s, E) => Timertick(SavingID);

                            Atimer.Start();
                            ListExpense.Add(new SavingR
                            {
                                ThisSavingID = SavingID,
                                timer = Atimer
                            });
                        }
                        if (checkBox4.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 240000;

                            Atimer.Tick += (s, E) => Timertick(SavingID);

                            Atimer.Start();
                            ListExpense.Add(new SavingR
                            {
                                ThisSavingID = SavingID,
                                timer = Atimer
                            });
                        }
                        if (checkBox5.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 300000;

                            Atimer.Tick += (s, E) => Timertick(SavingID);

                            Atimer.Start();
                            ListExpense.Add(new SavingR
                            {
                                ThisSavingID = SavingID,
                                timer = Atimer
                            });
                        }


                    }
                }
            }

            
            catch (Exception ex)
            {
                MessageBox.Show("error - " + ex.Message);
            }
            this.Hide();

        }
       

        private void button14_Click(object sender, EventArgs e)
        {
            label4.Text += "1";
        }

        private void button15_Click(object sender, EventArgs e)
        {
            label4.Text += "2";
        }

        private void button16_Click(object sender, EventArgs e)
        {
            label4.Text += "3";
        }

        private void button17_Click(object sender, EventArgs e)
        {
            label4.Text += "4";
        }

        private void button18_Click(object sender, EventArgs e)
        {
            label4.Text += "5";
        }

        private void button19_Click(object sender, EventArgs e)
        {
            label4.Text += "6";
        }

        private void button20_Click(object sender, EventArgs e)
        {
            label4.Text += "7";
        }

        private void button21_Click(object sender, EventArgs e)
        {
            label4.Text += "8";
        }

        private void button22_Click(object sender, EventArgs e)
        {
            label4.Text += "9";
        }

        private void button23_Click(object sender, EventArgs e)
        {
            label4.Text += "0";
        }

        private void button25_Click(object sender, EventArgs e)
        {
            label4.Text += ".";
        }

        private void button24_Click(object sender, EventArgs e)
        {
            if (label1.Text.Length > 0)
            {
                string Label = label4.Text.ToString();
                Label = Label.Substring(0, Label.Length - 1);
                label4.Text = Label;
            }
        }
    }
}
