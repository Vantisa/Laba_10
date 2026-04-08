using System;
using System.Windows;

namespace WpfApp1
{
    public partial class MainWindow : Window
    {
        private Worker _currentWorker;

        public MainWindow()
        {
            InitializeComponent();
        }

        public MainWindow(Worker worker) : this()
        {
            _currentWorker = worker;
            LoadWorkerData();
        }

        private void LoadWorkerData()
        {
            if (_currentWorker == null) return;

            FullNameText.Text = _currentWorker.FullName;
            BirthDateText.Text = _currentWorker.BirthDate.ToString("dd.MM.yyyy");
            AgeText.Text = $"{_currentWorker.Age} лет";
            EmailText.Text = _currentWorker.Email;
            PhoneText.Text = _currentWorker.PhoneNumber;
            PositionText.Text = _currentWorker.Position;
            DepartmentText.Text = _currentWorker.Department;
            SalaryText.Text = $"{_currentWorker.Salary:N0} руб.";
            ExperienceText.Text = $"{_currentWorker.Experience} лет(а)";
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var loginWindow = new LoginWindow();
            loginWindow.Show();
            this.Close();
        }

        private void DeleteAccountButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBoxResult result = MessageBox.Show(
                "Вы уверены, что хотите удалить свой аккаунт?\nЭто действие нельзя отменить!",
                "Подтверждение удаления",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                var passwordDialog = new PasswordConfirmDialog(_currentWorker.Email);
                passwordDialog.ShowDialog();

                if (passwordDialog.IsConfirmed)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var worker = context.Workers.Find(_currentWorker.Id);
                            if (worker != null)
                            {
                                context.Workers.Remove(worker);
                                context.SaveChanges();

                                MessageBox.Show("Аккаунт успешно удален!", "Успех",
                                               MessageBoxButton.OK, MessageBoxImage.Information);

                                var loginWindow = new LoginWindow();
                                loginWindow.Show();
                                this.Close();
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                       MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}