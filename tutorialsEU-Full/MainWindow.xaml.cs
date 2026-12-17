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
using tutorialsEU_Full.TutorialGroupPages;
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
            MainFrame.Navigate(new group1Page());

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
                    windowSelected = new Labels();
                    break;
                case "TextBox":
                    windowSelected = new tutorialsEU_Full.TutorialWindows.TextBox();
                    break;
                case "Buttons/Events":
                    windowSelected = new ButtonsEvents();
                    break;
                case "RadioButtons":
                    windowSelected = new HelloWorld();
                    break;
                case "CheckBoxes":
                    windowSelected = new HelloWorld();
                    break;
                case "PasswordBox":
                    windowSelected = new HelloWorld();
                    break;
                case "Images":
                    windowSelected = new HelloWorld();
                    break;
                case "SliderDataBinding":
                    windowSelected = new HelloWorld();
                    break;
                case "Calendar":
                    windowSelected = new HelloWorld();
                    break;
                case "DatePicker":
                    windowSelected = new HelloWorld();
                    break;
                case "Expander":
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