using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Event
    {

        private int eventID;
        private string eventName;
        private string eventType;
        private string eventDate;
        private string eventTime;
        private int eventRemainingSeats;
        private double eventPrice;
        private BinaryExpression eventImage;
        private int venueID;
        private int photoID;
        private int organizerID;

        //Bun ADD NEW EVENT
        public void AddEvent()
        {
            string queryString = $"INSERT INTO ticket_booking_system.event (eventName, eventType, eventDate, eventTime, price, venue_ID, photo_ID, " +
                $"organizer_ID) VALUES ('{eventName}', '{eventType}', '{eventDate}', '{eventTime}', {eventPrice}, {venueID}, {photoID}, {organizerID});";

            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

        }
        //Bun UPDATES EVENT DETAILS
        public void UpdateEvent()
        {
            string queryString = $"UPDATE ticket_booking_system.event  SET eventName = '{eventName}', eventType = '{eventType}', " +
                $"eventDate = '{eventDate}', eventTime = '{eventTime}', price = {eventPrice}, venue_ID = {venueID}, photo_ID = {photoID}, organizer_ID = {organizerID} WHERE event_ID = {eventID};";

            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
        
        }

        //UPDATES THE AVAILABLE SEATS IN VENUE 
        public void AvailableSeats(int ticketID)
        {
            //Returns the venue_ID by ticket_ID
            string querryStringVenueID = $"SELECT venue.venue_ID FROM ticket INNER JOIN aproved_event ON ticket.aproved_event_ID = aproved_event.aproved_event_ID " +
                $"INNER JOIN event ON aproved_event.event_ID = event.event_ID INNER JOIN venue ON Event.venue_ID = venue.venue_ID WHERE ticket.ticket_ID = {ticketID};";
            string venID = Convert.ToString(General.CreateQuerryInt(querryStringVenueID, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system")));

            //Does available seats -1 by venue_Id
            string queryString = $"UPDATE ticket_booking_system.venue  SET venueRemainingSeats = venueRemainingSeats -1 WHERE venue_ID = {venID};";
            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

        }

        public int EventID { get => eventID; set => eventID = value; }

        public string EventName { get => eventName; set => eventName = value; }

        public string EventType { get => eventType; set => eventType = value; }

        public string EventDate { get => eventDate; set => eventDate = value; }

        public string EventTime { get => eventTime; set => eventTime = value; }

        public int EventRemainingSeats { get => eventRemainingSeats; set => eventRemainingSeats = value; }

        public double EventPrice { get => eventPrice; set => eventPrice = value; }

        public BinaryExpression EventImage { get => eventImage; set => eventImage = value; }

        public int VenueID { get => venueID; set => venueID = value; }
        public int PhotoID { get => photoID; set => photoID = value; }
        public int OrganizerID { get => organizerID; set => organizerID = value; }



    }
}
