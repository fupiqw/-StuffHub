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
    /// Логика взаимодействия для ReportWindow.xaml
    /// </summary>
    public partial class ReportWindow : Window
    {
        public ReportWindow()
        {
            InitializeComponent();
            dpStart.SelectedDate = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            dpEnd.SelectedDate = DateTime.Today;
        }

        private void BtnGenerate_Click(object sender, RoutedEventArgs e)
        {
            if (dpStart.SelectedDate == null || dpEnd.SelectedDate == null)
            {
                MessageBox.Show("Выберите период!");
                return;
            }

            DateTime start = dpStart.SelectedDate.Value;
            DateTime end = dpEnd.SelectedDate.Value;

            if (end < start)
            {
                MessageBox.Show("Конечная дата не может быть раньше начальной!");
                return;
            }

            using (var db = new user51_dbEntities())
            {
                var bookings = db.Bookings
                    .Where(b => b.Status != 3 && b.CheckInDate <= end && b.CheckOutDate >= start)
                    .ToList();

                int totalBookings = bookings.Count;

                int occupiedRooms = bookings.Select(b => b.RoomID).Distinct().Count();

                decimal totalRevenue = 0;
                foreach (var b in bookings)
                {
                    if (b.Status != 2)
                    {
                        var room = db.Rooms.FirstOrDefault(r => r.RoomID == b.RoomID);
                        if (room != null)
                        {
                            int days = (b.CheckOutDate - b.CheckInDate).Days;
                            totalRevenue += room.PricePerDay * days;
                        }
                    }
                }

                txtResult.Text = $"Отчёт за период с {start:dd.MM.yyyy} по {end:dd.MM.yyyy}:\n\n" +
                                 $"• Всего оформлено броней: {totalBookings}\n" +
                                 $"• Задействовано уникальных номеров: {occupiedRooms}\n" +
                                 $"• Примерная выручка за проживание: {totalRevenue:C}";
            }
        }
    }
}
