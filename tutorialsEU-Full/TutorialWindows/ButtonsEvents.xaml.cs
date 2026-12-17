using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using tutorialsEU_Full.TutorialGroupPages;

namespace tutorialsEU_Full.TutorialWindows
{
    /// <summary>
    /// Interaction logic for ButtonsEvents.xaml
    /// </summary>
    public partial class ButtonsEvents : Window
    {
        public ButtonsEvents()
        {
            InitializeComponent();
        }
        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
