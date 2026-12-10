using System.Reflection;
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



        #region



        #endregion

        #region Button event
        private void SubWindowManager_Click(object sender, RoutedEventArgs e)
        {
            if (sender is not Button button || button.Tag is not string tag)
                return;

            Window? windowSelected;

            switch (tag)
            {
                case "HelloWorld":
                    windowSelected = new HelloWorld();
                    break;
                case "GUIProperties":
                    windowSelected = new GUI_properties();
                    break;
                case "TextBlock":
                    windowSelected = new tutorialsEU_Full.TutorialWindows.TextBlock();
                    break;
                case "Labels":
                    windowSelected = new HelloWorld();
                    break;
                case "TextBox":
                    windowSelected = new HelloWorld();
                    break;
                case "Buttons/Events":
                    windowSelected = new HelloWorld();
                    break;
                case "1":
                    windowSelected = new HelloWorld();
                    break;
                case "2":
                    windowSelected = new HelloWorld();
                    break;
                case "3":
                    windowSelected = new HelloWorld();
                    break;
                case "4":
                    windowSelected = new HelloWorld();
                    break;
                default:
                    return;
            }

            windowSelected.Owner = this;
            windowSelected.Topmost = true;
            windowSelected.ResizeMode = ResizeMode.NoResize;
            windowSelected.ShowInTaskbar = false;
            windowSelected.WindowStartupLocation = WindowStartupLocation.CenterOwner;
            windowSelected.ShowDialog();
        }
        #endregion

    }
}