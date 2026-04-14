using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace p3_ProgramReview
{
    /// <summary>
    /// CheckWindows.xaml の相互作用ロジック
    /// </summary>
    public partial class CheckWindow : Window
    {
        public CheckWindow()
        {
            InitializeComponent();
        }
        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            TextBoxApple.IsEnabled = false;
            TextBoxOrange.IsEnabled = false;
            TextBoxPineapple.IsEnabled = false;
        }

        private void buttonMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void checkBoxApple_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxApple.IsEnabled = true;
        }
        private void checkBoxApple_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxApple.IsEnabled = false;
            TextBoxApple.Text = "0";
            labelApple.Content = "0";
        }

        private void TextBoxApple_TextChanged(object sender, TextChangedEventArgs e)
        {
            int quantity = 0;
            int price = 0;
            if (int.TryParse(TextBoxApple.Text, out quantity))
            {
                if (quantity > 0)
                {
                    price = quantity * 100;
                    labelApple.Content = price.ToString();
                }

            }

        }

        

        private void checkBoxOrange_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxOrange.IsEnabled = true;
        }
        private void checkBoxOrange_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxOrange.IsEnabled = false;
            TextBoxOrange.Text = "0";
            labelOrange.Content = "0";
        }
        private void TextBoxOrange_TextChanged(object sender, TextChangedEventArgs e)
        {
            int quantity = 0;
            int price = 0;
            if (int.TryParse(TextBoxOrange.Text, out quantity))
            {
                if (quantity > 0)
                {
                    price = quantity * 150;
                    labelOrange.Content = price.ToString();
                }

            }

        }


        private void checkBoxPineapple_Checked(object sender, RoutedEventArgs e)
        {
            TextBoxPineapple.IsEnabled = true;
        }
        private void checkBoxPineapple_Unchecked(object sender, RoutedEventArgs e)
        {
            TextBoxPineapple.IsEnabled = false;
            TextBoxPineapple.Text = "0";
            labelPineapple.Content = "0";
        }
        private void TextBoxPineapple_TextChanged(object sender, TextChangedEventArgs e)
        {
            int quantity = 0;
            int price = 0;
            if (int.TryParse(TextBoxPineapple.Text, out quantity))
            {
                if (quantity > 0)
                {
                    price = quantity * 250;
                    labelPineapple.Content = price.ToString();
                }
            }
        }

        private void buttonSum_Click(object sender, RoutedEventArgs e)
        {
            int apple= int.Parse(labelApple.Content.ToString());
            int orange = int.Parse(labelOrange.Content.ToString());
            int pineapple = int.Parse(labelPineapple.Content.ToString());
            int price = apple + orange + pineapple;

            labelSum.Content = price.ToString();
        }
    }

    }
