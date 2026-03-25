using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Venue
    {

        private int venueID;
        private string venueName;
        private string venueAddress;
        private int venueTotalSeats;
        private int venueRemainingSeats;

        //Bun ADDS NEW VENUE
        public void AddVenue()
        {
            string queryString = $"INSERT INTO ticket_booking_system.venue (venueName, venueAddress, venueTotalSeats, venueRemainingSeats) " +
                $"VALUES ('{venueName}', '{venueAddress}', '{venueTotalSeats}', {venueRemainingSeats});";

            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

        }

        //Bun UPDATES VENUE DETAILS
        public void UpdateVenue()
        {
            string queryString = $"UPDATE ticket_booking_system.venue  SET venueName = '{venueName}', venueAddress = '{venueAddress}', venueTotalSeats = '{venueTotalSeats}', " +
                $"venueRemainingSeats = {venueTotalSeats} WHERE venue_ID = {venueID};";

            General.CreateQuerry(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
        }

        //Bun DISPLAYS ALL VENUES IN A DATATABLE
        public static DataTable DisplayVenues()
        {
            string queryString = "SELECT * FROM ticket_booking_system.venue;";
            DataTable dt = General.GetDisplayData(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            
            return dt;
        }

        public int VenueID
        {
            get { return venueID; }
            set { venueID = value; }
        }

        public string VenueName
        {
            get { return venueName; }
            set { venueName = value; }
        }

        public string VenueAddress
        {
            get { return venueAddress; }
            set { venueAddress = value; }
        }

        public int VenueTotalSeats
        {
            get { return venueTotalSeats; }
            set { venueTotalSeats = value; }
        }

        public int VenueRemainingSeats
        {
            get { return venueRemainingSeats; }
            set { venueRemainingSeats = value; }
        }



    }
}
