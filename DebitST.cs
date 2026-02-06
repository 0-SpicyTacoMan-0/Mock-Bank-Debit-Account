using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Web;
using System.Windows.Forms;
using static NEA_project_windows_form.DebitST;

namespace NEA_project_windows_form
{
    public partial class DebitST : Form
    {
        private string _accountID;
        private string _accountHolderID;
        public DebitST(string AccountID, string AccountHolderID)
        {
            _accountID = AccountID;
            _accountHolderID = AccountHolderID;
            InitializeComponent();
        }

        public class StandingOrder
        {
            public long ThisStandingOrderID { get; set; }
            public System.Windows.Forms.Timer timer { get; set; }
        }
        private List<StandingOrder> ListStandingOrders = new List<StandingOrder>(); // create a list to store multiple timers for different standing order ID's, this will allow for multiple timers to run at the same time

        

        private void DebitST_Load(object sender, EventArgs e)
        {   
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button1_Click_1(object sender, EventArgs e)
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
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                               
        private void Timertick (long StID)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";


            decimal StandingOrder;
            decimal.TryParse(label1.Text, out StandingOrder); //this gets what we wrote in the keypad Standing order amount 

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
                    // next we do (currentbalance - standing Orderamount)
                    //so we need to get the standingorderamount

                    int STamount;
                    string STamountQuery = $@"SELECT StandingOrderAmount FROM StandingOrders WHERE StandingOrderID = @stID;";
                    using (SQLiteCommand command = new SQLiteCommand (STamountQuery, connection))
                    {
                        command.Parameters.AddWithValue("@stID", StID);
                        STamount = Convert.ToInt32((object)command.ExecuteScalar());

 
                    }

                    //now i need to update the balance with --> current balance - standing order amount
                    int NewBalance = currentbalance - STamount;
                    string UpBalance = $@"UPDATE Account SET Balance = @balance WHERE AccountID = @accID;";
                    using (SQLiteCommand command = new SQLiteCommand (UpBalance, connection))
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

                    string StandingOrderName = $@";";    //get standingorder name to put into mesagebox so user knows what standing order placed
                    MessageBox.Show("Standing Order Placed!");
                }
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button12_Click(object sender, EventArgs e) // Insert into StandingOrders to create a new standing order _-_-_-_-_ And then update Balance every tick, tick = standingordergap, amount taken = standingorderamount !
        { 
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";



            


            decimal StandingOrder;
            decimal.TryParse(label1.Text, out StandingOrder); //this gets what we wrote in the keypad Standing order amount 
            //p.s ive not used a query for create? should i make one for marks???????

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    // error, getting standingorderID. no table
                    string CreateStandingOrderTable = $@"CREATE TABLE IF NOT EXISTS StandingOrders (StandingOrderID INTEGER PRIMARY KEY AUTOINCREMENT, StandingOrderName TEXT NOT NULL, StandingOrderAmount DECIMAL NOT NULL, StandingOrderWindow TEXT NOT NULL);";
                    using (SQLiteCommand command = new SQLiteCommand (CreateStandingOrderTable, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    string InsertSTname = $@"INSERT INTO StandingOrders (StandingOrderName) VALUES ('{textBox1.Text}');";
                    using (SQLiteCommand command = new SQLiteCommand(InsertSTname, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    //create a query to update account id, account id should be the same for standing orders created by the same account
                   
                    
                    string getID = $@"SELECT last_insert_rowid();";
                    long LStandingOrderID;
                    using (SQLiteCommand command = new SQLiteCommand(getID, connection))
                    {
                        LStandingOrderID = (long)command.ExecuteScalar();    // The Standing Order ID is obtained here
                    }

                    string UpdateStandingOrderID = $@"UPDATE StandingOrders SET StandingOrderAmount = @amount WHERE StandingOrderID = @stID;";
                    using (SQLiteCommand Command = new SQLiteCommand(UpdateStandingOrderID, connection))
                    {
                        Command.Parameters.AddWithValue("@amount", StandingOrder);
                        Command.Parameters.AddWithValue("@stID", LStandingOrderID);
                        Command.ExecuteNonQuery();
                    }
                  

                    //add to table (account onwer)


                  //  string UpdateAccOwner = $@"UPDATE AccountOwner  SET StandingOrderID = @stID WHERE AccountID= @accID  AND AccountHolderID= @accHolderID ";   // (change the comma to an "and") 
                  //  using (SQLiteCommand commandID = new SQLiteCommand(UpdateAccOwner, connection))
                  //  {
                  //      commandID.Parameters.AddWithValue("@stID", LStandingOrderID);
                  //      commandID.Parameters.AddWithValue("@accID", _accountID);
                  //      commandID.Parameters.AddWithValue("@accHolderID", _accountHolderID);
                  //
                  //     
                  //      commandID.ExecuteNonQuery();
                  //  }

                    string FreshAcc = $@"INSERT INTO AccountOwner (AccountHolderID, AccountID, StandingOrderID) VALUES (@AccHID, @AccID, @StID);";
                    using (SQLiteCommand command = new SQLiteCommand(FreshAcc, connection))
                    {
                        command.Parameters.AddWithValue("@AccHID", _accountHolderID);
                        command.Parameters.AddWithValue("@AccID",_accountID );
                        command.Parameters.AddWithValue("@StID", LStandingOrderID);
                        command.ExecuteNonQuery();
                    }








                        string StandingOrderWindow = $@"UPDATE StandingOrders SET StandingOrderWindow = @window WHERE StandingOrderID = @stID;";
                    using (SQLiteCommand command1 = new SQLiteCommand(StandingOrderWindow, connection))
                    {
                        command1.Parameters.AddWithValue("@stID", LStandingOrderID);
                        if (checkBox1.Checked)
                        {
                            command1.Parameters.AddWithValue("@window", "Weekly");
                        }
                        if (checkBox2.Checked)
                        {
                            command1.Parameters.AddWithValue("@window", "BiWeekly");
                        }
                        if (checkBox3.Checked)
                        {
                            command1.Parameters.AddWithValue("@window", "monthly");
                        }
                        if (checkBox4.Checked)
                        {
                            command1.Parameters.AddWithValue("@window", "Quarterly");
                        }
                        if (checkBox5.Checked)
                        {
                            command1.Parameters.AddWithValue("@window", "Yearly");
                        }
                        command1.ExecuteNonQuery();


                        if (checkBox1.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 60000;

                            Atimer.Tick += (s, E) => Timertick(LStandingOrderID);

                            Atimer.Start();
                            ListStandingOrders.Add(new StandingOrder
                            {
                                ThisStandingOrderID = LStandingOrderID,
                                timer = Atimer
                            });
                        }
                        if (checkBox2.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 120000;
                           
                            Atimer.Tick += (s, E) => Timertick(LStandingOrderID);

                            Atimer.Start();
                            ListStandingOrders.Add(new StandingOrder
                            {
                                ThisStandingOrderID = LStandingOrderID,
                                timer = Atimer
                            });
                        }
                        if (checkBox3.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 180000;
                            
                            Atimer.Tick += (s, E) => Timertick(LStandingOrderID);

                            Atimer.Start();
                            ListStandingOrders.Add(new StandingOrder
                            {
                                ThisStandingOrderID = LStandingOrderID,
                                timer = Atimer
                            });
                        }
                        if (checkBox4.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 240000;
                          
                            Atimer.Tick += (s, E) => Timertick(LStandingOrderID);

                            Atimer.Start();
                            ListStandingOrders.Add(new StandingOrder
                            {
                                ThisStandingOrderID = LStandingOrderID,
                                timer = Atimer
                            });
                        }
                        if (checkBox5.Checked)
                        {
                            System.Windows.Forms.Timer Atimer = new System.Windows.Forms.Timer();
                            Atimer.Interval = 300000;
                         
                            Atimer.Tick += (s, E) => Timertick(LStandingOrderID);

                            Atimer.Start();
                            ListStandingOrders.Add(new StandingOrder
                            {
                                ThisStandingOrderID = LStandingOrderID,
                                timer = Atimer
                            });
                        }
                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }

            //create code here to update list (add a standingorder to the list and its timer)



            

          


            this.Hide();
             
        }
       


        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void button14_Click(object sender, EventArgs e)
        {
            //open ST-Delete
            string AccountID = _accountID;
            ST_Delete F1 = new ST_Delete(AccountID);
            F1.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}

