using System;
using System.Data;
using System.Collections.Generic;
using System.Windows.Forms;
using Npgsql;

namespace HotelManagementStudio
{
    public partial class Form1 : Form
    {
        [Serializable]
        public class Room
        {
            public string RoomNumber;
            public string RoomType;
            public decimal PricePerNight;
            public bool IsAvailable;
        }

        [Serializable]
        public class Booking
        {
            public int BookingID;
            public string GuestName;
            public string Phone;
            public string CNIC;
            public string RoomNumber;
            public DateTime CheckInDate;
            public DateTime? CheckOutDate;
            public int? TotalDays;
            public decimal? TotalBill;
            public bool IsActive;
        }

        [Serializable]
        public class HotelDatabase
        {
            public List<Room> Rooms = new List<Room>();
            public List<Booking> Bookings = new List<Booking>();
        }

        private HotelDatabase database;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                LoadDatabase();
                LoadAllData();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not connect to PostgreSQL: " + ex.Message);
                Close();
            }
        }

        private void LoadDatabase()
        {
            database = new HotelDatabase();
            using (NpgsqlConnection connection = OpenConnection())
            {
                EnsureSchema(connection);

                using (NpgsqlCommand command = new NpgsqlCommand(
                    "SELECT room_number, room_type, price_per_night, is_available FROM hotel_rooms ORDER BY room_number",
                    connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        database.Rooms.Add(new Room
                        {
                            RoomNumber = reader.GetString(0),
                            RoomType = reader.GetString(1),
                            PricePerNight = reader.GetDecimal(2),
                            IsAvailable = reader.GetBoolean(3)
                        });
                    }
                }

                using (NpgsqlCommand command = new NpgsqlCommand(
                    "SELECT booking_id, guest_name, phone, cnic, room_number, check_in_date, " +
                    "check_out_date, total_days, total_bill, is_active FROM hotel_bookings ORDER BY booking_id",
                    connection))
                using (NpgsqlDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        database.Bookings.Add(new Booking
                        {
                            BookingID = reader.GetInt32(0),
                            GuestName = reader.GetString(1),
                            Phone = reader.GetString(2),
                            CNIC = reader.GetString(3),
                            RoomNumber = reader.GetString(4),
                            CheckInDate = reader.GetDateTime(5),
                            CheckOutDate = reader.IsDBNull(6) ? (DateTime?)null : reader.GetDateTime(6),
                            TotalDays = reader.IsDBNull(7) ? (int?)null : reader.GetInt32(7),
                            TotalBill = reader.IsDBNull(8) ? (decimal?)null : reader.GetDecimal(8),
                            IsActive = reader.GetBoolean(9)
                        });
                    }
                }
            }
        }

        private NpgsqlConnection OpenConnection()
        {
            string connectionString = Environment.GetEnvironmentVariable("HOTEL_DATABASE_CONNECTION_STRING");
            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "Set the HOTEL_DATABASE_CONNECTION_STRING environment variable before starting the application.");
            }

            NpgsqlConnection connection = new NpgsqlConnection(connectionString);
            try
            {
                connection.Open();
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        private void EnsureSchema(NpgsqlConnection connection)
        {
            using (NpgsqlTransaction transaction = connection.BeginTransaction())
            {
                using (NpgsqlCommand command = new NpgsqlCommand(
                    "CREATE TABLE IF NOT EXISTS hotel_rooms (" +
                    "room_number text PRIMARY KEY, " +
                    "room_type text NOT NULL, " +
                    "price_per_night numeric(12, 2) NOT NULL, " +
                    "is_available boolean NOT NULL);",
                    connection,
                    transaction))
                {
                    command.ExecuteNonQuery();
                }

                using (NpgsqlCommand command = new NpgsqlCommand(
                    "CREATE TABLE IF NOT EXISTS hotel_bookings (" +
                    "booking_id integer GENERATED BY DEFAULT AS IDENTITY PRIMARY KEY, " +
                    "guest_name text NOT NULL, " +
                    "phone text NOT NULL, " +
                    "cnic text NOT NULL, " +
                    "room_number text NOT NULL REFERENCES hotel_rooms(room_number), " +
                    "check_in_date date NOT NULL, " +
                    "check_out_date date NULL, " +
                    "total_days integer NULL, " +
                    "total_bill numeric(12, 2) NULL, " +
                    "is_active boolean NOT NULL);",
                    connection,
                    transaction))
                {
                    command.ExecuteNonQuery();
                }

                using (NpgsqlCommand command = new NpgsqlCommand(
                    "INSERT INTO hotel_rooms (room_number, room_type, price_per_night, is_available) VALUES " +
                    "('101', 'Standard', 5000, TRUE), " +
                    "('102', 'Standard', 5000, TRUE), " +
                    "('201', 'Deluxe', 8000, TRUE), " +
                    "('202', 'Deluxe', 8000, TRUE), " +
                    "('301', 'Suite', 12000, TRUE) " +
                    "ON CONFLICT (room_number) DO NOTHING;",
                    connection,
                    transaction))
                {
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }

        private int SaveCheckIn(Booking booking)
        {
            using (NpgsqlConnection connection = OpenConnection())
            using (NpgsqlTransaction transaction = connection.BeginTransaction())
            {
                using (NpgsqlCommand command = new NpgsqlCommand(
                    "UPDATE hotel_rooms SET is_available = FALSE " +
                    "WHERE room_number = @room_number AND is_available = TRUE",
                    connection,
                    transaction))
                {
                    command.Parameters.AddWithValue("room_number", booking.RoomNumber);
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("The selected room is no longer available.");
                    }
                }

                int bookingID;
                using (NpgsqlCommand command = new NpgsqlCommand(
                    "INSERT INTO hotel_bookings " +
                    "(guest_name, phone, cnic, room_number, check_in_date, is_active) " +
                    "VALUES (@guest_name, @phone, @cnic, @room_number, @check_in_date, TRUE) " +
                    "RETURNING booking_id",
                    connection,
                    transaction))
                {
                    command.Parameters.AddWithValue("guest_name", booking.GuestName);
                    command.Parameters.AddWithValue("phone", booking.Phone);
                    command.Parameters.AddWithValue("cnic", booking.CNIC);
                    command.Parameters.AddWithValue("room_number", booking.RoomNumber);
                    command.Parameters.AddWithValue("check_in_date", booking.CheckInDate);
                    bookingID = Convert.ToInt32(command.ExecuteScalar());
                }

                transaction.Commit();
                return bookingID;
            }
        }

        private void SaveCheckOut(Booking booking, DateTime checkOutDate, int totalDays, decimal totalBill)
        {
            using (NpgsqlConnection connection = OpenConnection())
            using (NpgsqlTransaction transaction = connection.BeginTransaction())
            {
                using (NpgsqlCommand command = new NpgsqlCommand(
                    "UPDATE hotel_bookings SET check_out_date = @check_out_date, total_days = @total_days, " +
                    "total_bill = @total_bill, is_active = FALSE " +
                    "WHERE booking_id = @booking_id AND is_active = TRUE",
                    connection,
                    transaction))
                {
                    command.Parameters.AddWithValue("check_out_date", checkOutDate);
                    command.Parameters.AddWithValue("total_days", totalDays);
                    command.Parameters.AddWithValue("total_bill", totalBill);
                    command.Parameters.AddWithValue("booking_id", booking.BookingID);
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("The booking is no longer active.");
                    }
                }

                using (NpgsqlCommand command = new NpgsqlCommand(
                    "UPDATE hotel_rooms SET is_available = TRUE WHERE room_number = @room_number",
                    connection,
                    transaction))
                {
                    command.Parameters.AddWithValue("room_number", booking.RoomNumber);
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new InvalidOperationException("The booked room is missing from the PostgreSQL database.");
                    }
                }

                transaction.Commit();
            }
        }

        private void LoadAllData()
        {
            try
            {
                DataTable dtRooms = new DataTable();
                dtRooms.Columns.Add("RoomNumber");
                dtRooms.Columns.Add("RoomType");
                dtRooms.Columns.Add("PricePerNight", typeof(decimal));
                foreach (Room room in database.Rooms)
                {
                    if (room.IsAvailable)
                    {
                        dtRooms.Rows.Add(room.RoomNumber, room.RoomType, room.PricePerNight);
                    }
                }
                dgvAvailableRooms.DataSource = dtRooms;
                txtRoomNo.DataSource = dtRooms.Copy();
                txtRoomNo.DisplayMember = "RoomNumber";
                txtRoomNo.ValueMember = "RoomNumber";

                DataTable dtBookings = new DataTable();
                dtBookings.Columns.Add("BookingID", typeof(int));
                dtBookings.Columns.Add("GuestName");
                dtBookings.Columns.Add("RoomNumber");
                dtBookings.Columns.Add("CheckInDate", typeof(DateTime));
                dtBookings.Columns.Add("BookingOption");
                foreach (Booking booking in database.Bookings)
                {
                    if (booking.IsActive)
                    {
                        string option = string.Format("{0} - {1} - Room {2}", booking.BookingID, booking.GuestName, booking.RoomNumber);
                        dtBookings.Rows.Add(booking.BookingID, booking.GuestName, booking.RoomNumber, booking.CheckInDate, option);
                    }
                }
                dgvActiveBookings.DataSource = dtBookings;
                txtBookingID.DataSource = dtBookings.Copy();
                txtBookingID.DisplayMember = "BookingOption";
                txtBookingID.ValueMember = "BookingID";

                DataTable dtHistory = new DataTable();
                dtHistory.Columns.Add("BookingID", typeof(int));
                dtHistory.Columns.Add("GuestName");
                dtHistory.Columns.Add("RoomNumber");
                dtHistory.Columns.Add("CheckInDate", typeof(DateTime));
                dtHistory.Columns.Add("CheckOutDate", typeof(DateTime));
                dtHistory.Columns.Add("TotalDays", typeof(int));
                dtHistory.Columns.Add("TotalBill", typeof(decimal));
                foreach (Booking booking in database.Bookings)
                {
                    if (!booking.IsActive)
                    {
                        dtHistory.Rows.Add(
                            booking.BookingID,
                            booking.GuestName,
                            booking.RoomNumber,
                            booking.CheckInDate,
                            booking.CheckOutDate,
                            booking.TotalDays,
                            booking.TotalBill);
                    }
                }
                dgvHistory.DataSource = dtHistory;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (txtRoomNo.SelectedValue == null)
            {
                MessageBox.Show("Please select an available room.");
                return;
            }

            try
            {
                string roomNumber = txtRoomNo.SelectedValue.ToString();
                Room room = database.Rooms.Find(item => item.RoomNumber == roomNumber);
                if (room == null || !room.IsAvailable)
                {
                    MessageBox.Show("Room is not available or does not exist.");
                    return;
                }

                Booking newBooking = new Booking
                {
                    GuestName = txtGuestName.Text,
                    Phone = txtPhone.Text,
                    CNIC = txtCNIC.Text,
                    RoomNumber = roomNumber,
                    CheckInDate = dtpCheckIn.Value.Date,
                    IsActive = true
                };
                newBooking.BookingID = SaveCheckIn(newBooking);
                database.Bookings.Add(newBooking);
                room.IsAvailable = false;
                MessageBox.Show("Check-In Successful!");
                LoadAllData();
                txtGuestName.Clear();
                txtPhone.Clear();
                txtCNIC.Clear();
                txtRoomNo.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during check-in: " + ex.Message);
            }
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            if (txtBookingID.SelectedValue == null)
            {
                MessageBox.Show("Please select an active booking.");
                return;
            }

            try
            {
                int bookingID = Convert.ToInt32(txtBookingID.SelectedValue);
                Booking booking = database.Bookings.Find(item => item.BookingID == bookingID && item.IsActive);
                if (booking == null)
                {
                    MessageBox.Show("Invalid Booking ID or guest is already checked out.");
                    return;
                }

                Room room = database.Rooms.Find(item => item.RoomNumber == booking.RoomNumber);
                if (room == null)
                {
                    MessageBox.Show("The booked room is missing from the local database.");
                    return;
                }

                DateTime checkOutDate = dtpCheckOut.Value.Date;
                int totalDays = (int)(checkOutDate - booking.CheckInDate).TotalDays;
                if (totalDays <= 0) totalDays = 1;
                decimal totalBill = totalDays * room.PricePerNight;

                SaveCheckOut(booking, checkOutDate, totalDays, totalBill);
                booking.CheckOutDate = checkOutDate;
                booking.TotalDays = totalDays;
                booking.TotalBill = totalBill;
                booking.IsActive = false;
                room.IsAvailable = true;

                MessageBox.Show(
                    string.Format(
                        "Check-Out Successful!\n\nDays Stayed: {0}\nTotal Bill: Rs. {1}",
                        totalDays,
                        totalBill));
                LoadAllData();
                txtBookingID.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error during check-out: " + ex.Message);
            }
        }

        
    }
}