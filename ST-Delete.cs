using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity.ModelConfiguration.Configuration;
using System.Data.SQLite;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NEA_project_windows_form
{
    public partial class ST_Delete : Form
    {

        private string _AccountID;
        public ST_Delete(string AccountID)
        {
           _AccountID = AccountID;
            InitializeComponent();
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

       

        private void ST_Delete_Load(object sender, EventArgs e)
        {
            // string[] arr = { "car", "bugatti", "BMW" };

            //Put all the standingOrder names into the combo box. then allow the user to select the name and choose to delete that standing order that correlates with that StandingOrder Name
            //Retrieve first and then put into combo box (SI)


            // StandingOrdercomboBox.Items.AddRange(arr);

            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();


                    string CrossQueryAccOwnerToST = $@" SELECT  st.StandingOrderID, st.StandingOrderName AS 'NAME', st.StandingOrderAmount AS 'AMOUNT', st.StandingOrderWindow AS 'TIME FRAME' FROM StandingOrders AS st INNER JOIN AccountOwner AS ao ON ao.StandingOrderID = st.StandingOrderID WHERE ao.AccountID = @accID;";
                    using (SQLiteCommand command = new SQLiteCommand (CrossQueryAccOwnerToST, connection))
                    {
                        command.Parameters.AddWithValue("@accID", _AccountID);

                        SQLiteDataAdapter temp = new SQLiteDataAdapter(command);
                        DataTable StandingOrdersTable = new DataTable();
                        temp.Fill (StandingOrdersTable);

                        dataGridView1.DataSource = StandingOrdersTable;

                    }
                   
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " + ex.Message);
            }




        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            //dataGridView1.MultiSelect = false; [add if needed, delete if not needed]
            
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

                            int StandingOrderID = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["StandingOrderID"].Value);

                        

                            string Delete = $@"DELETE FROM StandingOrders WHERE StandingOrderID = @stID;";

                            using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                            {
                                command.Parameters.AddWithValue("@stID", StandingOrderID);
                                command.ExecuteNonQuery();
                            }

                        string Delete2 = $@"DELETE FROM AccountOwner WHERE StandingOrderID = @stID;";

                        using (SQLiteCommand command = new SQLiteCommand(Delete, connection))
                        {
                            command.Parameters.AddWithValue("@stID", StandingOrderID);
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


                    string CrossQueryAccOwnerToST = $@" SELECT  st.StandingOrderID, st.StandingOrderName AS 'NAME', st.StandingOrderAmount AS 'AMOUNT', st.StandingOrderWindow AS 'TIME FRAME' FROM StandingOrders AS st INNER JOIN AccountOwner AS ao ON ao.StandingOrderID = st.StandingOrderID WHERE ao.AccountID = @accID;";
                    using (SQLiteCommand command = new SQLiteCommand(CrossQueryAccOwnerToST, connection))
                    {
                        command.Parameters.AddWithValue("@accID", _AccountID);

                        SQLiteDataAdapter temp = new SQLiteDataAdapter(command);
                        DataTable StandingOrdersTable = new DataTable();
                        temp.Fill(StandingOrdersTable);

                        dataGridView1.DataSource = StandingOrdersTable; 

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
