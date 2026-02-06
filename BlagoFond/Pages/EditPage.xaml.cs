using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using BlagoFond.Data;
using BlagoFond.Models;
using System.Data.Entity;

namespace BlagoFond.Pages
{
    /// <summary>
    /// Логика взаимодействия для EditPage.xaml
    /// </summary>
    public partial class EditPage : Page
    {
        private UserDisplayItem _userDisplayItem;
        private User _user;
        private UserProfile _profile;

        public EditPage(UserDisplayItem userDisplay)
        {
            InitializeComponent();
            _userDisplayItem = userDisplay ?? new UserDisplayItem();
            LoadData();
            LoadRole();
        }

        private void LoadData()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    // Загружаем пользователя
                    _user = context.users
                        .FirstOrDefault(u => u.UsersId == _userDisplayItem.UsersId);

                    if (_user != null)
                    {
                        // Загружаем профиль пользователя
                        _profile = context.user_profiles
                            .FirstOrDefault(p => p.UsersId == _user.UsersId);

                        // Заполняем поля данными
                        txtEmail.Text = _user.Email ?? "";

                        if (_user.CreatedAt != DateTime.MinValue)
                        {
                            dpregdate.SelectedDate = _user.CreatedAt;
                        }

                        // Заполняем данные профиля, если он существует
                        if (_profile != null)
                        {
                            txtSecondName.Text = _profile.SecondName ?? "";
                            txtFirstName.Text = _profile.FirstName ?? "";
                            txtPatronimyc.Text = _profile.Patronymic ?? "";
                            txtPhone.Text = _profile.Phone ?? "";
                        }
                        else
                        {
                            // Используем данные из UserDisplayItem
                            txtSecondName.Text = _userDisplayItem.SecondName ?? "";
                            txtFirstName.Text = _userDisplayItem.FirstName ?? "";
                            txtPatronimyc.Text = _userDisplayItem.Patronymic ?? "";
                            txtPhone.Text = _userDisplayItem.Phone ?? "";
                        }

                        // Устанавливаем выбранную роль
                        if (!string.IsNullOrEmpty(_userDisplayItem.RoleName))
                        {
                            var role = context.user_roles
                                .FirstOrDefault(r => r.RoleName == _userDisplayItem.RoleName);
                            if (role != null)
                            {
                                cmbRole.SelectedValue = role.UserRolesId;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}",
                    "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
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

        private void SaveUser()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // 1. Обновляем данные пользователя (Users таблица)
                    var userToUpdate = db.users
                        .FirstOrDefault(u => u.UsersId == _userDisplayItem.UsersId);

                    if (userToUpdate != null)
                    {
                        // Обновляем основные данные пользователя
                        userToUpdate.Email = txtEmail.Text;

                        if (cmbRole.SelectedValue != null)
                        {
                            userToUpdate.UserRoleId = (int)cmbRole.SelectedValue;
                        }

                        if (dpregdate.SelectedDate.HasValue)
                        {
                            userToUpdate.CreatedAt = dpregdate.SelectedDate.Value;
                        }

                        // 2. Обновляем или создаем профиль (UserProfile таблица)
                        var profileToUpdate = db.user_profiles
                            .FirstOrDefault(p => p.UsersId == userToUpdate.UsersId);

                        if (profileToUpdate == null)
                        {
                            // Создаем новый профиль
                            profileToUpdate = new UserProfile
                            {
                                UsersId = userToUpdate.UsersId,
                                SecondName = txtSecondName.Text,
                                FirstName = txtFirstName.Text,
                                Patronymic = txtPatronimyc.Text,
                                Phone = txtPhone.Text
                            };
                            db.user_profiles.Add(profileToUpdate);
                        }
                        else
                        {
                            // Обновляем существующий профиль
                            profileToUpdate.SecondName = txtSecondName.Text;
                            profileToUpdate.FirstName = txtFirstName.Text;
                            profileToUpdate.Patronymic = txtPatronimyc.Text;
                            profileToUpdate.Phone = txtPhone.Text;
                        }

                        db.SaveChanges();
                        MessageBox.Show("Данные успешно сохранены",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден в базе данных",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка сохранения: {ex.Message}");
            }
        }

        private void DeleteUser()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    // Находим пользователя и его профиль
                    var userToDelete = db.users
                        .FirstOrDefault(u => u.UsersId == _userDisplayItem.UsersId);

                    if (userToDelete != null)
                    {
                        // Сначала удаляем профиль (если он существует)
                        var profileToDelete = db.user_profiles
                            .FirstOrDefault(p => p.UsersId == userToDelete.UsersId);

                        if (profileToDelete != null)
                        {
                            db.user_profiles.Remove(profileToDelete);
                        }

                        // Затем удаляем пользователя
                        db.users.Remove(userToDelete);

                        db.SaveChanges();
                        MessageBox.Show("Пользователь и его профиль успешно удалены",
                            "Успех", MessageBoxButton.OK, MessageBoxImage.Information);

                        // Возвращаемся на предыдущую страницу
                        NavigationService.GoBack();
                    }
                    else
                    {
                        MessageBox.Show("Пользователь не найден в базе данных",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка удаления: {ex.Message}");
            }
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
                SaveUser();
                NavigationService.GoBack();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            // Запрашиваем подтверждение удаления
            var userName = $"{txtSecondName.Text} {txtFirstName.Text} {txtPatronimyc.Text}".Trim();
            if (string.IsNullOrEmpty(userName))
            {
                userName = _userDisplayItem.Email;
            }

            var result = MessageBox.Show($"Вы действительно хотите удалить пользователя {userName}?\n\n" +
                                       "Это действие нельзя отменить!",
                                       "Подтверждение удаления",
                                       MessageBoxButton.YesNo,
                                       MessageBoxImage.Warning);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    DeleteUser();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}",
                        "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private bool ValidateForm()
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                MessageBox.Show("Введите email", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtEmail.Focus();
                return false;
            }

            if (cmbRole.SelectedItem == null)
            {
                MessageBox.Show("Выберите роль пользователя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                cmbRole.Focus();
                return false;
            }

            if (dpregdate.SelectedDate == null)
            {
                MessageBox.Show("Выберите дату регистрации", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                dpregdate.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtSecondName.Text))
            {
                MessageBox.Show("Введите фамилию", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtSecondName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtFirstName.Focus();
                return false;
            }

            // Проверка email
            if (!IsValidEmail(txtEmail.Text))
            {
                MessageBox.Show("Введите корректный email адрес", "Ошибка",
                    MessageBoxButton.OK, MessageBoxImage.Error);
                txtEmail.Focus();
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