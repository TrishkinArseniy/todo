using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace WpfAppTasks
{
    public partial class MainWindow : Window
    {
        private User _currentUser;

        public MainWindow(User user)
        {
            InitializeComponent();
            _currentUser = user;
            txtUserInfo.Text = $"Пользователь: {_currentUser.Login} | Роль: {_currentUser.Role.ToUpper()}";

            if (_currentUser.Role == "user")
                tabUsers.Visibility = Visibility.Collapsed;
            else if (_currentUser.Role == "admin")
                tabUsers.Header = "Пользователи (Юзеры)";
            else if (_currentUser.Role == "superadmin")
                tabUsers.Header = "Пользователи (Админы)";

            LoadTasks();
            LoadUsers();
        }

        private void LoadTasks()
        {
            List<Task> tasks = Database.GetTasks(_currentUser.Login, _currentUser.Role);
            TasksList.ItemsSource = tasks;
        }

        private void LoadUsers()
        {
            if (_currentUser.Role == "admin")
                UsersList.ItemsSource = Database.GetUsers("user");
            else if (_currentUser.Role == "superadmin")
                UsersList.ItemsSource = Database.GetUsers("admin");
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewTask.Text))
            {
                MessageBox.Show("Текст задачи не может быть пустым!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Database.AddTask(_currentUser.Login, txtNewTask.Text);
            txtNewTask.Clear();
            LoadTasks();
            MessageBox.Show("Задача добавлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void CheckBox_Changed(object sender, RoutedEventArgs e)
        {
            var cb = sender as CheckBox;
            var task = cb.DataContext as Task;
            if (task != null)
                Database.UpdateTask(task.Id, task.Text, cb.IsChecked == true);
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var task = btn.DataContext as Task;

            string newText = Microsoft.VisualBasic.Interaction.InputBox($"Изменить задачу пользователя {task.Login}:", "Редактирование", task.Text);

            if (!string.IsNullOrWhiteSpace(newText) && newText != task.Text)
            {
                Database.UpdateTask(task.Id, newText, task.IsDone);
                LoadTasks();
                MessageBox.Show("Задача обновлена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var task = btn.DataContext as Task;

            var result = MessageBox.Show($"Удалить задачу пользователя {task.Login}?", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Database.DeleteTask(task.Id);
                LoadTasks();
                MessageBox.Show("Задача удалена!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnAddUser_Click(object sender, RoutedEventArgs e)
        {
            string roleToAdd = _currentUser.Role == "admin" ? "user" : "admin";
            var wnd = new UserWindow(roleToAdd);
            if (wnd.ShowDialog() == true)
            {
                LoadUsers();
                MessageBox.Show("Пользователь добавлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnEditUser_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var user = btn.DataContext as User;
            var wnd = new UserWindow(user);
            if (wnd.ShowDialog() == true)
            {
                LoadUsers();
                LoadTasks();
                MessageBox.Show("Пользователь обновлен!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnDeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var btn = sender as Button;
            var user = btn.DataContext as User;

            var result = MessageBox.Show($"Удалить пользователя {user.Login}? Все его задачи также будут удалены.", "Удаление", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                Database.DeleteUser(user.Login);
                LoadUsers();
                LoadTasks();
                MessageBox.Show("Пользователь удален!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnLogout_Click(object sender, RoutedEventArgs e)
        {
            new LoginWindow().Show();
            this.Close();
        }
    }
}