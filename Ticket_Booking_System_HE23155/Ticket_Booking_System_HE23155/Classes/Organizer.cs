using Org.BouncyCastle.Bcpg;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Organizer : User
    {
        
        private new string companyName;
        
        public new string CompanyName
        {
            get { return companyName; }
            set { companyName = value; }
        }

        //Bun
        public void CreateEvent()
        {

            MessageBox.Show("Event Created");

        }

        //Bun
        public void UpdateEvent() 
        {
            MessageBox.Show("Event Updated");
        }

        //Bun Returns a DataTable with all events from the database
        public static DataTable DisplayEvents()
        {
            string queryString = "SELECT * FROM ticket_booking_system.event;";
            DataTable dt = General.GetDisplayData(queryString, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

            return dt;
        }



    }
}
