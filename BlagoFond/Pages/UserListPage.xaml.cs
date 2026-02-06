using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using BlagoFond.Data;
using BlagoFond.Models;

namespace BlagoFond.Pages
{
    public partial class UserListPage : Page
    {
        public UserListPage()
        {
            InitializeComponent();
            Loaded += PageLoaded;
        }

        private void PageLoaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Класс для отображения данных
       

        private List<UserDisplayItem> _allUsers = new List<UserDisplayItem>();

        private void LoadData()
        {
            try
            {
                using (var context = new AppDbContext())
                {
                    // Используем JOIN запрос с проекцией
                    _allUsers = (from u in context.users
                                 join p in context.user_profiles
                                     on u.UsersId equals p.UsersId into profileJoin
                                 from p in profileJoin.DefaultIfEmpty() // LEFT JOIN
                                 join r in context.user_roles
                                     on u.UserRoleId equals r.UserRolesId into roleJoin
                                 from r in roleJoin.DefaultIfEmpty() // LEFT JOIN
                                 select new UserDisplayItem
                                 {
                                     UsersId = u.UsersId,
                                     Email = u.Email,
                                     CreatedAt = u.CreatedAt,
                                     FirstName = p != null ? p.FirstName : null,
                                     SecondName = p != null ? p.SecondName : null,
                                     Patronymic = p != null ? p.Patronymic : null,
                                     Phone = p != null ? p.Phone : null,
                                     RoleName = r != null ? r.RoleName : null
                                 })
                                .ToList();

                    // Показываем всех
                    lvUsers.ItemsSource = _allUsers;

                    // Загружаем роли для фильтра
                    var roles = context.user_roles
                        .Select(r => r.RoleName)
                        .Distinct()
                        .OrderBy(r => r)
                        .ToList();

                    cmbRoleFilter.Items.Clear();
                    cmbRoleFilter.Items.Add("Все роли");
                    foreach (var role in roles)
                    {
                        cmbRoleFilter.Items.Add(role);
                    }
                    cmbRoleFilter.SelectedIndex = 0;

                    UpdateStatus(_allUsers.Count);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки: {ex.Message}\n{ex.InnerException?.Message}");
            }
        }

        private void ApplyFilters()
        {
            if (_allUsers == null || _allUsers.Count == 0)
                return;

            // Фильтруем в памяти
            IEnumerable<UserDisplayItem> filtered = _allUsers;

            // Фильтр по поиску
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                filtered = filtered.Where(u =>
                    (!string.IsNullOrEmpty(u.SecondName) && u.SecondName.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(u.FirstName) && u.FirstName.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(u.Patronymic) && u.Patronymic.ToLower().Contains(search)) ||
                    (!string.IsNullOrEmpty(u.Email) && u.Email.ToLower().Contains(search)));
            }

            // Фильтр по роли
            if (cmbRoleFilter.SelectedIndex > 0)
            {
                string roleName = cmbRoleFilter.SelectedItem.ToString();
                filtered = filtered.Where(u => u.RoleName == roleName);
            }

            var result = filtered.ToList();
            lvUsers.ItemsSource = result;
            UpdateStatus(result.Count);
        }

        private void UpdateStatus(int count)
        {
            tbStatus.Text = $"Найдено сотрудников: {count}";
        }

        private void txtSearch_TextChanged(object sender, TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void cmbRoleFilter_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        // Обработчик двойного клика по элементу ListView
        private void lvUsers_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            // Проверяем, что кликнули по элементу ListView
            if (lvUsers.SelectedItem is UserDisplayItem selectedUser)
            {             
             NavigationService?.Navigate(new EditPage(selectedUser));    
            }
                
            
        }

        // Кнопка обновления данных
        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        // Кнопка удаления пользователя
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (lvUsers.SelectedItem is UserDisplayItem selectedUser)
            {
                var result = MessageBox.Show($"Вы действительно хотите удалить пользователя {selectedUser.SecondName} {selectedUser.FirstName}?",
                    "Подтверждение удаления", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    try
                    {
                        using (var context = new AppDbContext())
                        {
                            var userToDelete = context.users.FirstOrDefault(u => u.UsersId == selectedUser.UsersId);
                            if (userToDelete != null)
                            {
                                context.users.Remove(userToDelete);
                                context.SaveChanges();
                                MessageBox.Show("Пользователь успешно удален",
                                    "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                                LoadData(); // Перезагружаем список
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Ошибка удаления: {ex.Message}",
                            "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя для удаления",
                    "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}