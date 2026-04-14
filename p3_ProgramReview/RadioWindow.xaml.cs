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
    /// RadioWindow.xaml の相互作用ロジック
    /// </summary>
    public partial class RadioWindow : Window
    {
        public RadioWindow()
        {
            InitializeComponent();
        }

        private void buttonMenu_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
