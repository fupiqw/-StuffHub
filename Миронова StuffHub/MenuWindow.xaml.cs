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
    /// Логика взаимодействия для MenuWindow.xaml
    /// </summary>
    public partial class MenuWindow : Window
    {
        public string UserName { get; set; }
        public string UserPosition { get; set; }

        public MenuWindow(string fullName, string position)
        {
            InitializeComponent();

            UserName = fullName;
            UserPosition = position;

            txtUserInfo.Text = $"Вы вошли как: {fullName} ({position})";

            if (position != "Администратор")
            {
                btnReports.Visibility = Visibility.Collapsed;
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            MainWindow loginWin = new MainWindow();
            loginWin.Show();
            this.Close();
        }

        private void BtnRooms_Click(object sender, RoutedEventArgs e)
        {
            RoomsWindow roomsWin = new RoomsWindow(UserPosition);
            roomsWin.ShowDialog();
        }

        private void BtnClients_Click(object sender, RoutedEventArgs e)
        {
            ClientsWindow clientsWin = new ClientsWindow(UserPosition);
            clientsWin.ShowDialog();
        }

        private void BtnBookings_Click(object sender, RoutedEventArgs e)
        {
            BookingsWindow bookingsWin = new BookingsWindow();
            bookingsWin.ShowDialog();
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            SearchWindow searchWin = new SearchWindow();
            searchWin.ShowDialog();
        }

        private void BtnReports_Click(object sender, RoutedEventArgs e)
        {
            ReportWindow reportWin = new ReportWindow();
            reportWin.ShowDialog();
        }
    }
}
