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
    /// Логика взаимодействия для SearchWindow.xaml
    /// </summary>
    public partial class SearchWindow : Window
    {
        public SearchWindow()
        {
            InitializeComponent();
            dpCheckIn.SelectedDate = DateTime.Today;
            dpCheckOut.SelectedDate = DateTime.Today.AddDays(1);
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            if (dpCheckIn.SelectedDate == null || dpCheckOut.SelectedDate == null)
            {
                MessageBox.Show("Выберите даты заезда и выезда!");
                return;
            }

            if (dpCheckOut.SelectedDate <= dpCheckIn.SelectedDate)
            {
                MessageBox.Show("Дата выезда должна быть позже даты заезда!");
                return;
            }

            DateTime checkIn = dpCheckIn.SelectedDate.Value;
            DateTime checkOut = dpCheckOut.SelectedDate.Value;

            try
            {
                using (var db = new user51_dbEntities())
                {
                    var busyRoomIds = db.Bookings
                        .Where(b => b.Status != 2 && b.Status != 3 &&
                                    b.CheckInDate < checkOut &&
                                    b.CheckOutDate > checkIn)
                        .Select(b => b.RoomID)
                        .ToList();

                    var freeRooms = db.Rooms
                        .Where(r => !busyRoomIds.Contains(r.RoomID))
                        .ToList()
                        .Select(r => new
                        {
                            r.RoomID,
                            r.RoomNumber,
                            ClassName = db.RoomClasses.FirstOrDefault(c => c.ClassID == r.ClassID)?.ClassName ?? "Неизвестно",
                            FloorNumber = db.Floors.FirstOrDefault(f => f.FloorID == r.FloorID)?.FloorNumber.ToString() ?? "-",
                            r.RoomsCount,
                            r.Capacity,
                            r.PricePerDay
                        }).ToList();

                    dgFreeRooms.ItemsSource = freeRooms;

                    if (freeRooms.Count == 0)
                    {
                        MessageBox.Show("На выбранные даты свободных номеров нет.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка поиска: " + ex.Message);
            }
        }
    }
}
