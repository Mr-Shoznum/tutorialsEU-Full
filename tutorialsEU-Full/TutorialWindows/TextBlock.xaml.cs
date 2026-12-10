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
    /// Interaction logic for TextBlock.xaml
    /// </summary>
    public partial class TextBlock : Window
    {
        public TextBlock()
        {
            InitializeComponent();
            testTextBlock.Text = "Hello from the cs side!";

           

        }
        private void backBtn_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Hyperlink_RequestNavigate(object sender, System.Windows.Navigation.RequestNavigateEventArgs e)
        {
            string url = e.Uri.OriginalString;
            if (!url.StartsWith("http://") && !url.StartsWith("https://"))
                url = "https://" + url;

            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(url) { UseShellExecute = true });
            e.Handled = true;
        }
        private void ShowCodeBehindChanges_Click(object sender, RoutedEventArgs e)
        {
            Button backBtn = new Button();
            backBtn.Click += backBtn_Click;
            backBtn.Content = "<- Back";
            backBtn.MaxWidth = 60;
            backBtn.HorizontalAlignment = HorizontalAlignment.Left;


            System.Windows.Controls.TextBlock myTb = new System.Windows.Controls.TextBlock();
            myTb.Text = "Hello WORLDS";
            myTb.Inlines.Add(" this was added using Inlines! ");
            myTb.Inlines.Add(new Run(" Run text that i added in code behind")
            {
                Foreground = Brushes.Red,
                TextDecorations = TextDecorations.Underline
            });
            myTb.TextWrapping = TextWrapping.Wrap;
            myTb.Foreground = Brushes.BlueViolet;


            StackPanel mainPanel = new StackPanel();
            mainPanel.Children.Add(backBtn);
            mainPanel.Children.Add(myTb);

            this.Content = mainPanel;
        }
    }
}
