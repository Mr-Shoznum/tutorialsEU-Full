using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using tutorialsEU_Full.TutorialWindows;

namespace tutorialsEU_Full
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }



        #region Button event
        private void HelloWorldBtn_Click(object sender, RoutedEventArgs e)
        {
            // Visual Studio converts hyphens in filenames to underscores in the C# class name
            HelloWorld subwindow = new HelloWorld();

            // Actually display the window
            subwindow.Show();
        }

        private void GUIPropertiesBtn_Click(object sender, RoutedEventArgs e)
        {
            // Visual Studio converts hyphens in filenames to underscores in the C# class name
            GUI_properties subwindow = new GUI_properties();

            // Actually display the window
            subwindow.Show();
        }
        #endregion

    }
}