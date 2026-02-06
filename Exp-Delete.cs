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
    public partial class Exp_Delete : Form
    {
        private string _AccountID;
        public Exp_Delete( string AccountID )
        {
            _AccountID = AccountID;
            InitializeComponent();
        }

        private void Exp_Delete_Load(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    //linking ExpenseID to Account ID in Vaults
                    //need to show the vault table not the expense table!
                    string CrossQuery = $@" SELECT  va.VaultID, va.ExpenseID, ex.Name AS 'Name', ex.CollectTime AS 'TIME FRAME', ex.Amount AS 'Amount' FROM ExpenseVault AS ex INNER JOIN Vault AS va ON va.ExpenseID = ex.ExpenseID WHERE va.AccountID = @accID;";
                    using (SQLiteCommand command = new SQLiteCommand(CrossQuery, connection))
                    {
                        command.Parameters.AddWithValue("@accID", _AccountID);

                        SQLiteDataAdapter temp = new SQLiteDataAdapter(command);
                        DataTable ExpensesTable = new DataTable();
                        temp.Fill(ExpensesTable);

                        dataGridView1.DataSource = ExpensesTable;

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";
            if (dataGridView1.SelectedRows.Count >= 1)
            {




                try
                {
                    using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                    {
                        connection.Open();

                        int ExpenseID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["ExpenseID"].Value);



                        string Delete = $@"DELETE FROM ExpenseVault WHERE ExpenseID = @expID;";

                        using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                        {
                            command.Parameters.AddWithValue("@expID", ExpenseID);
                            command.ExecuteNonQuery();
                        }

                        string Delete2 = $@"DELETE FROM Vault WHERE ExpenseID = @expID;";

                        using (SQLiteCommand command = new SQLiteCommand(Delete2, connection))
                        {
                            command.Parameters.AddWithValue("@expID", ExpenseID);
                            command.ExecuteNonQuery();
                        }
                        MessageBox.Show("click the refresh button");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error - " + ex.Message);
                }

            }
            else
            {
                MessageBox.Show("please select a row to delete");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();


                    string CrossQuery = $@" SELECT  va.VaultID, va.ExpenseID, ex.Name AS 'Name', ex.CollectTime AS 'TIME FRAME', ex.Amount AS 'Amount' FROM ExpenseVault AS ex INNER JOIN Vault AS va ON va.ExpenseID = ex.ExpenseID WHERE va.AccountID = @accID;";

                    using (SQLiteCommand command = new SQLiteCommand(CrossQuery, connection))
                    {
                        command.Parameters.AddWithValue("@accID", _AccountID);

                        SQLiteDataAdapter temp = new SQLiteDataAdapter(command);
                        DataTable ExpensesTable = new DataTable();
                        temp.Fill(ExpensesTable);

                        dataGridView1.DataSource = ExpensesTable;

                    }

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }
        }
    }
}
