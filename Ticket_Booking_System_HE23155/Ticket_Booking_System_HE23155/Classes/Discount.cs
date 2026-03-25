using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Discount
    {


        private string discountCode;
        private double discountPercent;

        public string DscountCode
        {
            get { return discountCode; }
            set { discountCode = value; }
        }

        public double DiscountPercent
        {
            get { return discountPercent; }
            set { discountPercent = value; }
        }

        public static int ApplyDiscount()
        {
            return 15;
        }



    }
}
