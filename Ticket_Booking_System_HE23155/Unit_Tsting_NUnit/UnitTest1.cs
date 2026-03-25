using Microsoft.ApplicationInsights.Extensibility.Implementation;
using Ticket_Booking_System_HE23155;


namespace Unit_Tsting_NUnit
{
    public class Tests
    {
        [SetUp]
        public void Setup()
        {
            
        }

        [Test]
        public void Test1()
        {
            Assert.Pass();
        }
        //=========================================USER TESTING=============================================
        int userID;
        protected string firstName;
        protected string lastName;
        protected string email;
        protected string password;
        protected string userType = "customer";
        protected long phone;
        protected bool status;
        protected string companyName;
        protected string notification;
        
        
        public int UserID
        {
            get { return userID; }
            set { userID = value; }
        }

        public string FirstName
        {
            get { return firstName; }
            set { firstName = value; }
        }
        public string LastName
        {
            get { return lastName; }
            set { lastName = value; }
        }

        public string Email
        {
            get { return email; }
            set { email = value; }
        }

        public string Password
        {
            get { return password; }
            set { password = value; }
        }

        public long Phone
        {
            get { return phone; }
            set { phone = value; }
        }

        public bool Status
        {
            get { return status; }
            set { status = value; }
        }

        public string UserType
        {
            get { return userType; }
            set { userType = value; }
        }

        public string CompanyName
        {
            get { return companyName; }
            set { companyName = value; }
        }

        public string Notification
        {
            get { return notification; }
            set { notification = value; }
        }

        [Test]
        public void Test_UserID_get_set()
        {
            UserID = 33;
            Assert.That(userID,Is.EqualTo(UserID));
        }

        [Test]
        public void Test_FirstName_get_set()
        {
            FirstName = "Alex";
            Assert.That(firstName, Is.EqualTo(FirstName));
        }
        [Test]
        public void Test_LastName_get_set()
        {
            LastName = "Costel";
            Assert.That(lastName, Is.EqualTo(LastName));
        }
        [Test]
        public void Test_Email_get_set()
        {
            Email = "ceva@mail";
            Assert.That(email, Is.EqualTo(Email));
        }
        [Test]
        public void Test_Password_get_set()
        {
            Password = "a12";
            Assert.That(password, Is.EqualTo(Password));
        }
        [Test]
        public void Test_Phone_get_set()
        {
            Phone = 3425;
            Assert.That(phone, Is.EqualTo(Phone));
        }
        [Test]
        public void Test_Status_get_set()
        {
            Status = true;
            Assert.That(status, Is.EqualTo(Status));
        }
        [Test]
        public void Test_UserType_get_set()
        {
            UserType = "admin";
            Assert.That(userType, Is.EqualTo(UserType));
        }
        [Test]
        public void Test_CompanyName_get_set()
        {
            CompanyName = "Berberita";
            Assert.That(companyName, Is.EqualTo(CompanyName));
        }

        [Test]
        public void Test_Notification_get_set()
        {
            Notification = "some text";
            Assert.That(notification, Is.EqualTo(Notification));
        }

        //===============================INTEGRATION TESTING==================================
        
        [Test]
        public void Genetal_CreateQuerry_()
        {
            User user = new User();
            user.Email = "test";
            Assert.That(user.Email, Is.EqualTo("test"));
        }


    }
        


}
