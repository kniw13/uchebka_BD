using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BlagoFond.Data;
using BlagoFond.Models;

namespace BlagoFond.Pages
{
    /// <summary>
    /// Логика взаимодействия для RegistrationPage.xaml
    /// </summary>
    public partial class RegistrationPage : Page
    {
        private User _users;

        public RegistrationPage()
        {
            InitializeComponent();
            LoadRole();
            LoadStatus();
            InitializePageForNewUser();
            _users = new User();
        }

        private void LoadRole()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    cmbRole.ItemsSource = db.user_roles.ToList();
                    cmbRole.DisplayMemberPath = "RoleName";
                    cmbRole.SelectedValuePath = "UserRolesId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки ролей: {ex.Message}");
            }
        }

        private void LoadStatus()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    cmbStatus.ItemsSource = db.user_status.ToList();
                    cmbStatus.DisplayMemberPath = "StatusName";
                    cmbStatus.SelectedValuePath = "UserStatusesId";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки статусов: {ex.Message}");
            }
        }

        private void InitializePageForNewUser()
        {
            tbTitle.Text = "Регистрация нового сотрудника";
            dpregdate.SelectedDate = DateTime.Today;
        }

        private int GetNextUserId()
        {
            using (var db = new AppDbContext())
            {
                var maxId = db.users.Max(u => (int?)u.UsersId) ?? 0;
                return maxId < 11 ? 11 : maxId + 1;
            }
        }

        private void SaveUser()
        {
            using (var db = new AppDbContext())
            {
                _users.UsersId = GetNextUserId();
                db.users.Add(_users);
                db.SaveChanges();
                MessageBox.Show($"Пользователь успешно зарегистрирован с ID: {_users.UsersId}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void UpdateEmployeeData()
        {
            _users.Username = txtUserName.Text;
            _users.PasswordHash = txtpassword.Text;
            _users.UserRoleId = (int)cmbRole.SelectedValue;
            _users.CreatedAt = dpregdate.SelectedDate.Value;
            _users.UserStatusId = (int)cmbStatus.SelectedValue;
            _users.Email = txtEmail.Text;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            if (!ValidateForm()) return;

            try
            {
                UpdateEmployeeData();
                SaveUser();
                MessageBoxResult result  =MessageBox.Show($"Успешное создание пользователя!Хотите создать его профиль?", "Круто", MessageBoxButton.YesNo, MessageBoxImage.Information);
                if (result== MessageBoxResult.Yes)
                {
                    NavigationService.Navigate(new ProfileRegistration());
                }
               
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtUserName.Text))
            {
                MessageBox.Show("Введите имя пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtpassword.Text))
            {
                MessageBox.Show("Введите пароль", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (dpregdate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату регистрации", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите email", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            return true;
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }
}