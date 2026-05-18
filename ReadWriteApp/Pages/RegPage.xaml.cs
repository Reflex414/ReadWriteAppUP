using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegPage.xaml
    /// </summary>
    public partial class RegPage : Page
    {
        public RegPage()
        {
            InitializeComponent();
        }

        private void RegButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrEmpty(LoginTextBox.Text) || string.IsNullOrEmpty(PasswordBox.Password))
            {
                MessageBox.Show("Заполните данные");
                return;
            }

            if (Core.context.Users.Any(x => x.Login == LoginTextBox.Text))
            {
                MessageBox.Show("Логин занят");
                return;
            }

            Users u = new Users();
            u.Login = LoginTextBox.Text;
            u.Nickname = NicknameTextBox.Text;
            u.Email = EmailTextBox.Text;
            u.Password = PasswordBox.Password;
            u.RoleId = 1;
            u.IsFrozen = false;
            u.Registration = DateTime.Now;

            Core.context.Users.Add(u);
            Core.context.SaveChanges();
            MessageBox.Show("Готово");
            NavigationService.GoBack();
        }

        private void BackToLogin_MouseDown(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}