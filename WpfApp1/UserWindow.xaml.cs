using System.Windows;

namespace WpfAppTasks
{
    public partial class UserWindow : Window
    {
        private string _oldLogin = "";
        private string _role = "";

        public UserWindow(string role)
        {
            InitializeComponent();
            _role = role;
        }

        public UserWindow(User user) : this(user.Role)
        {
            _oldLogin = user.Login;
            txtLogin.Text = user.Login;
            txtPass.Text = user.Password;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtLogin.Text) || string.IsNullOrWhiteSpace(txtPass.Text))
            {
                MessageBox.Show("Заполните все поля!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_oldLogin == "")
                Database.AddUser(txtLogin.Text, txtPass.Text, _role);
            else
                Database.UpdateUser(_oldLogin, txtLogin.Text, txtPass.Text);

            this.DialogResult = true;
            this.Close();
        }
    }
}