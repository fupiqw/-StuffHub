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
    /// Логика взаимодействия для ClientEditWindow.xaml
    /// </summary>
    public partial class ClientEditWindow : Window
    {
        private int? _clientId = null;

        public ClientEditWindow(int? clientId = null)
        {
            InitializeComponent();
            _clientId = clientId;

            if (_clientId.HasValue)
            {
                Title = "Редактирование клиента";
                LoadClientData();
            }
        }

        private void LoadClientData()
        {
            using (var db = new user51_dbEntities())
            {
                var client = db.Clients.FirstOrDefault(c => c.ClientID == _clientId.Value);
                if (client != null)
                {
                    txtFullName.Text = client.FullName;
                    txtPassport.Text = client.PassportData;
                    txtPhone.Text = client.Phone;
                }
            }
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Введите ФИО клиента!");
                return;
            }

            try
            {
                using (var db = new user51_dbEntities())
                {
                    if (_clientId.HasValue)
                    {
                        var client = db.Clients.FirstOrDefault(c => c.ClientID == _clientId.Value);
                        if (client != null)
                        {
                            client.FullName = txtFullName.Text;
                            client.PassportData = txtPassport.Text;
                            client.Phone = txtPhone.Text;
                        }
                    }
                    else
                    {
                        var newClient = new Clients
                        {
                            FullName = txtFullName.Text,
                            PassportData = txtPassport.Text,
                            Phone = txtPhone.Text
                        };
                        db.Clients.Add(newClient);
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

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
        }
    }
}
