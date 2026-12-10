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
    /// Логика взаимодействия для ClientsWindow.xaml
    /// </summary>
    public partial class ClientsWindow : Window
    {
        public string UserPosition { get; set; }

        public ClientsWindow(string position)
        {
            InitializeComponent();

            UserPosition = position;

            if (position != "Администратор")
            {
                btnDelete.Visibility = Visibility.Collapsed;
            }

            LoadClients();
        }

        private void LoadClients()
        {
            using (var db = new user51_dbEntities())
            {
                dgClients.ItemsSource = db.Clients.ToList();
            }
        }

        private void BtnRefresh_Click(object sender, RoutedEventArgs e) => LoadClients();

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWin = new ClientEditWindow(null);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true) LoadClients();
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem == null) { MessageBox.Show("Выберите клиента!"); return; }
            var client = dgClients.SelectedItem as Clients;
            var editWin = new ClientEditWindow(client.ClientID);
            editWin.Owner = this;
            if (editWin.ShowDialog() == true) LoadClients();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dgClients.SelectedItem == null) { MessageBox.Show("Выберите клиента!"); return; }
            var client = dgClients.SelectedItem as Clients;

            if (MessageBox.Show($"Удалить клиента {client.FullName}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                try
                {
                    using (var db = new user51_dbEntities())
                    {
                        var toDelete = db.Clients.FirstOrDefault(c => c.ClientID == client.ClientID);
                        if (toDelete != null) { db.Clients.Remove(toDelete); db.SaveChanges(); }
                    }
                    LoadClients();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка удаления (возможно, у клиента есть брони): " + ex.Message);
                }
            }
        }
    }
}
