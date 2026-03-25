using Google.Protobuf.WellKnownTypes;
using MySql.Data.MySqlClient;
using Org.BouncyCastle.Bcpg;
using Org.BouncyCastle.Utilities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using Ticket_Booking_System_HE23155.Classes;

namespace Ticket_Booking_System_HE23155
{
    public partial class MainPage : Form
    {
        public MainPage()
        {
            InitializeComponent();

            
        }

        

        private void MainPage_Load(object sender, EventArgs e)
        {
            Customer customer = new Customer();

            //HIDE THE TABS
            tabControl1.Appearance = TabAppearance.FlatButtons;
            tabControl1.ItemSize = new Size(0, 1);
            tabControl1.SizeMode = TabSizeMode.Fixed;

            //CREATE EVENT DATETIME PICKER FORMATS & DISPLAY DATA
            dataGridViewUpdateVenue.DataSource = Venue.DisplayVenues();
            tabControl1.SelectedTab = tabLogin;
            dateTimePickerCreateEventEventTime.CustomFormat = "HH:mm:ss";
            dateTimePickerCreateEventEventTime.Format = DateTimePickerFormat.Custom;
            dateTimePickerCreateEventEventTime.ShowUpDown = true;
            dateTimePickerCreateEventEventDate.CustomFormat = "yyyy-MM-dd";
            dateTimePickerCreateEventEventDate.Format = DateTimePickerFormat.Custom;
            //dateTimePickerCreateEventEventDate.ShowUpDown = true;

            //UPDATE EVENT DATETIME PICKER FORMATS & DISPLAY DATA
            dataGridViewUpdateEvent.DataSource = Organizer.DisplayEvents();
            dateTimePickerUpdateEventEventTime.CustomFormat = "HH:mm:ss";
            dateTimePickerUpdateEventEventTime.Format = DateTimePickerFormat.Custom;
            dateTimePickerUpdateEventEventTime.ShowUpDown = true;
            dateTimePickerUpdateEventEventDate.CustomFormat = "yyyy-MM-dd";
            dateTimePickerUpdateEventEventDate.Format = DateTimePickerFormat.Custom;

            dataGridViewCreateEventVenue.ReadOnly = true;
            //comboBoxRegisterUserType.Hide();
            //comboBoxRegisterUserType.Enabled = false;

            hideRegisterFields();

            richTextBoxMainPageNotification.Text = customer.ReceiveNotification();

        }
        //TEMP VARIABLE TO MOVE STUFF ARROUND
        string loggedUserType;
        public string tempUType;
        string rowData;
        int tempPaymentID;
        bool paymentStatus = false;
        int tempUID;
        int tempTicketID;
        string createEventSelectedType;

        //HIDES THE EXTRA FIELDS
        private void hideRegisterFields()
        {


            labelRegisterNotificationID.Hide();
            textBoxRegisterNotification.Hide();
            textBoxRegisterNotification.Enabled = false;
            labelRegisterCompanyName.Hide();
            textBoxRegisterCompanyName.Hide();
            textBoxRegisterCompanyName.Enabled = false;

            labelRegisterSelectUserType.Hide();
            comboBoxRegisterUserType.Hide();
            comboBoxRegisterUserType.Enabled = false;

            richTextBoxMainTicket.Hide();
            richTextBoxMainTicket.Enabled = false;

            buttonMainSaveTicketPng.Hide();
            buttonMainSaveTicketPng.Enabled = false;

            dataGridViewMain.ReadOnly = true;
            dataGridViewCreateEvent.ReadOnly = true;
            dataGridViewAdminTab.ReadOnly = true;
            dataGridViewUpdateVenue.ReadOnly = true;
            dataGridViewUpdateEvent.ReadOnly = true;

            
            richTextBoxMainPageNotification.Enabled = false;
            
        }



        //BUN LOGIN BUTTON CLICK CHECKS CREDENTIALS AND LOGS IN THE USER
        private void buttonLogin_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            loggedUserType = "";
            User user = new User();
            
            try
            {
                user.Email = textBoxLoginEmail.Text;
                user.Password = textBoxLoginPassword.Text;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
                return;
            }
            var(O, userType) = user.Login();
            
