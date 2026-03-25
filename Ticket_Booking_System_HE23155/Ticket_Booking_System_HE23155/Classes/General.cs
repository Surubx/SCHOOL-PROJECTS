using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class General
    {
        public int tempUID = 0;
        
        public static int TempUID
        {
            get; set;
        }

        


        public static void CreateQuerry(string queryString, string connectionString)
        {
            try
            {
                using (MySqlConnection connection = new MySqlConnection(
                           connectionString))
                {
                    MySqlCommand command = new MySqlCommand(queryString, connection);
                    command.Connection.Open();
                    command.ExecuteNonQuery();
                    MessageBox.Show("OK");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }


        //Bun
        //RETURNS INT VALUE FROM QUERRY
        public static int CreateQuerryInt(string queryString, string connectionString)
        {
            int result = 0;
            try
            {
                using (MySqlConnection connection = new MySqlConnection(
                           connectionString))
                {
                    MySqlCommand command = new MySqlCommand(queryString, connection);
                    command.Connection.Open();
                    result = Convert.ToInt32(command.ExecuteScalar());

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            return result;
        }

        //Bun returns user ID based on email and password
        public static int GetUserID(string table, string column, string email, string password)
        {

            try
            {
                int userID = 0;
                string queryString = $"SELECT {column} FROM {table} WHERE email = '{email}' AND password = '{password}';";
                string connectionUserName = "root";
                string connectionUserPassword = "Castravete";
                string connectionStringLogin = $"server=localhost; port=3306; user = {connectionUserName}; password = {connectionUserPassword}; " +
                    $"database = ticket_booking_system;";
                userID = CreateQuerryInt(queryString, connectionStringLogin);
                return userID;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return 0;
            }
        }
        //!!!!!NEVER USED!!!!!
        //Bun returns user detail based on condition value
        public static string GetUserDetailByValue(string table, string column, string conditionColumn, int conditionValue)
        {
            try
            {
                string userDetail = "";
                string queryString = $"SELECT {column} FROM {table} WHERE {conditionColumn} = '{conditionValue}';";
                string connectionUserName = "root";
                string connectionUserPassword = "Castravete";
                string connectionStringLogin = $"server=localhost; port=3306; user = {connectionUserName}; password = {connectionUserPassword}; " +
                    $"database = ticket_booking_system;";
                userDetail = Convert.ToString(CreateQuerryInt(queryString, connectionStringLogin));
                return userDetail;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return "";
            }
        }

        //Bun
        public static string ConnectionMySQLString(string connectionUserName, string connectionPassword, string connectionDatabase)
        {
            return $"server=localhost; port=3306; user = {connectionUserName}; password = {connectionPassword}; database = {connectionDatabase};";
        }

        //Bun
        //DISPLAYS DATA FROM DATATABLE
        public static System.Data.DataTable GetDisplayData(string queryString, string connection)
        {
            try
            {
                using (MySqlConnection sqlConnection = new MySqlConnection(connection))
                {
                    MySqlCommand sqlCommand = new MySqlCommand(queryString, sqlConnection);
                    MySqlDataAdapter sqlDataAdapter = new MySqlDataAdapter(sqlCommand);
                    System.Data.DataTable dataTable = new System.Data.DataTable();
                    sqlDataAdapter.Fill(dataTable);
                    return dataTable;
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                return null;
            }
            

        }


        //Returns a bool if exists, checks if exists in table (uerEmail, etc)
        public static bool ExistsInTable(string queryString)
        {
            using (MySqlConnection connection = new MySqlConnection(
                           General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system")))
            {
                MySqlCommand command = new MySqlCommand(queryString, connection);
                command.Connection.Open();
                bool existsCustomer = Convert.ToBoolean(command.ExecuteScalar());// RETURNS TRUE OF FALSE IF THE MySQL QUERRY IS TRUE
                command.Connection.Close();
                return existsCustomer;
            }
        }

    }

}
