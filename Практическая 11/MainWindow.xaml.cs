using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Практическая_11
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        string input = "aa aba abba abbba abca abea";
        public MainWindow()
        {
            InitializeComponent();
        }

        // Задание 1 — строки aa, aba, abba, abbba
        private void BtnTask1_Click(object sender, RoutedEventArgs e)
        {
            string pattern = @"ab*a";
            MatchCollection matches = Regex.Matches(input, pattern);

            string result = "Найдено:\n";

            for (int i = 0; i < matches.Count; i++)
            {
                result += matches[i].Value + "\n";
            }

            MessageBox.Show(result);
        }

        // Задание 2 — строки вида a?a, где ? ∈ [a–f]
        private void BtnTask2_Click(object sender, RoutedEventArgs e)
        {
            string pattern = @"a[a-f]a";
            MatchCollection matches = Regex.Matches(input, pattern);

            string result = "Найдено:\n";

            for (int i = 0; i < matches.Count; i++)
            {
                result += matches[i].Value + "\n";
            }

            MessageBox.Show(result);
        }

        private void BtnAbout_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Практическая 11\n Анисимов Егор\n Вар 7");
        }

        private void BtnExit_Click(object sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}