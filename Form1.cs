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
using System.Data.SqlClient;

namespace NEA_project_windows_form
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            Form2 F2 = new Form2();
            F2.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 F3 = new Form3();
            F3.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string DELETE = $@"DELETE FROM AccountHolder";
                    using (SQLiteCommand command = new SQLiteCommand(DELETE, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("AccountHolder Data DELETED!");
                        
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string DELETE = $@"DELETE FROM Account";
                    using (SQLiteCommand command = new SQLiteCommand(DELETE, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Account Data DELETED!");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string DELETE = $@"DELETE FROM AccountOwner";
                    using (SQLiteCommand command = new SQLiteCommand(DELETE, connection))
                    {
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("AccountOwner Data DELETED!");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM StandingOrders;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("StandingOrders Data Deleted!");
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

       

        private void button7_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM Admin;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Admin Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM Business;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Business Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button9_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM Credit;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Credit Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button10_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM ExpenseVault;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("ExpenseVault Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button11_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM SavingVault;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("SavingVault Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button12_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM Vault;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("Vault Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }

        private void button13_Click(object sender, EventArgs e)
        {
            String databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string Delete = $@"DELETE FROM listing;";

                    using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                    {
                        command.ExecuteNonQuery();
                    }
                    MessageBox.Show("listing Data Deleted!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }
    }
}
