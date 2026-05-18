using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace ReadWriteApp.Pages
{
    /// <summary>
    /// Логика взаимодействия для BookPage.xaml
    /// </summary>
    public partial class BookPage : Page
    {
        private Books _currentBook;
        private string _complaintTarget = "";
        private int? _targetReviewId = null;

        public BookPage(Books selectedBook)
        {
            InitializeComponent();
            _currentBook = selectedBook;
            LoadBookData();
        }

        private void LoadBookData()
        {
            if (_currentBook == null) return;

            TitleTextBlock.Text = _currentBook.BookName;
            DescriptionTextBlock.Text = _currentBook.Description;

            if (!string.IsNullOrWhiteSpace(_currentBook.ImageURL))
            {
                try
                {
                    BookCoverImage.Source = new System.Windows.Media.Imaging.BitmapImage(new Uri(_currentBook.ImageURL));
                }
                catch
                {

                }
            }

            if (_currentBook.Users != null)
            {
                AuthorTextBlock.Text = $"Автор: {_currentBook.Users.Nickname}";
            }

            var bookGenres = Core.context.BooksGenres
                .Where(bg => bg.BookId == _currentBook.ID)
                .Select(bg => bg.Genres.GenreName)
                .ToList();

            if (bookGenres.Any())
            {
                GenresTextBlock.Text = $"Жанры: {string.Join(", ", bookGenres)}";
            }
            else
            {
                GenresTextBlock.Text = "Жанры: не указаны";
            }

            if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 3)
            {
                AdminFreezeBtn.Visibility = Visibility.Visible;
            }

            var reviews = Core.context.Reviews.Where(r => r.BookId == _currentBook.ID).OrderByDescending(r => r.ReviewDate).ToList();
            ReviewsItemsControl.ItemsSource = reviews;
        }

        private void ReadBook_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ReadBookPage(_currentBook));
        }

        private void ReportBook_Click(object sender, RoutedEventArgs e)
        {
            _complaintTarget = "Book";
            _targetReviewId = null;
            ShowComplaintPanel("Жалоба на книгу. Опишите причину:");
        }

        private void ReportAuthor_Click(object sender, RoutedEventArgs e)
        {
            _complaintTarget = "Author";
            _targetReviewId = null;
            ShowComplaintPanel("Жалоба на автора. Опишите причину:");
        }

        private void ReportReview_Click(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                _complaintTarget = "Review";
                _targetReviewId = (int)btn.Tag;
                ShowComplaintPanel("Жалоба на отзыв. Опишите причину:");
            }
        }

        private void ShowComplaintPanel(string title)
        {
            ComplaintTitle.Text = title;
            ComplaintPanel.Visibility = Visibility.Visible;
            ReviewPanel.Visibility = Visibility.Collapsed;
        }

        private void CancelComplaint_Click(object sender, RoutedEventArgs e)
        {
            ComplaintPanel.Visibility = Visibility.Collapsed;
            ComplaintReasonTextBox.Clear();
        }

        private void SubmitComplaint_Click(object sender, RoutedEventArgs e)
        {
            string reason = ComplaintReasonTextBox.Text;
            if (string.IsNullOrWhiteSpace(reason))
            {
                MessageBox.Show("Пожалуйста, опишите причину жалобы.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var complaint = new Complaints
            {
                UserId = Core.CurrentUser.ID,
                CreatedAt = DateTime.Now
            };

            if (_complaintTarget == "Book")
            {
                complaint.BookId = _currentBook.ID;
                complaint.Reason = reason;
            }
            else if (_complaintTarget == "Author")
            {
                complaint.BookId = _currentBook.ID;
                complaint.Reason = $"[ЖАЛОБА НА АВТОРА] {reason}";
            }
            else if (_complaintTarget == "Review")
            {
                complaint.ReviewId = _targetReviewId;
                complaint.Reason = reason;
            }

            Core.context.Complaints.Add(complaint);
            Core.context.SaveChanges();

            MessageBox.Show("Жалоба успешно отправлена администратору.", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            CancelComplaint_Click(null, null);
        }

        private void LeaveReview_Click(object sender, RoutedEventArgs e)
        {
            ReviewPanel.Visibility = Visibility.Visible;
            ComplaintPanel.Visibility = Visibility.Collapsed;
        }

        private void CancelReview_Click(object sender, RoutedEventArgs e)
        {
            ReviewPanel.Visibility = Visibility.Collapsed;
            ReviewTextBox.Clear();
            RatingComboBox.SelectedIndex = -1;
        }

        private void SubmitReview_Click(object sender, RoutedEventArgs e)
        {
            string text = ReviewTextBox.Text;

            if (string.IsNullOrWhiteSpace(text) || RatingComboBox.SelectedItem == null)
            {
                MessageBox.Show("Пожалуйста, выберите оценку и напишите текст отзыва.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string ratingStr = ((ComboBoxItem)RatingComboBox.SelectedItem).Content.ToString();
            int rating = int.Parse(ratingStr);

            var newReview = new Reviews
            {
                Text = text,
                Rating = rating,
                UserId = Core.CurrentUser.ID,
                BookId = _currentBook.ID,
                ReviewDate = DateTime.Now
            };

            Core.context.Reviews.Add(newReview);
            Core.context.SaveChanges();

            MessageBox.Show("Ваш отзыв опубликован!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            CancelReview_Click(null, null);
            LoadBookData();
        }

        private void AdminFreeze_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Заморозить эту книгу?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                _currentBook.IsFrozen = true;
                Core.context.SaveChanges();
                MessageBox.Show("Книга заморожена.", "Успех");
                NavigationService.GoBack();
            }
        }

        private void AdminReviewBtn_Loaded(object sender, RoutedEventArgs e)
        {
            Button btn = sender as Button;
            if (btn != null)
            {
                if (Core.CurrentUser != null && Core.CurrentUser.RoleId == 3)
                    btn.Visibility = Visibility.Visible;
                else
                    btn.Visibility = Visibility.Collapsed;
            }
        }

        private void AdminDeleteReview_Click(object sender, RoutedEventArgs e)
        {
            if (MessageBox.Show("Удалить этот отзыв за нарушение?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Warning) == MessageBoxResult.Yes)
            {
                Button btn = sender as Button;
                int reviewId = (int)btn.Tag;

                var review = Core.context.Reviews.FirstOrDefault(r => r.ID == reviewId);
                if (review != null)
                {
                    Core.context.Reviews.Remove(review);
                    Core.context.SaveChanges();
                    MessageBox.Show("Отзыв удален.", "Успех");
                    LoadBookData();
                }
            }
        }
    }
}