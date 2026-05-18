using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminPage.xaml
    /// </summary>
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            RoleAppsGrid.ItemsSource = Core.context.RoleApplications.Where(r => r.Status == "Pending").ToList();
            UnfreezeAppsGrid.ItemsSource = Core.context.UnfreezeApplications.Where(u => u.Status == "Pending").ToList();
            UsersGrid.ItemsSource = Core.context.Users.ToList();
        }

        private void ApproveRole_Click(object sender, RoutedEventArgs e)
        {
            int appId = (int)((Button)sender).Tag;
            var app = Core.context.RoleApplications.FirstOrDefault(a => a.ID == appId);
            if (app != null)
            {
                app.Status = "Approved"; 
                var user = Core.context.Users.FirstOrDefault(u => u.ID == app.UserId);
                if (user != null) user.RoleId = 2;

                Core.context.SaveChanges();
                LoadData();
            }
        }

        private void RejectRole_Click(object sender, RoutedEventArgs e)
        {
            int appId = (int)((Button)sender).Tag;
            var app = Core.context.RoleApplications.FirstOrDefault(a => a.ID == appId);
            if (app != null)
            {
                app.Status = "Rejected"; 
                Core.context.SaveChanges();
                LoadData();
            }
        }

        private void ApproveUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            int appId = (int)((Button)sender).Tag;
            var app = Core.context.UnfreezeApplications.FirstOrDefault(a => a.ID == appId);
            if (app != null)
            {
                app.Status = "Approved";

                if (app.TargetTypeId == 1)
                {
                    var user = Core.context.Users.FirstOrDefault(u => u.ID == app.UserId);
                    if (user != null) user.IsFrozen = false;
                }
                else if (app.TargetTypeId == 2 && app.TargetBookId != null)
                {
                    var book = Core.context.Books.FirstOrDefault(b => b.ID == app.TargetBookId);
                    if (book != null) book.IsFrozen = false;
                }

                Core.context.SaveChanges();
                LoadData();
            }
        }

        private void RejectUnfreeze_Click(object sender, RoutedEventArgs e)
        {
            int appId = (int)((Button)sender).Tag;
            var app = Core.context.UnfreezeApplications.FirstOrDefault(a => a.ID == appId);
            if (app != null)
            {
                app.Status = "Rejected";
                Core.context.SaveChanges();
                LoadData();
            }
        }

        private void MakeAuthor_Click(object sender, RoutedEventArgs e)
        {
            int userId = (int)((Button)sender).Tag;
            var user = Core.context.Users.FirstOrDefault(u => u.ID == userId);
            if (user != null)
            {
                user.RoleId = 2; 
                Core.context.SaveChanges();
                LoadData();
            }
        }

        private void ResetPassword_Click(object sender, RoutedEventArgs e)
        {
            int userId = (int)((Button)sender).Tag;
            var user = Core.context.Users.FirstOrDefault(u => u.ID == userId);
            if (user != null)
            {
                user.Password = "12345"; 
                Core.context.SaveChanges();
                MessageBox.Show($"Пароль пользователя {user.Nickname} сброшен на '12345'.");
            }
        }

        private void ToggleFreezeUser_Click(object sender, RoutedEventArgs e)
        {
            int userId = (int)((Button)sender).Tag;
            var user = Core.context.Users.FirstOrDefault(u => u.ID == userId);
            if (user != null)
            {
                user.IsFrozen = !user.IsFrozen; 
                Core.context.SaveChanges();
                LoadData();
            }
        }
    }
}