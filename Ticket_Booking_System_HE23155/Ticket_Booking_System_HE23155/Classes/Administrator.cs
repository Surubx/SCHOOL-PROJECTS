using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Ticket_Booking_System_HE23155.Classes;

namespace Ticket_Booking_System_HE23155
{
    internal class Administrator : User
    {
        
        private new string notification;
        

        public new string Notification
        {
            get { return notification; }
            set { notification = value; }
        }

        //Bun
        public string AddUser()
        {
            
            string message = "User Added";
            return message;
        }
        //BUN
        //Insert emmail of user to be deleted
        public void DeleteUser(string userTypeTable, string targetEmail)//NEEDS IMPLEMENTATION
        {
            string queryString = $"DELETE FROM ticket_booking_system.{userTypeTable} WHERE email = '{targetEmail}';";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

        }
        //BUN
        //Insert table name and email of user to be disactivated
        public void DisactivateUser(string userTypeTable, string targetEmail)//NEEDS IMPLEMENTATION
        {
            string queryString = $"UPDATE {userTypeTable} SET status = 0 WHERE email = '{targetEmail}';";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
        }
        //BUN
        //Insert table name and email of user to be activated
        public void ActivateUser(string userTypeTable, string targetEmail)//NEEDS IMPLEMENTATION
        {
            string queryString = $"UPDATE {userTypeTable} SET status = 1 WHERE email = '{targetEmail}';";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
        
        }
        //BUN
        public void ApproveEvent( int adminID, int eventID)
        {           
            //ADD QUERRY TO SAVE DATA TO APPROVED EVENTS TABLE
            string queryString1 = $"INSERT INTO aproved_event (aprovedStatus, administrator_ID, event_ID) VALUES (1, {adminID}, {eventID})";
            General.CreateQuerry(queryString1, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

        }
        //BUN
        //REPORTS TICKETS SOLD AND PROFIT FOR EACH EVENT, RETURN DATA TABLE
        public DataTable Reports()
        {
            DataTable dt = new DataTable();
            //show aproved_events and tickets sold and total earnings by price*tickets sold
            string querry = "SELECT  event.eventName, venue.venueName, event.eventDate, event.price AS Price_Per_Seat," +
                " venue.venueTotalSeats, venue.venueRemainingSeats, (venue.venueTotalSeats - venue.venueRemainingSeats) AS Tickets_Sold," +
                " ((venue.venueTotalSeats - venue.venueRemainingSeats) * event.price) AS Profit_GBP FROM aproved_event " +
                "INNER JOIN event ON aproved_event.event_ID = event.event_ID INNER JOIN venue ON event.venue_ID = venue.venue_ID;";
            dt = General.GetDisplayData(querry, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            return dt;
        }

        //refunds remaining seats +1 by inseting the ID on the ticket
        public void HandleRefunds(int ticketID)
        {
            //Returns the venue_ID by ticket_ID
            string querryStringVenueID = $"SELECT venue.venue_ID FROM ticket INNER JOIN aproved_event ON ticket.aproved_event_ID = aproved_event.aproved_event_ID " +
                $"INNER JOIN event ON aproved_event.event_ID = event.event_ID INNER JOIN venue ON Event.venue_ID = venue.venue_ID WHERE ticket.ticket_ID = {ticketID};";
            string venID = Convert.ToString(General.CreateQuerryInt(querryStringVenueID, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system")));

            //DO venue REMAINING SEATS +1
            string queryString = $"UPDATE ticket_booking_system.venue  SET venueRemainingSeats = venueRemainingSeats +1 WHERE venue_ID = {venID};";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));


        }

        //BUN UPDATES NOTIFICATION IN DB
        public void SendNotification(string notification)
        {
            string querry = $"UPDATE notification SET notificationText = '{notification}' WHERE notification_ID = 1;";
            General.CreateQuerry(querry, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
        
        }



    }
}
