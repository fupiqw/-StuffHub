using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Миронова_StuffHub
{
    /// <summary>
    /// Логика взаимодействия для BookingEditWindow.xaml
    /// </summary>
    public partial class BookingEditWindow : Window
    {
        private int? _bookingId = null;

        public BookingEditWindow(int? bookingId = null)
        {
            InitializeComponent();
            _bookingId = bookingId;
            LoadComboBoxes();

            if (_bookingId.HasValue)
            {
                Title = "Редактирование брони";
                LoadBookingData();
            }
            else
            {
                Title = "Новая бронь";
                dpCheckIn.SelectedDate = DateTime.Today;
                dpCheckOut.SelectedDate = DateTime.Today.AddDays(1);
                cmbStatus.SelectedIndex = 0;
            }
        }

        private void LoadComboBoxes()
        {
            using (var db = new user51_dbEntities())
            {
                cmbClient.ItemsSource = db.Clients.ToList();
                cmbRoom.ItemsSource = db.Rooms.ToList();
            }
        }

        private void LoadBookingData()
        {
            using (var db = new user51_dbEntities())
            {
                var booking = db.Bookings.FirstOrDefault(b => b.BookingID == _bookingId.Value);
                if (booking != null)
                {
                    cmbClient.SelectedValue = booking.ClientID;
                    cmbRoom.SelectedValue = booking.RoomID;
                    dpCheckIn.SelectedDate = booking.CheckInDate;
                    dpCheckOut.SelectedDate = booking.CheckOutDate;

                    foreach (ComboBoxItem item in cmbStatus.Items)
                    {
                        if (item.Tag.ToString() == booking.Status.ToString())
                        {
                            cmbStatus.SelectedItem = item;
                            break;
                        }
                    }
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (cmbClient.SelectedItem == null || cmbRoom.SelectedItem == null)
            {
                MessageBox.Show("Выберите клиента и номер!");
                return;
            }

            if (dpCheckIn.SelectedDate == null || dpCheckOut.SelectedDate == null)
            {
                MessageBox.Show("Укажите даты заезда и выезда!");
                return;
            }

            if (dpCheckOut.SelectedDate <= dpCheckIn.SelectedDate)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!");
                return;
            }

            try
            {
                using (var db = new user51_dbEntities())
                {
                    int status = int.Parse(((ComboBoxItem)cmbStatus.SelectedItem).Tag.ToString());
                    int clientId = (int)cmbClient.SelectedValue;
                    int roomId = (int)cmbRoom.SelectedValue;
                    DateTime checkIn = dpCheckIn.SelectedDate.Value;
                    DateTime checkOut = dpCheckOut.SelectedDate.Value;

                    bool isOccupied = db.Bookings.Any(b =>
                        b.RoomID == roomId &&
                        b.BookingID != (_bookingId ?? 0) &&
                        b.Status != 3 &&
                        b.Status != 2 &&
                        b.CheckInDate < checkOut &&
                        b.CheckOutDate > checkIn);

                    if (isOccupied)
                    {
                        MessageBox.Show("Этот номер уже занят на выбранные даты!");
                        return;
                    }

                    if (_bookingId.HasValue)
                    {
                        var booking = db.Bookings.FirstOrDefault(b => b.BookingID == _bookingId.Value);
                        if (booking != null)
                        {
                            booking.ClientID = clientId;
                            booking.RoomID = roomId;
                            booking.CheckInDate = checkIn;
                            booking.CheckOutDate = checkOut;
                            booking.Status = status;
                        }
                    }
                    else
                    {
                        var newBooking = new Bookings
                        {
                            ClientID = clientId,
                            RoomID = roomId,
                            CheckInDate = checkIn,
                            CheckOutDate = checkOut,
                            Status = status
                        };
                        db.Bookings.Add(newBooking);
                    }

                    db.SaveChanges();
                    this.DialogResult = true;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => this.DialogResult = false;
    }
}
