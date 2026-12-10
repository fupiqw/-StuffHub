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
    /// Логика взаимодействия для BookingsWindow.xaml
    /// </summary>
    public partial class BookingsWindow : Window
    {
        public BookingsWindow()
        {
            InitializeComponent();
            LoadBookings();
        }

        private void LoadBookings()
        {
            using (var db = new user51_dbEntities())
            {
                var bookings = db.Bookings
                    .Include("Clients")
                    .Include("Rooms")
                    .ToList();

                var displayList = bookings.Select(b => new {
                    b.BookingID,
                    Rooms = b.Rooms,
                    Clients = b.Clients,
                    b.CheckInDate,
                    b.CheckOutDate,
                    StatusText = GetStatusName(b.Status)
                }).ToList();

                dgBookings.ItemsSource = displayList;
            }
        }

        private string GetStatusName(int status)
        {
            switch (status)
            {
                case 0: return "Забронировано";
                case 1: return "Заселён";
                case 2: return "Выселен";
                case 3: return "Отменено";
                default: return "Неизвестно";
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadBookings();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWin = new BookingEditWindow(null);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true) LoadBookings();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgBookings.SelectedItem == null) { MessageBox.Show("Выберите бронь!"); return; }

            dynamic selected = dgBookings.SelectedItem;
            int id = selected.BookingID;

            var editWin = new BookingEditWindow(id);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true) LoadBookings();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgBookings.SelectedItem == null) { MessageBox.Show("Выберите бронь!"); return; }
            dynamic selected = dgBookings.SelectedItem;
            int id = selected.BookingID;

            if (MessageBox.Show("Удалить бронь?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                using (var db = new user51_dbEntities())
                {
                    var toDelete = db.Bookings.FirstOrDefault(b => b.BookingID == id);
                    if (toDelete != null) { db.Bookings.Remove(toDelete); db.SaveChanges(); }
                }
                LoadBookings();
            }
        }
    }
}
