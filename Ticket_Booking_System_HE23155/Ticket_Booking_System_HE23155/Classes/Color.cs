using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Color
    {

        public string red;
        public string green;

        public static (string,string) TextboxTextColor()
        {
            string red = "255,0,0";
            string green = "0,255,0";
            return (red,green);
        }



    }
}
