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
using System.Net.Mail;
using System.Net;
using System.Web;
using System.Data.SqlClient;
using System.Data.Entity.Core.Metadata.Edm;


namespace NEA_project_windows_form
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string databaseFile = @"..\..\Wise Bank.db";

            string connectionString = $"Data Source ={databaseFile};Version=3;";

            string UserInputEmail = textBox1.Text;

            string UserInputPIN = textBox2.Text;

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();

                    string PIN = "SELECT PIN FROM AccountHolder WHERE Email = @UserEmail";
                    SQLiteCommand command = new SQLiteCommand(PIN, connection);
                     
                         command.Parameters.AddWithValue("@UserEmail", UserInputEmail);

                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read()) // all this does is check if something is actually read or not, WOWWEEEE. also this means if reader.read is true, 
                        {
                            string databasePIN = reader["PIN"].ToString();
                            if (databasePIN == UserInputPIN)
                            {
                                MessageBox.Show("Account Found!  Please Verify your identity Below, Thank you!");
                            }
                            else
                            {
                                MessageBox.Show("Account Not Found!");
                            }
                        }
                        else { MessageBox.Show("Account Not Found!"); } // this will be used if reader.read is false , meanin if email is incorrect then this will happen
                    }
                    
                     
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Error - " +  ex.Message);
            }
        }


        public class EmailSender
        {
            public static void SendEmail(string to, string Heading, string Content)
            {
                try
                {
                    MailMessage mail = new MailMessage();

                    mail.From = new MailAddress("mehrnea4@gmail.com");
                    mail.To.Add(to);
                    mail.Subject = Heading;
                    mail.Body = Content;

                    SmtpClient Email = new SmtpClient("smtp.gmail.com", 587);                                  // Simple Mail Transfer Protocol = smtp,  smtp.gmail.com = gmail server, email sent on 587 port
                    Email.Credentials = new NetworkCredential("mehrnea4@gmail.com", "mjkm zmmk cmwl nikk");    // sender details
                    Email.EnableSsl = true;                                                                    // security (encryption)

                    Email.Send(mail);                                                                          // sends mail
                    MessageBox.Show("Verification code sent. Remember to check Spam");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error" +  ex.Message);
                }
            }
        }

        public class VerificationCodeCreator
        {
            public static string VerificationCode = ""; 
           
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Random RandomNumberGenerator = new Random();
            int RandomNumber = RandomNumberGenerator.Next(1, 10000);
            string VerificationCode = Convert.ToString(RandomNumber); 

            VerificationCodeCreator.VerificationCode = VerificationCode;
            string to = textBox1.Text;  
            EmailSender.SendEmail(to, "Wise Bank Login - Verification Code", VerificationCode);
        }

        private void button3_Click(object sender, EventArgs e)
        {

            string UserInputEmail = textBox1.Text;

            string UserInputPIN = textBox2.Text;


            string databaseFile = @"..\..\Wise Bank.db";
            string connectionString = $"Data Source ={databaseFile};Version=3;";

            try
            {
                using (SQLiteConnection connection = new SQLiteConnection(connectionString))
                {
                    connection.Open();


                    string UserName = "SELECT Forename, Surname FROM AccountHolder WHERE Email = @Email";
             

                    

                    SQLiteCommand Command = new SQLiteCommand(UserName, connection);  // fix! connection to database not established!
            
                    Command.Parameters.AddWithValue("@Email", UserInputEmail);
     

                    SQLiteDataReader reader = Command.ExecuteReader();
                    if (reader.Read()) 
                    {

                        string DatabaseForename = reader["Forename"].ToString();
                        string DatabaseUsername = reader["Surname"].ToString();

                        if (textBox3.Text == VerificationCodeCreator.VerificationCode)
                        {
                            MessageBox.Show("Welcome " + DatabaseForename + " " + DatabaseUsername);

                            

                            
                                
                                
                                    

                                    string PIN = "SELECT PIN FROM AccountHolder WHERE Email = @UserEmail";
                                    SQLiteCommand command = new SQLiteCommand(PIN, connection);

                                    command.Parameters.AddWithValue("@UserEmail", UserInputEmail);

                                    SQLiteDataReader reader2 = command.ExecuteReader();
                            reader2.Read();
                                    
                                        
                                            string databasePIN = reader2["PIN"].ToString();
                            reader2.Close();
                                             
                                    

                                    
                                

                            
                            

                            string GetAccountHolderID = "SELECT AccountHolderID FROM AccountHolder WHERE PIN = @databasePIN"; //WHERE PIN IS EQUAL 
                            SQLiteCommand command1 = new SQLiteCommand(GetAccountHolderID, connection);
                            command1.Parameters.AddWithValue("@databasePIN", databasePIN);
                            SQLiteDataReader reader3 = command1.ExecuteReader();
                            reader3.Read();
                            string AccountHolderID = reader3["AccountHolderID"].ToString();
                            reader3.Close();

                            string GetAccountID = "SELECT AccountID FROM AccountOwner WHERE AccountHolderID = @AccountHolderIDx";
                            SQLiteCommand command2 = new SQLiteCommand(GetAccountID, connection);
                            command2.Parameters.AddWithValue("@AccountHolderIDx", AccountHolderID);
                            SQLiteDataReader reader4 = command2.ExecuteReader();
                            reader4.Read();
                            string AccountID = reader4["AccountID"].ToString();
                            reader4.Close();

                            string GetAccountType = "SELECT TypeOfAccount FROM Account WHERE AccountID = @AccountIDx";
                            SQLiteCommand command3 = new SQLiteCommand(GetAccountType, connection);
                            command3.Parameters.AddWithValue("@AccountIDx", AccountID);
                            SQLiteDataReader reader5 = command3.ExecuteReader();
                            reader5.Read();
                            string TypeOfAccount = reader5["TypeOfAccount"].ToString();
                            reader5.Close();

                            if (TypeOfAccount == "Debit")
                            {
                                Form5 F5 = new Form5(AccountID, AccountHolderID);
                                F5.Show();
                                this.Hide();
                            }

                            //If type of account is debit then open form5

                            DebitST FDst = new DebitST(AccountID, AccountHolderID);
                          

                            

                        }
                        else
                        {
                            MessageBox.Show("Incorrect Verification code, Please Try Again.");
                        }

                    }

                    reader.Close();

                }
            }
            
            catch (Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
