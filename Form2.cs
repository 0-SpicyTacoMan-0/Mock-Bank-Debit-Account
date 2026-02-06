using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace NEA_project_windows_form
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        

        private void button1_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";
            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    if (checkBox1.Checked)
                    {
                        string insertAccount = $@"INSERT INTO Account (TypeOfAccount) VALUES ('Debit');";
                        using (SQLiteCommand DebitCommand = new SQLiteCommand(insertAccount, connection))
                        {
                            DebitCommand.ExecuteNonQuery();
                        }
                        MessageBox.Show("Succesully created account!");


                        string GetAccID = "SELECT last_insert_rowid();";
                        long AccountID;
                        using (SQLiteCommand IDcommand = new SQLiteCommand(GetAccID, connection))
                        {
                            AccountID = (long)IDcommand.ExecuteScalar();
                        }

                        string insertAccountHolder = $@"INSERT INTO AccountHolder (Forename, Surname, DateOfBirth, Address, PhoneNumber, Email, Income, PIN) VALUES ('{textBox1.Text}', '{textBox2.Text}','{textBox3.Text}','{textBox4.Text}','{textBox5.Text}','{textBox6.Text}','{textBox7.Text}','{textBox8.Text}');";
                        using (SQLiteCommand command = new SQLiteCommand(insertAccountHolder, connection))
                        {
                            command.ExecuteNonQuery();
                        }

                        string GetAccountHolderID = "SELECT last_insert_rowid();";
                        long AccountHolderID;
                        using (SQLiteCommand IDcommand = new SQLiteCommand(GetAccountHolderID, connection))
                        {
                            AccountHolderID = (long)IDcommand.ExecuteScalar();                   /////////////////////////
                        }

                        string insertAccID = $@"INSERT INTO AccountOwner (AccountHolderID, AccountID) VALUES (@AccountHolderID, @AccountID)";
                        using (SQLiteCommand commandID = new SQLiteCommand(insertAccID, connection))
                        {
                            commandID.Parameters.AddWithValue("@AccountHolderID", AccountHolderID);
                            commandID.Parameters.AddWithValue("@AccountID", AccountID);
                            //possible solution - "auto increment in dbbrowser"
                            commandID.ExecuteNonQuery();
                        }



                        Form4 F4 = new Form4(AccountID);
                        F4.Show();
                        this.Hide();


                    }

                    if (checkBox2.Checked)
                    {
                        string insertAccount = $@"INSERT INTO Account (TypeOfAccount) VALUES ('Credit');";
                        using (SQLiteCommand CreditCommand = new SQLiteCommand(insertAccount, connection))
                        {
                            CreditCommand.ExecuteNonQuery();
                        }
                        MessageBox.Show("Succesully created account!");

                        string GetAccID = "SELECT last_insert_rowid();";
                        long AccountID;
                        using (SQLiteCommand IDcommand = new SQLiteCommand(GetAccID, connection))
                        {
                            AccountID = (long)IDcommand.ExecuteScalar();
                        }

                        string insertAccountHolder = $@"INSERT INTO AccountHolder (Forename, Surname, DateOfBirth, Address, PhoneNumber, Email, Income, PIN) VALUES ('{textBox1.Text}', '{textBox2.Text}','{textBox3.Text}','{textBox4.Text}','{textBox5.Text}','{textBox6.Text}','{textBox7.Text}','{textBox8.Text}');";
                        using (SQLiteCommand command = new SQLiteCommand(insertAccountHolder, connection))
                        {
                            command.ExecuteNonQuery();
                        }

                        string GetAccountHolderID = "SELECT last_insert_rowid();";
                        long AccountHolderID;
                        using (SQLiteCommand IDcommand = new SQLiteCommand(GetAccountHolderID, connection))
                        {
                            AccountHolderID = (long)IDcommand.ExecuteScalar();                   /////////////////////////
                        }

                        string insertAccID = $@"INSERT INTO AccountOwner (AccountHolderID, AccountID) VALUES (@AccountHolderID, @AccountID)";
                        using (SQLiteCommand commandID = new SQLiteCommand(insertAccID, connection))
                        {
                            commandID.Parameters.AddWithValue("@AccountHolderID", AccountHolderID);
                            commandID.Parameters.AddWithValue("@AccountID", AccountID);
                                                                                                            //possible solution - "auto increment in dbbrowser"
                            commandID.ExecuteNonQuery();
                        }



                        





                    }

                    MessageBox.Show("Succesully created account!");


                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error -  " + ex.Message);
            }
        }
        



        private void label6_Click(object sender, EventArgs e)
        {
            
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Acts Like A normal Debit Account but, Tailored to suit Busines owners, small side hustlers and sole traders!");
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MessageBox.Show("An account for those who are Under 16!");  // Change this Later, instead of this, users should enter their age. If >16 then they are forced to have this account!
        }




        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                while (checkBox2.Checked)
                {
                    checkBox2.Checked = false;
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
            }
        }

        

       

        
    }
}
