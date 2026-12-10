using System;
using System.Collections.Generic;
using System.Data.SqlClient;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Миронова_StuffHub
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            txtError.Text = "";

            string login = txtLogin.Text.Trim();
            string password = txtPassword.Password.Trim();

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                txtError.Text = "Введите логин и пароль!";
                return;
            }

            try
            {
                using (var db = new user51_dbEntities())
                {
                    var user = db.Staff.FirstOrDefault(u => u.Login == login && u.PasswordHash == password);

                    if (user != null)
                    {
                        MessageBox.Show($"Добро пожаловать, {user.FullName}!\nДолжность: {user.Position}", "Успешный вход");

                        MenuWindow menuWin = new MenuWindow(user.FullName, user.Position);
                        menuWin.Show();
                        this.Close();
                    }
                    else
                    {
                        txtError.Text = "Неверный логин или пароль!";
                    }
                }
            }
            catch (Exception ex)
            {
                txtError.Text = "Ошибка БД: " + ex.Message;
            }
        }
    }
}
