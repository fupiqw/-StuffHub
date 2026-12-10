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
    /// Логика взаимодействия для RoomsWindow.xaml
    /// </summary>
    public partial class RoomsWindow : Window
    {
        public string UserPosition { get; set; }

        public RoomsWindow(string position)
        {
            InitializeComponent();

            UserPosition = position;

            if (position != "Администратор")
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }

            LoadRooms();
        }

        private void LoadRooms()
        {
            try
            {
                using (var db = new user51_dbEntities())
                {
                    var roomsDisplay = db.Rooms.ToList().Select(r => new
                    {
                        r.RoomID,
                        r.RoomNumber,
                        ClassName = db.RoomClasses.FirstOrDefault(c => c.ClassID == r.ClassID)?.ClassName ?? "Неизвестно",
                        FloorNumber = db.Floors.FirstOrDefault(f => f.FloorID == r.FloorID)?.FloorNumber.ToString() ?? "-",
                        r.RoomsCount,
                        r.Capacity,
                        r.PricePerDay,
                        StatusName = r.Status == 0 ? "Свободен" : (r.Status == 1 ? "Занят" : "На ремонте")
                    }).ToList();

                    dgRooms.ItemsSource = roomsDisplay;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка загрузки: " + ex.Message);
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadRooms();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            RoomEditWindow editWin = new RoomEditWindow(null);
            editWin.Owner = this;

            if (editWin.ShowDialog() == true)
            {
                LoadRooms();
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgRooms.SelectedItem == null)
            {
                MessageBox.Show("Выберите номер для редактирования!");
                return;
            }

            dynamic selected = dgRooms.SelectedItem;
            int id = selected.RoomID;

            RoomEditWindow editWin = new RoomEditWindow(id);
            editWin.Owner = this;

            if (editWin.ShowDialog() == true)
            {
                LoadRooms();
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgRooms.SelectedItem == null)
            {
                MessageBox.Show("Выберите номер для удаления!");
                return;
            }

            dynamic selected = dgRooms.SelectedItem;
            int id = selected.RoomID;
            string roomNumber = selected.RoomNumber;

            var result = MessageBox.Show($"Удалить номер {roomNumber}?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new user51_dbEntities())
                    {
                        var roomToDelete = db.Rooms.FirstOrDefault(r => r.RoomID == id);
                        if (roomToDelete != null)
                        {
                            db.Rooms.Remove(roomToDelete);
                            db.SaveChanges();
                        }
                    }
                    LoadRooms();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления (возможно, на этот номер есть брони): " + ex.Message);
                }
            }
        }
    }
}
