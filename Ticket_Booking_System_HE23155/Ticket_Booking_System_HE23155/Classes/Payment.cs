using MySql.Data.MySqlClient;
using MySqlX.XDevAPI.Relational;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Ticket_Booking_System_HE23155.Classes
{
    internal class Payment
    {

        private int paymentId;
        private double price;
        private string customerName;
        private int cardNumber;
        private DateTime paymentDate;
        //BUN
        //Insert card number, name on card, payment date into payment table
        public void Pay(int card, string name, string date)
        {
            string querry = $"INSERT INTO payment (cardNumber, nameOnCard, paymentDate) VALUES ({card}, '{name}', '{date}')";
            string conn = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
            
            General.CreateQuerry(querry, conn);
            
        }

        public static bool Refund()
        {
            return true;
        }

        public static bool TransactionStatus()
        {
            return true;
        }

        public int PaymentId { get => paymentId; set => paymentId = value; }

        public double Price { get => price; set => price = value; }

        public string CustomerName { get => customerName; set => customerName = value; }

        public int CardNumber { get => cardNumber; set => cardNumber = value; }

        public DateTime PaymentDate { get => paymentDate; set => paymentDate = value; }


    }
}
