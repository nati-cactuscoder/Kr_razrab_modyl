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

namespace Pr_23._102_Zaiceva_2
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

        
            try
            {
                string inputText = InputTextBox.Text.Trim();

                if (string.IsNullOrWhiteSpace(inputText))
                {
                    ErrorText.Text = "Введите предложение";
                    return;
                }

                int vowelsCount = inputText.Count(c => "".Contains(c));
                string[] words = inputText.Split(' ');
                string longestWord = words.OrderByDescending(w => w.Length).First();

                VowelsCountText.Text = vowelsCount.ToString();
                LongestWordText.Text = longestWord;
                ErrorText.Text = "";
            }
            catch (Exception ex)
            {
                ErrorText.Text = $"Ошибка: {ex.Message}";
            }
        }
    }
}

