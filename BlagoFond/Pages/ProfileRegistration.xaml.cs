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
    /// Логика взаимодействия для ProfileRegistration.xaml
    /// </summary>
    public partial class ProfileRegistration : Page
    {
        private UserProfile _userProfile;

        public ProfileRegistration()
        {
            InitializeComponent();
            LoadUserID();
            InitializePageForNewProfile();
            _userProfile = new UserProfile();
        }

        private void LoadUserID()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // Загружаем только пользователей, у которых еще нет профиля
                    var usersWithoutProfile = db.users
                        .Where(u => !db.user_profiles.Any(up => up.UsersId == u.UsersId))
                        .Select(u => new
                        {
                            UserId = u.UsersId,
                            DisplayText = $"ID: {u.UsersId} - {u.Username}"
                        })
                        .ToList();

                    if (usersWithoutProfile.Any())
                    {
                        cmbUserID.ItemsSource = usersWithoutProfile;
                        cmbUserID.DisplayMemberPath = "DisplayText";
                        cmbUserID.SelectedValuePath = "UserId";
                        cmbUserID.SelectedIndex = 0;
                    }
                    else
                    {
                        MessageBox.Show("Все пользователи уже имеют профили",
                            "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void InitializePageForNewProfile()
        {
            tbTitle.Text = "Регистрация профиля пользователя";
            dpbirth.SelectedDate = DateTime.Today.AddYears(-18); // По умолчанию 18 лет
        }

        private int GetNextProfileId()
        {
            using (var db = new AppDbContext())
            {
                var maxId = db.user_profiles.Max(up => (int?)up.UserProfilesId) ?? 0;
                return maxId + 1;
            }
        }

        private void SaveProfile()
        {
            using (var db = new AppDbContext())
            {
                // Проверяем, не существует ли уже профиль для этого пользователя
                var existingProfile = db.user_profiles
                    .FirstOrDefault(up => up.UsersId == _userProfile.UsersId);

                if (existingProfile != null)
                {
                    MessageBox.Show("Профиль для этого пользователя уже существует!",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                _userProfile.UserProfilesId= GetNextProfileId();
                db.user_profiles.Add(_userProfile);
                db.SaveChanges();

                MessageBox.Show($"Профиль успешно создан с ID: {_userProfile.UserProfilesId}",
                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void UpdateProfileData()
        {
            if (cmbUserID.SelectedValue != null)
            {
                _userProfile.UsersId = (int)cmbUserID.SelectedValue;
            }

            _userProfile.SecondName = txtSecondName.Text;
            _userProfile.FirstName = txtFirstName.Text;
            _userProfile.Patronymic = txtPatronimyc.Text;

            if (dpbirth.SelectedDate.HasValue)
            {
                _userProfile.BirthDate = dpbirth.SelectedDate.Value;
            }

            _userProfile.Phone = txtPhone.Text;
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
                UpdateProfileData();
                SaveProfile();
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private bool ValidateForm()
        {
            if (cmbUserID.SelectedItem == null)
            {
                MessageBox.Show("Выберите пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            if (dpbirth.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату рождения", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка возраста (минимум 14 лет)
            if (dpbirth.SelectedDate.Value > DateTime.Today.AddYears(-14))
            {
                MessageBox.Show("Пользователь должен быть старше 14 лет", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                return false;
            }

            // Проверка телефона (опционально)
            if (!string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                if (!IsValidPhone(txtPhone.Text))
                {
                    MessageBox.Show("Введите корректный номер телефона", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            }

            return true;
        }

        private bool IsValidPhone(string phone)
        {
            // Простая проверка телефона - можно настроить под свои требования
            string digitsOnly = new string(phone.Where(char.IsDigit).ToArray());
            return digitsOnly.Length >= 10 && digitsOnly.Length <= 15;
        }
    }
}