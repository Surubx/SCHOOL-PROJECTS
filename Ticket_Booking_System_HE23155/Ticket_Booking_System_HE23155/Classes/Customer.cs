using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ticket_Booking_System_HE23155.Classes;

namespace Ticket_Booking_System_HE23155
{
    internal class Customer : User
    {

        private string notification;

        public string Notification
        {
            get { return notification; }
            set { notification = value; }
        }

        //customer click on event, click book ticket, payment tab shows, click pay, return true, main tab shows,
        //ticket shows , download ticket

        //Bun DATA GRID VIEW FILLED WITH APPROVED EVENTS TO BE DISPLAYED TO CUSTOMER
        public void ViewEvents(DataGridView dg)
        {
            //MainPage mainPage = new MainPage();
            //DataTable data = General.GetDisplayData("SELECT aproved_event.aproved_event_ID, aproved_event.aprovedStatus, administrator.administrator_ID, administrator.firstName, administrator.lastName, event.event_ID, event.eventName, event.eventDate, event.eventTime from aproved_event inner join administrator on aproved_event.administrator_ID = administrator.administrator_ID inner join event on aproved_event.event_ID = event.event_ID;", General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            //return data;
            string connectionString = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
            string querry = "SELECT  photos.photo, event.eventName AS 'EVENT', event.eventType AS 'TYPE', venue.venueName AS 'VENUE', " +
                "venue.venueAddress AS 'ADDRESS', event.eventDate AS 'DATE', event.eventTime AS 'TIME', venue.venueRemainingSeats AS 'SEATS', " +
                "event.price, aproved_event.aproved_event_ID FROM aproved_event INNER JOIN event ON aproved_event.event_ID = " +
                "event.event_ID INNER JOIN venue ON event.venue_ID = venue.venue_ID INNER JOIN photos ON event.photo_ID = photos.photo_ID;";
            try
            {
                dg.Rows.Clear();
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    var adapter = new MySqlDataAdapter(querry, conn);
                    var rawTable = new DataTable();
                    adapter.Fill(rawTable);

                    foreach (DataRow row in rawTable.Rows)
                    {
                        if (!(row["photo"] is DBNull))
                        {
                            byte[] bytes = (byte[])row["photo"];
                            if (bytes.Length > 0)
                            {
                                using (var ms = new MemoryStream(bytes))
                                {
                                    var img = new Bitmap(ms); // creates independent image
                                    //ROW NAMES MUST BE AS IN THE TABLE NOW AS IN SQL, CREATE THE COLUMNS FROM DESIGN
                                    dg.Rows.Add(row["photo"], row["EVENT"], row["TYPE"], row["VENUE"], row["ADDRESS"], row["DATE"], row["TIME"], 
                                        row["SEATS"], row["price"], row["aproved_event_ID"]);
                                }
                            }
                        }
                    }
                    for (var i = 0; i <= dg.Rows.Count - 1; i++)
                    {
                        DataGridViewRow row = dg.Rows[i];
                        row.Height = 100;
                    }
                    var imageCol = (DataGridViewImageColumn)dg.Columns["Column4"]; // exact Name
                    if (imageCol != null) imageCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading photos: " + ex.Message);
            }

        }

        //Bun SAVES THE BOOKED TICKET INTO THE DATABASE
        public void BookTicket(int uID, int apEvID, int payID)
        {
            //code to save the ticket
            //save into ticket user id, rowData(selected event id), payment id
            string queryString = $"INSERT INTO ticket_booking_system.ticket (user_ID, aproved_event_ID, payment_ID) VALUES ({uID}, {apEvID}, {payID});";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));


        }

        //Bun
        public static string Discount()
        {
            string discountCode = "15off";
            return discountCode;
        }

        //Bun
        public void MakePayment()
        {
            MessageBox.Show("Payment Accepted");
        }

        //Bun REFUNDS TICKET
        public void CancelRescheduleTicket(int ticketid)
        {
            Administrator admin = new Administrator();
            admin.HandleRefunds(ticketid);
        }
        //BUN RETURN NOTIFICATION AS STRING
        public string ReceiveNotification()
        {
            string querry = $"SELECT notificationText FROM notification WHERE notification_ID = 1;";
            
            //DataTable data = General.GetDisplayData(querry, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            string conStr = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
            MySqlConnection conn = new MySqlConnection(conStr);
            MySqlCommand cmd = new MySqlCommand(querry, conn);
            cmd.Connection.Open();

            MySqlDataReader reader = cmd.ExecuteReader();
            reader.Read();
            string notification = reader["notificationText"].ToString();
            return notification;
        }



    }
}
