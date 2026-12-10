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
    /// Логика взаимодействия для RoomEditWindow.xaml
    /// </summary>
    public partial class RoomEditWindow : Window
    {
        private int? _roomId = null;

        public RoomEditWindow(int? roomId = null)
        {
            InitializeComponent();
            _roomId = roomId;

            LoadComboBoxes();

            if (_roomId.HasValue) { Title = "Редактирование"; LoadRoomData(); }
            else { Title = "Добавление"; cmbStatus.SelectedIndex = 0; }
        }

        private void LoadComboBoxes()
        {
            using (var db = new user51_dbEntities())
            {
                cmbClass.ItemsSource = db.RoomClasses.ToList();
                cmbClass.DisplayMemberPath = "ClassName";
                cmbClass.SelectedValuePath = "ClassID";

                cmbFloor.ItemsSource = db.Floors.ToList();
                cmbFloor.DisplayMemberPath = "FloorNumber";
                cmbFloor.SelectedValuePath = "FloorID";
            }
        }

        private void LoadRoomData()
        {
            using (var db = new user51_dbEntities())
            {
                var room = db.Rooms.FirstOrDefault(r => r.RoomID == _roomId.Value);
                if (room != null)
                {
                    txtRoomNumber.Text = room.RoomNumber;
                    txtRoomsCount.Text = room.RoomsCount.ToString();
                    txtCapacity.Text = room.Capacity.ToString();
                    txtPrice.Text = room.PricePerDay.ToString();

                    cmbClass.SelectedValue = room.ClassID;
                    cmbFloor.SelectedValue = room.FloorID;

                    foreach (ComboBoxItem item in cmbStatus.Items)
                        if (item.Tag.ToString() == room.Status.ToString()) { cmbStatus.SelectedItem = item; break; }
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoomNumber.Text) || string.IsNullOrWhiteSpace(txtPrice.Text) || cmbClass.SelectedValue == null || cmbFloor.SelectedValue == null)
            {
                MessageBox.Show("Заполните все обязательные поля!"); return;
            }

            try
            {
                using (var db = new user51_dbEntities())
                {
                    int status = int.Parse(((ComboBoxItem)cmbStatus.SelectedItem).Tag.ToString());
                    int classId = (int)cmbClass.SelectedValue;
                    int floorId = (int)cmbFloor.SelectedValue;

                    if (_roomId.HasValue)
                    {
                        var room = db.Rooms.FirstOrDefault(r => r.RoomID == _roomId.Value);
                        if (room != null)
                        {
                            room.RoomNumber = txtRoomNumber.Text;
                            room.ClassID = classId;
                            room.FloorID = floorId;
                            room.RoomsCount = int.Parse(txtRoomsCount.Text);
                            room.Capacity = int.Parse(txtCapacity.Text);
                            room.PricePerDay = decimal.Parse(txtPrice.Text);
                            room.Status = status;
                        }
                    }
                    else
                    {
                        db.Rooms.Add(new Rooms
                        {
                            RoomNumber = txtRoomNumber.Text,
                            ClassID = classId,
                            FloorID = floorId,
                            RoomsCount = int.Parse(txtRoomsCount.Text),
                            Capacity = int.Parse(txtCapacity.Text),
                            PricePerDay = decimal.Parse(txtPrice.Text),
                            Status = status
                        });
                    }
                    db.SaveChanges();
                    this.DialogResult = true;
                }
            }
            catch (Exception ex) { MessageBox.Show("Ошибка: " + ex.Message); }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) => this.DialogResult = false;
    }
}
