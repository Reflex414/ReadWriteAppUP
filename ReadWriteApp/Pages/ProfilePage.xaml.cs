using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для ProfilePage.xaml
    /// </summary>
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadUserData();
        }

        private void LoadUserData()
        {
            var user = Core.CurrentUser;
            if (user == null) return;

            NicknameText.Text = user.Nickname;
            LoginText.Text = $"Логин: {user.Login}";
            EmailText.Text = $"Электронная почта: {user.Email}";

            string roleName = "Читатель";
            if (user.RoleId == 2) roleName = "Автор";
            if (user.RoleId == 3) roleName = "Администратор";
            RoleText.Text = $"Роль: {roleName}";

            if (user.RoleId != 1)
            {
                ApplyAuthorBtn.Visibility = Visibility.Collapsed;
            }

            if (user.IsFrozen == true)
            {
                FrozenBorder.Visibility = Visibility.Visible;
                FrozenReasonText.Text = "Причина: Нарушение правил публикации материалов или правил комментирования платформы «Читай, Пиши и не спиши»®. Для восстановления доступа отправьте апелляцию администратору.";
            }

            var myReviews = Core.context.Reviews.Where(r => r.UserId == user.ID).ToList();
            MyReviewsList.ItemsSource = myReviews;
        }

        private void ApplyAuthor_Click(object sender, RoutedEventArgs e)
        {
            bool alreadyApplied = Core.context.RoleApplications
                .Any(r => r.UserId == Core.CurrentUser.ID && r.Status == "Pending");

            if (alreadyApplied)
            {
                MessageBox.Show("Вы уже подали заявку на роль Автора. Ожидайте решения администрации.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var request = new RoleApplications
            {
                UserId = Core.CurrentUser.ID,
                ApplicationDate = DateTime.Now,
                Status = "Pending"
            };

            Core.context.RoleApplications.Add(request);
            Core.context.SaveChanges();

            MessageBox.Show("Заявка на роль Автора успешно отправлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void AppealFrozen_Click(object sender, RoutedEventArgs e)
        {
            bool alreadyApplied = Core.context.UnfreezeApplications
                .Any(u => u.UserId == Core.CurrentUser.ID && u.TargetTypeId == 1 && u.Status == "Pending");

            if (alreadyApplied)
            {
                MessageBox.Show("Вы уже отправили заявку на рассмотрение. Пожалуйста, ожидайте ответа.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var request = new UnfreezeApplications
            {
                UserId = Core.CurrentUser.ID,
                TargetTypeId = 1, 
                Reason = "Прошу разморозить мой профиль. Обязуюсь соблюдать правила поведения в сообществе.",
                ApplicationDate = DateTime.Now,
                Status = "Pending"
            };

            Core.context.UnfreezeApplications.Add(request);
            Core.context.SaveChanges();

            MessageBox.Show("Ваша заявка на снятие заморозки отправлена администратору.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}