            if (O == true && userType == "customer")
            {               
                user.UserID = General.GetUserID("user", "user_ID", textBoxLoginEmail.Text,textBoxLoginPassword.Text);
                labelMainUserID.Text = user.UserID.ToString();
                labelManageAccount.Text = user.UserID.ToString();
                comboBoxRegisterUserType.Hide();
                comboBoxRegisterUserType.Enabled = false;                
                hideRegisterFields();
                tabControl1.SelectedTab = tabMain;
                MessageBox.Show("Success" );
                textBoxLoginEmail.Clear();
                textBoxLoginPassword.Clear();
                loggedUserType = "customer";

                customer.ViewEvents(dataGridViewMain);//Displays the events for customeres with pictures
            }
            else if (O == true && userType == "organizer")
            {
                user.UserID = General.GetUserID("organizer", "organizer_ID", textBoxLoginEmail.Text, textBoxLoginPassword.Text);//set organizer id for event creation
                
                tabControl1.SelectedTab = tabPageCreateEvents;
                labelMainUserID.Text = user.UserID.ToString();
                labelManageAccount.Text = user.UserID.ToString();
                comboBoxRegisterUserType.Hide();
                comboBoxRegisterUserType.Enabled = false;                
                hideRegisterFields();
                MessageBox.Show("Success");
                textBoxLoginEmail.Clear();
                textBoxLoginPassword.Clear();
                loggedUserType = "organizer";
            }
            else if (O == true && userType == "administrator")
            {
                user.UserID = General.GetUserID("administrator", "administrator_ID", textBoxLoginEmail.Text, textBoxLoginPassword.Text);
                
                labelMainUserID.Text = user.UserID.ToString();
                labelManageAccount.Text = user.UserID.ToString();
                labelRegisterSelectUserType.Show();
                comboBoxRegisterUserType.Show();
                comboBoxRegisterUserType.Enabled = true;
                MessageBox.Show("Success");
                textBoxLoginEmail.Clear();
                textBoxLoginPassword.Clear();
                tabControl1.SelectedTab = tabPageAdminTab;
                loggedUserType = "administrator";
                Administrator administrator = new Administrator();
                
            }
            else
            {
                MessageBox.Show("Retry");
            }

        }

