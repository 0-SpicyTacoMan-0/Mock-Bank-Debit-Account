using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_project_windows_form
{
    public partial class Form4 : Form
    {
        private long _accountID;

        public Form4(long AccountID)
        {
            InitializeComponent();
            _accountID = AccountID;
        }
          
        

        

        private void Form4_Load(object sender, EventArgs e)
        {
            
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            
            
        }

        private void checkBox5_CheckedChanged(object sender, EventArgs e)
        {
          
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();
                    string UpdateQuery = $@"UPDATE Account SET AccountName = @accountName,   Balance = @balance WHERE AccountID = @ID;";//$@"INSERT Account (AccountName, SpendingBudget, ExpenseVault, SavingsVault) VALUES ('{textBox1}', '{textBox3}', '{textBox2}', '{textBox4}');";
                    using (SQLiteCommand command = new SQLiteCommand(UpdateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@accountName", textBox1.Text);
                     
                        //command.Parameters.AddWithValue("@expenseVault", textBox2.Text);
                        //command.Parameters.AddWithValue("@savingsVault", textBox4.Text);
                        command.Parameters.AddWithValue("@ID", _accountID);
                        command.Parameters.AddWithValue("@balance", 0);
                        command.ExecuteNonQuery();
                    }
                    //string UpdateVaults = $@"UPDATE ExpenseVault SET Name = @Name;";
                    //using (SQLiteCommand command = new SQLiteCommand(UpdateVaults, connection))
                    //{
                    //    command.Parameters.AddWithValue("@Name", textBox2.Text);
                    //    command.ExecuteNonQuery();
                    //}


                    MessageBox.Show("Successfully created account!");
                    Form3 F3 = new Form3();
                    F3.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ERROR - " +  ex.Message);  
            }
                 
        }

       
    }
}
