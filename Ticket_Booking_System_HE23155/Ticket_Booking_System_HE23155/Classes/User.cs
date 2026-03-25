using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ticket_Booking_System_HE23155.Classes;

namespace Ticket_Booking_System_HE23155
{
    internal class User
    {

        protected int userID;
        protected string firstName;
        protected string lastName;
        protected string email;
        protected string password;
        protected string userType = "customer";
        protected long phone;
        protected bool status;
        protected string companyName;
        protected string notification;





        //Bun EVERITHING WORKS AND SAVES TO THE RIGHT TABLE
        //ADDS NEW USER TO THE DATABASE, CHECKS IF EMAIL EXISTS IN ANY TABLE BEFORE INSERTING, DEFAULT USER TYPE IS CUSTOMER
        public void Register()
        {
            Administrator admin = new Administrator();
            bool existsCustomerResultUser = true;
            bool existsCustomerResultOrganizer = true;
            bool existsCustomerResultAdmin = true;
            string queryStringCustomer = $"SELECT EXISTS ( select 1 from user where email = '{email}');";
            string queryStringOrganizer = $"SELECT EXISTS (select 1 from organizer where email = '{email}');";
            string queryStringAdmin = $"SELECT EXISTS (select 1 from administrator where email = '{email}');";
            //Check if email exists in tables 
            existsCustomerResultUser = General.ExistsInTable(queryStringCustomer);
            existsCustomerResultOrganizer = General.ExistsInTable(queryStringOrganizer);
            existsCustomerResultAdmin = General.ExistsInTable(queryStringAdmin);

            //ADD CONDITION TO CHECK IF EMAIL EXISTS IN ANY TABLE BEFORE INSERTING NEW USER
            if (userType == "organizer" && existsCustomerResultOrganizer != true && existsCustomerResultUser != true && existsCustomerResultAdmin != true)
            {
                string queryString = $"INSERT INTO ticket_booking_system.organizer (firstName, lastName, email, phone, password, status, companyName) " +
                    $"VALUES ('{firstName}', '{lastName}', '{email}', {phone}, '{password}', {status}, '{companyName}');";
                General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
                
                MessageBox.Show(admin.AddUser());
            }
            else if (userType == "admin" && existsCustomerResultOrganizer != true && existsCustomerResultUser != true && existsCustomerResultAdmin != true)
            {
                string queryString = $"INSERT INTO ticket_booking_system.administrator (firstName, lastName, email, phone, password, status, notification_ID) " +
                    $"VALUES ('{firstName}', '{lastName}', '{email}', {phone}, '{password}', {status}, 1);";
                General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
                MessageBox.Show(admin.AddUser());
            }
            else if (userType == "customer" && existsCustomerResultOrganizer != true && existsCustomerResultUser != true && existsCustomerResultAdmin != true)
            {
                string queryString = $"INSERT INTO ticket_booking_system.user (firstName, lastName, email, phone, password, status) " +
                    $"VALUES ('{firstName}', '{lastName}', '{email}', {phone}, '{password}', {status});";
                General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
                MessageBox.Show(admin.AddUser());
            }
            else
            {
                MessageBox.Show("Email already exists!");
            }
        }

        //Bun AND IT CHECKS FOR ALL USER TYPES AND IF THEY ARE ACTIVE
        public (bool, string) Login()
        {
            
            string queryStringCustomer = $"SELECT EXISTS ( select 1 from user where email = '{email}' and password = '{password}' and status = 1);";

            try
            {
                using (MySqlConnection connection = new MySqlConnection(
                           General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system")))
                {
                    MySqlCommand commandCustomer = new MySqlCommand(queryStringCustomer, connection);
                    commandCustomer.Connection.Open();
                    bool existsCustomer = Convert.ToBoolean(commandCustomer.ExecuteScalar());// RETURNS TRUE OF FALSE IF THE MySQL QUERRY IS TRUE
                    commandCustomer.Connection.Close();
                    if (existsCustomer == true)
                     {
                         MessageBox.Show("OK");
                         
                        string userType = "customer";
                        return (true, userType);                        
                        
                     }
                     
                    else if (existsCustomer==false)
                    {
                        string queryStringOrganizer = $"SELECT EXISTS ( select 1 from organizer where email = '{email}' and password = '{password}');";
                        MySqlCommand commandOrganizer = new MySqlCommand(queryStringOrganizer, connection);
                        commandOrganizer.Connection.Open();
                        bool existsOrganizer = Convert.ToBoolean(commandOrganizer.ExecuteScalar());
                        commandOrganizer.Connection.Close();
                        if (existsOrganizer == true)
                        {
                            MessageBox.Show("OK");
                            string userType = "organizer";
                            return (true, userType);
                        }
                        else if (existsOrganizer == false)
                        {
                            string queryStringAdmin = $"SELECT EXISTS ( select 1 from administrator where email = '{email}' and password = '{password}');";
                            MySqlCommand commandAdmin = new MySqlCommand(queryStringAdmin, connection);
                            commandOrganizer.Connection.Open();
                            bool existsAdmin = Convert.ToBoolean(commandAdmin.ExecuteScalar());
                            commandAdmin.Connection.Close();
                            if (existsAdmin == true)
                            {
                                MessageBox.Show("OK");
                                string userType = "administrator";
                                return (true, userType);
                            }
                        }
                        
                    }

                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return (false,"XXX");

        }

        //Bun UPDATES USER PROFILE IN THE DATABASE ACCORDING TO USER ID
        public void UpdateAccount()
        {
            
            // get the user id from the db when login to be eassyer
            // Code for updating user profile
            int ID = userID;
           
            string queryString = $"UPDATE user SET firstName = '{firstName}', lastName = '{lastName}', " +
                $"email = '{email}', phone = {phone}, password = '{password}'  WHERE user_ID = {ID};";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

            MessageBox.Show(ID.ToString());

        }

        

        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }
        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public long Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public bool Status
        {
            get { return status; }
            set { status = value; }
        }

        public string UserType
        {
            get { return userType; }
            set { userType = value; }
        }

        public string CompanyName
        {
            get { return companyName; }
            set { companyName = value; }
        }

        public string Notification
        {
            get { return notification; }
            set { notification = value; }
        }

    }
}
