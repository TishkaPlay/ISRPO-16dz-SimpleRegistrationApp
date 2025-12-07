using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleRegistrationApp
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            Regex regex = new Regex("[^0-9]+");
            e.Handled = regex.IsMatch(e.Text);
        }

        private void Registration_btn_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Nametxt.Text))
            {
                MessageBox.Show("Введите имя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Nametxt.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(Agetxt.Text))
            {
                MessageBox.Show("Введите корректный возраст", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Agetxt.Focus();
                return;
            }

            if (!int.TryParse(Agetxt.Text, out int age))
            {
                MessageBox.Show("Только число!", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Agetxt.Focus();
                return;
            }

            if ((age < 0) || (age > 120))
            {
                MessageBox.Show("Введите корректный возраст (1-120)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Agetxt.Focus();
                return;
            }

            if (Passwordtxt.Password.Length < 6)
            {
                MessageBox.Show("Введите корректный пароль (>6)", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                Passwordtxt.Focus();
                return;

            }

            MessageBox.Show("Регистрация успешна!", "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        private void Nametxt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void Agetxt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
        private void Passwordtxt_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}
