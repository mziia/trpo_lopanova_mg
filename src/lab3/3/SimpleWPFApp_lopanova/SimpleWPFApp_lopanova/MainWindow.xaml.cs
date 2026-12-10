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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace SimpleWPFApp_lopanova
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private delegate void ProgressBarDelegate_lopanova(System.Windows.DependencyProperty dp, Object value);
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CheckBox_Checked(object sender, RoutedEventArgs e)
        {

        }

  

        private void button1_lopanova_Click(object sender, RoutedEventArgs e)
        {
            double progress = 0;
            ProgressBarDelegate_lopanova updatePbDelegate =
                new ProgressBarDelegate_lopanova(progressBar1_lopanova.SetValue);
            do
            {
                progress++;
                Dispatcher.Invoke(updatePbDelegate,
                    System.Windows.Threading.DispatcherPriority.Background,
                    new object[] { ProgressBar.ValueProperty, progress });
                progressBar1_lopanova.Value = progress;
            }
            while (progressBar1_lopanova.Value != progressBar1_lopanova.Maximum);
            checkBox1_lopanova.IsEnabled = true;
        }
    }
}