        private void buttonRegister_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabRegister;
        }
        //IGNORE CREATED BY MISTAKE
        private void textBoxLoginEmail_TextChanged(object sender, EventArgs e)
        {
            
        }

        //BUN REGISTER BUTTON CLICK TO REGISTER A NEW USER
        private void buttonRegisterRegister_Click(object sender, EventArgs e)
        {
            
            User user = new User();
            General general = new General();            
            try
            {
                user.FirstName = textBoxRegisterFirstName.Text;
                user.LastName = textBoxRegisterLastName.Text;
                user.Email = textBoxRegisterEmail.Text;
                user.Phone = Convert.ToInt64(textBoxRegisterPhone.Text);
                user.Password = textBoxRegisterPassword.Text;
                user.Status = true;


                if (tempUType == "organizer")
                {
                    user.CompanyName = textBoxRegisterCompanyName.Text;
                    user.UserType = "organizer";

                }
                else if (tempUType == "admin")
                {
                    
                    user.Notification = textBoxRegisterNotification.Text;
                    user.UserType = "admin";
                }
                else
                {
                    user.UserType = "customer";
                }
                

            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
                return;
            }
            bool v = int.TryParse(textBoxRegisterPhone.Text, out _);
            if (textBoxRegisterPassword.Text == textBoxRegisterConfirmPassword.Text && !string.IsNullOrEmpty(textBoxRegisterFirstName.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxRegisterLastName.Text.Trim()) && !string.IsNullOrEmpty(textBoxRegisterEmail.Text.Trim()) && !string.IsNullOrEmpty(textBoxRegisterPhone.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxRegisterPassword.Text.Trim()) && v == true)
            {
                user.Register();
                user.UserType = "customer";
            }
            else
            {
                MessageBox.Show("Passwords do not match!");

            }
            //restores the userType to default customer so that if logged out from admin and try to register new user
            //it will not be what ever it was last selected in the admin register user tab
            comboBoxRegisterUserType.SelectedItem = "customer";
        }


        //Bun CANCEL BUTTON CLICK TO CLEAR THE TEXTBOXES AND RETURN TO APPROPRIATE TAB
        private void buttonRegisterCancel_Click(object sender, EventArgs e)
        {
            comboBoxRegisterUserType.SelectedItem = "customer";
            User user = new User();
            textBoxRegisterFirstName.Clear();
            textBoxRegisterLastName.Clear();
            textBoxRegisterEmail.Clear();
            textBoxRegisterPhone.Clear();
            textBoxRegisterPassword.Clear();
            textBoxRegisterConfirmPassword.Clear();

            var (O, userType) = user.Login();
            if (loggedUserType == "administrator")
            {
                tabControl1.SelectedTab = tabPageAdminTab;
            }else
            {
                tabControl1.SelectedTab = tabLogin;
            }

                
        }

        //BUN UPDATE DETAILS BUTTON IN MANAGE ACCOUNT TAB TO UPDATE USER DETAILS
        private void buttonManageAccountUpdateDetails_Click(object sender, EventArgs e)
        {
            User user = new User();
            
            try
            {
                user.UserID = Convert.ToInt32(labelManageAccount.Text);
                user.FirstName = textBoxManageAccountFirstName.Text.Trim();
                user.LastName = textBoxManageAccountLastName.Text;
                user.Email = textBoxManageAccountEmail.Text;
                user.Phone = Convert.ToInt64(textBoxManageAccountPhone.Text);
                user.Password = textBoxManageAccountPassword.Text;
                
            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
                
            }
            try
            {
                //
                bool v = int.TryParse(textBoxManageAccountPhone.Text, out _);
                if (textBoxManageAccountPassword.Text == textBoxManageAccountConfirmPassword.Text && 
                    !string.IsNullOrEmpty(textBoxManageAccountFirstName.Text.Trim())  &&
                    !string.IsNullOrEmpty(textBoxManageAccountLastName.Text.Trim()) && !string.IsNullOrEmpty(textBoxManageAccountEmail.Text.Trim()) && 
                    !string.IsNullOrEmpty(textBoxManageAccountPhone.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxManageAccountPassword.Text.Trim()) && v == true)
                {
                    user.UpdateAccount();
                    MessageBox.Show("Success");
                }

                else
                {
                    MessageBox.Show("Retry");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }

        //Bun clears the data from the text boxes in the manage account tab
        private void buttonManageAccountBack_Click(object sender, EventArgs e)
        {
            textBoxManageAccountFirstName.Clear();
            textBoxManageAccountLastName.Clear();
            textBoxManageAccountEmail.Clear();
            textBoxManageAccountPhone.Clear();
            textBoxManageAccountPassword.Clear();
            textBoxManageAccountConfirmPassword.Clear();

            tabControl1.SelectedTab = tabMain;
        }

        //Bun ADD VENUE BUTTON CLICK TO ADD A NEW VENUE
        private void buttonCreateVenueAddVenue_Click(object sender, EventArgs e)
        {
            Venue venue = new Venue();
            try
            {
                venue.VenueName = textBoxCreateVenueVenueName.Text;
                venue.VenueAddress = textBoxCreateVenueVenueAddress.Text;
                venue.VenueTotalSeats = Convert.ToInt32(textBoxCreateVenueVenueTotalSeats.Text);
                venue.VenueRemainingSeats = venue.VenueTotalSeats;
                bool v = int.TryParse(textBoxCreateVenueVenueTotalSeats.Text, out _);

                if (!string.IsNullOrEmpty(textBoxCreateVenueVenueName.Text.Trim()) && !string.IsNullOrEmpty(textBoxCreateVenueVenueAddress.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxCreateVenueVenueTotalSeats.Text.Trim()) && v == true)
                {
                    venue.AddVenue();
                    MessageBox.Show("Venue Added");
                }

                else
                {
                    MessageBox.Show("Retry");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }


        //Bun
        private void buttonCreateVenuetCancel_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageCreateEvents;
        }

        //Bun UPDATE VENUE BUTTON CLICK TO UPDATE VENUE DETAILS
        private void buttonUpdateVenueUpdate_Click(object sender, EventArgs e)
        {
            Venue venue = new Venue();
            try
            {
                venue.VenueID = Convert.ToInt32(textBoxUpdateVenueVenueID.Text);
                venue.VenueName = textBoxUpdateVenueVenueName.Text;
                venue.VenueAddress = textBoxUpdateVenueVenueAddress.Text;
                venue.VenueTotalSeats = Convert.ToInt32(textBoxUpdateVenueVenueTotalSeats.Text);
                bool v = int.TryParse(textBoxUpdateVenueVenueTotalSeats.Text, out _);
                bool u = int.TryParse(textBoxUpdateVenueVenueID.Text, out _);

                if (!string.IsNullOrEmpty(textBoxUpdateVenueVenueName.Text.Trim()) && !string.IsNullOrEmpty(textBoxUpdateVenueVenueAddress.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxUpdateVenueVenueTotalSeats.Text.Trim()) && v == true && 
                    !string.IsNullOrEmpty(textBoxUpdateVenueVenueID.Text.Trim()) 
                    && u == true)
                {
                    venue.UpdateVenue();
                    MessageBox.Show("Venue Updated");
                }

                else
                {
                    MessageBox.Show("Retry");

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        //Bun 
        private void buttonUpdateVenueCancel_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageCreateEvents;
        }

        //Bun
        private void buttonUpdateVenueRefreshData_Click(object sender, EventArgs e)
        {
            dataGridViewUpdateVenue.DataSource = Venue.DisplayVenues();
        }

        //Bun CREATES NEW EVENT
        private void buttonCreateEventCreateEvent_Click(object sender, EventArgs e)
        {        
            Organizer organizer = new Organizer();
            Event ev = new Event();            
            try
            {
                ev.EventName = textBoxCreateEventEventName.Text;
                ev.EventType = textBoxCreateEventEventType.Text;

                ev.EventDate = dateTimePickerCreateEventEventDate.Value.ToString("yyyy-MM-dd");
                ev.EventTime = dateTimePickerCreateEventEventTime.Value.ToString("HH:mm:ss");

                ev.EventPrice = Convert.ToDouble(textBoxCreateEventPrice.Text);
                ev.VenueID = Convert.ToInt32(textBoxCreateEventVenueID.Text);
                ev.PhotoID = Convert.ToInt32(textBoxCreateEventPhotoID.Text);                
                ev.OrganizerID = Convert.ToInt32(labelMainUserID.Text);
                bool v = int.TryParse(textBoxCreateEventVenueID.Text, out _);
                bool u = int.TryParse(textBoxCreateEventPhotoID.Text, out _);                
                bool x = double.TryParse(textBoxCreateEventPrice.Text, out _);
                if (!string.IsNullOrEmpty(textBoxCreateEventEventName.Text.Trim()) && !string.IsNullOrEmpty(textBoxCreateEventEventType.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxCreateEventPrice.Text) && !string.IsNullOrEmpty(textBoxCreateEventVenueID.Text.Trim()) && v == true &&
                    !string.IsNullOrEmpty(textBoxCreateEventPhotoID.Text.Trim()) && u == true && x == true)
                {                    
                    ev.AddEvent();
                    organizer.CreateEvent();
                }
                else
                {
                    MessageBox.Show("Retry");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
            }
        }

        //Bun
        private void buttonCreateEventLogOut_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabLogin;

        }

        //Bun
        private void buttonUpdateEventUpdate_Click(object sender, EventArgs e)
        {
            Organizer organizer = new Organizer();
            Event ev = new Event();
            try
            {
                ev.EventName = textBoxUpdateEventEventName.Text;
                ev.EventType = textBoxUpdateEventEventType.Text;

                ev.EventDate = dateTimePickerUpdateEventEventDate.Value.ToString("yyyy-MM-dd");
                ev.EventTime = dateTimePickerUpdateEventEventTime.Value.ToString("HH:mm:ss");
                ev.EventID = Convert.ToInt32(textBoxUpdateEventEventID.Text);
                ev.EventPrice = Convert.ToDouble(textBoxUpdateEventEventPrice.Text);
                ev.VenueID = Convert.ToInt32(textBoxUpdateEventVenueID.Text);
                ev.PhotoID = Convert.ToInt32(textBoxUpdateEventPhotoID.Text);
                ev.OrganizerID = Convert.ToInt32(labelMainUserID.Text);
                bool y = int.TryParse(textBoxUpdateEventEventID.Text, out _);
                bool v = int.TryParse(textBoxUpdateEventVenueID.Text, out _);
                bool u = int.TryParse(textBoxUpdateEventPhotoID.Text, out _);
                bool x = double.TryParse(textBoxUpdateEventEventPrice.Text, out _);
                if (!string.IsNullOrEmpty(textBoxUpdateEventEventName.Text.Trim()) && !string.IsNullOrEmpty(textBoxUpdateEventEventType.Text.Trim()) &&
                    !string.IsNullOrEmpty(textBoxUpdateEventEventPrice.Text) && !string.IsNullOrEmpty(textBoxUpdateEventVenueID.Text.Trim()) && v == true &&
                    !string.IsNullOrEmpty(textBoxUpdateEventPhotoID.Text.Trim()) && u == true && x == true && !string.IsNullOrEmpty(textBoxUpdateEventEventID.Text.Trim()) && y == true)
                {
                    ev.UpdateEvent();
                    organizer.UpdateEvent();
                }
                else
                {
                    MessageBox.Show("Retry");
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show("Invalid input: " + ex.Message);
            }
        }

        //Bun REFRESHES DATAGRID FROM THE UPDATEEVENT TAB
        private void buttonUpdateEventRefreshData_Click(object sender, EventArgs e)
        {
            //DO A JOIN TO DISPLAY ALL TABLES
            dataGridViewUpdateEvent.DataSource = Organizer.DisplayEvents();
        }

        //Bun
        private void buttonUpdateEventCancel_Click(object sender, EventArgs e)
        {                       
            tabControl1.SelectedTab = tabPageCreateEvents;
        }

        //BUN WHEN LOGGED IN AS ADMIN IN THE REGISTER TAB  YOU CAN SELECT THE TYPE OF USER TO BE REGISTERED
        //HIDES OR SHOWS DOME FIELD DEPENDING ON THE SELECTION
        private void comboBoxRegisterUserType_SelectedIndexChanged(object sender, EventArgs e)
        {
            General general = new General();
            //User user = new User();
            string selectedType = comboBoxRegisterUserType.SelectedItem.ToString();
            if (selectedType == "organizer")
            {
                tempUType = "organizer";

                labelRegisterNotificationID.Hide();
                textBoxRegisterNotification.Hide();
                textBoxRegisterNotification.Enabled = false;

                labelRegisterCompanyName.Show();
                textBoxRegisterCompanyName.Show();
                textBoxRegisterCompanyName.Enabled = true;

                
            }
            else if (selectedType == "admin")
            {
                tempUType = "admin";

                labelRegisterNotificationID.Show();
                textBoxRegisterNotification.Show();
                textBoxRegisterNotification.Enabled = true;

                labelRegisterCompanyName.Hide();
                textBoxRegisterCompanyName.Hide();
                textBoxRegisterCompanyName.Enabled = false;

                textBoxRegisterNotification.Enabled = false;
            }
            else
            {
                tempUType = "customer";

                labelRegisterNotificationID.Hide();
                textBoxRegisterNotification.Hide();
                textBoxRegisterNotification.Enabled = false;
                labelRegisterCompanyName.Hide();
                textBoxRegisterCompanyName.Hide();
                textBoxRegisterCompanyName.Enabled = false;
                

            }
        }

        //add items to the aproved_event table
        private void buttonAdminTabAproveEvent_Click(object sender, EventArgs e)
        {
            try
            {
                Administrator admin = new Administrator();
                admin.ApproveEvent(Convert.ToInt32(labelMainUserID.Text), Convert.ToInt32(textBoxAdminTabEventID.Text));
            }
            catch { MessageBox.Show("INSERT THE ID OF THE EVENT YOU WANT TO APPROVE"); }
        }

        //BUN Activates user by type and email
        private void buttonAdminTabActivateUser_Click(object sender, EventArgs e)
        {
            Administrator admin = new Administrator();
            admin.ActivateUser(textBoxAdminTabUserTable.Text, textBoxAdminTabTargetEmail.Text);
        }

        private void buttonAdminTabDisactivateUser_Click(object sender, EventArgs e)
        {
            Administrator admin = new Administrator();
            admin.DisactivateUser(textBoxAdminTabUserTable.Text, textBoxAdminTabTargetEmail.Text);
        }

        private void buttonAdminTabDeleteUser_Click(object sender, EventArgs e)
        {
            Administrator admin = new Administrator();
            admin.DeleteUser(textBoxAdminTabUserTable.Text, textBoxAdminTabTargetEmail.Text);
        }

        //BUN DISPLAYS SELECTED DATA ON THE ADMIN TAB
        private void comboBoxAdminTabData_SelectedIndexChanged(object sender, EventArgs e)
        {
            Administrator admin = new Administrator();            
            string selectedType = comboBoxAdminTabData.SelectedItem.ToString();

            if (selectedType == "events")
            {
                dataGridViewAdminTab.DataSource = General.GetDisplayData("SELECT * FROM ticket_booking_system.event;", General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            }
            else if (selectedType == "user/customer")
            {
                dataGridViewAdminTab.DataSource = General.GetDisplayData("SELECT * FROM ticket_booking_system.user;", General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            }
            else if (selectedType == "organizer")
            {
                dataGridViewAdminTab.DataSource = General.GetDisplayData("SELECT * FROM ticket_booking_system.organizer;", General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
            }
            else if (selectedType == "administrator")
            {
                //Change to display events using a join to see all events
                dataGridViewAdminTab.DataSource = General.GetDisplayData("SELECT * FROM ticket_booking_system.administrator;", General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

            }
            else if (selectedType == "approved events")
            {
                dataGridViewAdminTab.DataSource = General.GetDisplayData("SELECT aproved_event.aproved_event_ID, aproved_event.aprovedStatus, administrator.administrator_ID, administrator.firstName, " +
                    "administrator.lastName, event.event_ID, event.eventName, event.eventDate, event.eventTime from aproved_event inner join administrator on " +
                    "aproved_event.administrator_ID = administrator.administrator_ID inner join event on aproved_event.event_ID = event.event_ID;", 
                    General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));

            }
            else if (selectedType == "reports")
            {
                dataGridViewAdminTab.DataSource = admin.Reports();
            }
        }

        // UPLOAD PICTURE OK, OPENS FILE DIALOG
        private void buttonCreateEventUploadPhoto_Click(object sender, EventArgs e)
        {
            string connectionString = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");

            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() != DialogResult.OK) return;

                string filePath = ofd.FileName;
                string photoName = Path.GetFileName(filePath);
                byte[] imageBytes = File.ReadAllBytes(filePath);

                using (var conn = new MySqlConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandText = "INSERT INTO photos (photoName, photo) VALUES (@name, @photo)";
                    cmd.Parameters.Add("@name", MySqlDbType.VarChar).Value = photoName;
                    cmd.Parameters.Add("@photo", MySqlDbType.Blob).Value = imageBytes;
                    conn.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

        //DISPLAY PHOTOS FROM THE DATABASE IN DATAGRIDVIEW
        private void buttonCreateEventRefreshData_Click(object sender, EventArgs e)
        {
            
            if (createEventSelectedType == "photo")
            {


                string connectionString = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
                string querry = "SELECT photo_ID, photoName, photo FROM photos";

                try
                {
                    dataGridViewCreateEvent.Rows.Clear();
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
                                        dataGridViewCreateEvent.Rows.Add(row["photo_ID"].ToString(), row["photoName"].ToString(), row["photo"]);

                                    }
                                }
                            }
                        }

                        for (var i = 0; i <= dataGridViewCreateEvent.Rows.Count - 1; i++)
                        {
                            DataGridViewRow row = dataGridViewCreateEvent.Rows[i];
                            row.Height = 100;
                        }
                        var imageCol = (DataGridViewImageColumn)dataGridViewCreateEvent.Columns["Column3"]; // exact Name
                        if (imageCol != null) imageCol.ImageLayout = DataGridViewImageCellLayout.Zoom;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading photos: " + ex.Message);
                }
            }

            else if (createEventSelectedType == "venue")
            {
                string connectionString = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
                string querry = "SELECT * FROM ticket_booking_system.venue;";
                dataGridViewCreateEventVenue.DataSource = General.GetDisplayData(querry, connectionString);

            }
            else if (createEventSelectedType == "event")
            {
                string connectionString = General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system");
                string querry = "SELECT * FROM ticket_booking_system.event;";
                dataGridViewCreateEventVenue.DataSource = General.GetDisplayData(querry, connectionString);

            }

        }

        //BUN MAKES THE PAYMENT AND REDIRECTS TO THE MAIN WHERE THE TICKET IS DISPLAYED 
        private void buttonPaymentPay_Click(object sender, EventArgs e)
        {            

            Event @event = new Event();
            Ticket ticket = new Ticket();
            Customer customer = new Customer();
            double discount = 0;
            string querryPymentID = "SELECT payment_ID FROM payment ORDER BY payment_ID DESC LIMIT 1";
            string querryTicketID = "SELECT ticket_ID FROM ticket ORDER BY ticket_ID DESC LIMIT 1";
            Payment payment = new Payment();
            if (Payment.TransactionStatus() == true)
            {
                bool x = int.TryParse(textBoxPaymentCardNumber.Text, out _);
                if (!string.IsNullOrEmpty(textBoxPaymentCardNumber.Text.Trim()) && !string.IsNullOrEmpty(textBoxPaymentNameOnCard.Text.Trim()) &&
                    x == true)
                {
                    //Saves payment data
                    string date = DateTime.Now.ToString("yyyy-MM-dd");
                    payment.Pay(Convert.ToInt32(textBoxPaymentCardNumber.Text), textBoxPaymentNameOnCard.Text, date);

                    
                    tabControl1.SelectedTab = tabMain;
                    customer.MakePayment();
                    //shows last payment id ok
                    tempPaymentID = General.CreateQuerryInt(querryPymentID, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
                    MessageBox.Show(tempPaymentID.ToString());
                    paymentStatus = true;

                    //!!!!!!!!!!!! MOVED UP HER FROM if (paymentStatus == true) TO FIX TICKET ID ACCURACY ISSUES !!!!!!!!!!!!
                    //make remaining seats -1
                    //save into ticket user id, rowData(selected event id), payment id
                    customer.BookTicket(Convert.ToInt32(tempUID), Convert.ToInt32(rowData), Convert.ToInt32(tempPaymentID));
                }
                else
                {
                    MessageBox.Show("Check Payment Details");
                }                

            }
            else
            {
                MessageBox.Show("Payment Declined");
            }
            if (paymentStatus == true)
            {
                
                if (textBoxMainDiscountCode.Text == Customer.Discount())
                {
                    //customer.BookTicket while here did not add data in ticket... moved up
                    discount = Discount.ApplyDiscount();
                }
                else
                {
                    discount = 0;
                }

                //get payment ID
                tempTicketID = General.CreateQuerryInt(querryTicketID, General.ConnectionMySQLString("root", "Castravete", "ticket_booking_system"));
                
                //merge acum
                richTextBoxMainTicket.AppendText(ticket.ShowTicket(tempTicketID, discount));
                richTextBoxMainTicket.Show();
                richTextBoxMainTicket.Enabled = true;
                buttonMainSaveTicketPng.Show();
                buttonMainSaveTicketPng.Enabled = true;
                @event.AvailableSeats(tempTicketID);

                rowData = null;
            }


        }

        private void buttonPaymentCancel_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabMain;
        }

        //BOOKS TICKET AND SENDS YOU TO PAY
        private void buttonMainBookTicket_Click(object sender, EventArgs e)
        {
            richTextBoxMainTicket.Clear();
            tempPaymentID = 0;
            paymentStatus = false;
            tempTicketID = 0;
            
            if (rowData != null)//IF DONE TO FIX THE NO SELECTED EVENT ERROR
            {
                Customer customer = new Customer();
                MessageBox.Show(rowData);
                tabControl1.SelectedTab = tabPagePayment;
                tempUID = Convert.ToInt32(labelMainUserID.Text);
                
            }
            else
            {
                MessageBox.Show("Select Event");
            }
        }

        private void dataGridViewMain_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            dataGridViewMain.CellClick += dataGridViewMain_CellClick;
           
            
        }
        //Bun   selects the event the customer wants to reserve a ticket for
        private void dataGridViewMain_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
               

                dataGridViewMain.SelectionMode = DataGridViewSelectionMode.FullRowSelect;//Selects the whole row
                dataGridViewMain.MultiSelect = false;
                dataGridViewMain.Rows[e.RowIndex].Selected = true;

                DataGridViewRow row = dataGridViewMain.Rows[e.RowIndex];

                rowData = row.Cells["Column13"].Value?.ToString();
                //get the cell value from clicked row

            }
            else
            {
                MessageBox.Show("Select the right row");
            }
        }

        //SAVES THE TICKET ON YOUR DEVICE
        private void buttonMainSaveTicketPng_Click(object sender, EventArgs e)
        {

            using (SaveFileDialog saveFileDialog = new SaveFileDialog())
            {
                saveFileDialog.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                saveFileDialog.Title = "Event Ticket";
                saveFileDialog.FileName = "HE23155 Ticket";

                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    Bitmap bmp = new Bitmap(richTextBoxMainTicket.Width, richTextBoxMainTicket.Height);

                    richTextBoxMainTicket.DrawToBitmap(bmp, new Rectangle(0, 0, richTextBoxMainTicket.Width, richTextBoxMainTicket.Height));

                    bmp.Save(saveFileDialog.FileName, System.Drawing.Imaging.ImageFormat.Png);
                }
            }

            

        }

        //BUN REFUNDS TICKET BY ID AND UPDATES THE VENUE AVAILABLE SEATS 
        private void buttonAdminTabRefund_Click(object sender, EventArgs e)
        {
            
            Administrator admin = new Administrator();
            
            bool x = int.TryParse(textBoxAdminTabRefundTicketID.Text, out _);

            if (!string.IsNullOrEmpty(textBoxAdminTabRefundTicketID.Text.Trim()) && x == true && Payment.Refund() == true)
            {
                admin.HandleRefunds(Convert.ToInt32(textBoxAdminTabRefundTicketID.Text));
            }
            else
            {
                MessageBox.Show("Insert Ticket ID");
            }
            
        }
        //BUN REFUNDS TICKET BY TICKET ID AND UPDATES REMAINING SEATS
        private void buttonMainRefundTicketID_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            bool x = int.TryParse(textBoxMainRefundTicketID.Text, out _);

            if (!string.IsNullOrEmpty(textBoxMainRefundTicketID.Text.Trim()) && x == true && Payment.Refund() == true)
            {
                customer.CancelRescheduleTicket(Convert.ToInt32(textBoxMainRefundTicketID.Text));
            }
            else
            {
                MessageBox.Show("Insert Ticket ID");
            }
        }

        //BUN UPDATES THE NOTIFICATION
        private void buttonAdminTabUploadNotification_Click(object sender, EventArgs e)
        {
            Administrator administrator = new Administrator();

            administrator.SendNotification(richTextBoxAdminTabUpdateNotification.Text);


        }

        private void toolStripMenuItem1_Click(object sender, EventArgs e)
        {

        }

        private void updateAccountToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageManageAccount;
        }

        private void logoutToolStripMenuItem1_Click(object sender, EventArgs e)
        {
           
            tabControl1.SelectedTab = tabLogin;
        }

        private void registerUsersToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabRegister;
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            labelRegisterSelectUserType.Hide();
            comboBoxRegisterUserType.Hide();
            comboBoxRegisterUserType.Enabled = false;
            loggedUserType = "";
            tempUType = "";
            tabControl1.SelectedTab = tabLogin;
        }

        private void updateEventsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageUpdateEvent;
        }

        private void createVenuesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageCreateVenue;
        }

        private void updateVenuesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = tabPageUpdateVenue;
        }

        //REFRESHES THE NOTIFICATION
        private void buttonMainPageRefreshNotification_Click(object sender, EventArgs e)
        {
            Customer customer = new Customer();
            richTextBoxMainPageNotification.Text = customer.ReceiveNotification();
        }
        //BUN SELECTS THE DATA TYPE TO BE DISPLAYED IN THE CREATE EVENT TAB
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string dataType = comboBoxCreateEvent.SelectedItem.ToString();
            if (dataType == "photo")
            {
                createEventSelectedType = "photo";
            }
            else if (dataType == "venue")
            {
                createEventSelectedType = "venue";
            }
            else if (dataType == "event")
            {
                createEventSelectedType = "event";
            }
        }
    }
}



