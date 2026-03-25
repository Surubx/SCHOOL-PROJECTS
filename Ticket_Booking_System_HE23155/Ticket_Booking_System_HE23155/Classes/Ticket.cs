using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Ticket
    {

        private int ticketID;
        private string customerName;
        private int seatNumber;
        private string venue;
        private string eventName;
        private double price;
        private DateTime time;
        private DateTime date;


        //use DataReader and make method return all the columns
        //BUN FORMATS AND RETURNS THE TICKET THAT HAS JUST BEEN BOUGHT
        public string ShowTicket(int currentTicketID, double discount)
        {
            //querry to create ticket SHOWS THE TICKET THAT HAS JUST BEEN BOUGHT
            string querry = $"SELECT ticket.ticket_ID, ticket.user_ID, user.firstName, user.lastName, user.email," +
                $"ticket.aproved_event_ID, event.eventName, event.eventType, event.eventDate, event.eventTime," +
                $" event.price, event.venue_ID, venue.venueName, venue.venueAddress, ticket.payment_ID," +
                $" payment.paymentDate FROM ticket INNER JOIN user ON ticket.user_ID = user.user_ID " +
                $"INNER JOIN aproved_event on ticket.aproved_event_ID = aproved_event.aproved_event_ID " +
                $"INNER JOIN event ON aproved_event.event_ID = event.event_ID " +
                $"INNER JOIN venue ON event.venue_ID = venue.venue_ID INNER JOIN payment ON ticket.payment_ID = payment.payment_ID" +
                $" WHERE ticket.ticket_ID = {currentTicketID};";
            string formatedTicket = "";
            
            string conStr = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
            MySqlConnection conn = new MySqlConnection(conStr);
            MySqlCommand cmd = new MySqlCommand(querry, conn);
            cmd.Connection.Open();
            
            MySqlDataReader reader = cmd.ExecuteReader();
            
            

            while (reader.Read())
            {
                string eventName = reader["eventName"].ToString();
                string ticketID = reader["ticket_ID"].ToString();
                string eventType = reader["eventType"].ToString();
                string firstName = reader["firstName"].ToString();
                string lastName = reader["lastName"].ToString();
                string email = reader["email"].ToString();
                DateTime eventDate = Convert.ToDateTime(reader["eventDate"]);
                string eventTime = reader["eventTime"].ToString();
                string venueAddress = reader["venueAddress"].ToString();
                string venueName = reader["venueName"].ToString();
                string price = reader["price"].ToString();
                double finalPrice = Convert.ToDouble(price) - (Convert.ToDouble(price) * discount / 100);
                DateTime paymentDate = Convert.ToDateTime(reader["paymentDate"]);
                string shape = new string('=', 35);

                //!!!!!!!!!!!!!!!CONTINUE THE TICKET MODEL AND MAKE THE APPROVED EVENT JOIN TO SHOW SEATS AND IMAGES....
                //AND DO -1 REMAINING SEATS AFTER TICKET IS BOOKED
                formatedTicket = $"{shape}\n\t\t\tHE23155\n{shape}\n\t\t\t{eventName}\n{shape}\n\nID:\t\t\t{ticketID}\nEVENT TYPE:\t{eventType}\n" +
                    $"Customer:\t\t{firstName}\n\t\t\t{lastName}\n\t\t\t{email}\n\nEvent Start:\t{eventDate.ToString("yyy-MM-dd")}\n" +
                    $"At:\t\t\t{eventTime}\nAddress:\t\t{venueAddress}\nLocation:\t\t{venueName}\n" +
                    $"Price:\t\t\t{finalPrice} $\nPurchased:\t\t{paymentDate.ToString("yyyy-MM-dd")}\n\n{shape}\n======THANK YOU FOR USING US======\n{shape}";
                return formatedTicket;
            }
            return formatedTicket;
            
        }

        public int TicketID { get => ticketID; set => ticketID = value; }

        public string CustomerName { get => customerName; set => customerName = value; }

        public int SeatNumber { get => seatNumber; set => seatNumber = value; }

        public string Venue { get => venue; set => venue = value; }

        public string EventName { get => eventName; set => eventName = value; }

        public double Price { get => price; set => price = value; }

        public DateTime Time { get => time; set => time = value; }

        public DateTime Date { get => date; set => date = value; }



    }
}
