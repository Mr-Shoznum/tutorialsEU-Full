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

namespace tutorialsEU_Full.TutorialWindows
{
    /// <summary>
    /// Interaction logic for GUI_properties.xaml
    /// </summary>
    public partial class GUI_properties : Window
    {
        public GUI_properties()
        {
            InitializeComponent();
            myButton.FontSize = 50;
            myButton.Content = "Hello World";

        }
        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }

}
