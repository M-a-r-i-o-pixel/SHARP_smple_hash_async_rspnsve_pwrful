using Microsoft.Win32;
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

namespace SHARP_smple_hash_async_rspnsve_pwrful
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        SimpleHash simpleHash;
        
        public MainWindow()
        {
            simpleHash = new SimpleHash();
            simpleHash.hashIdx = 0;
            InitializeComponent();
        }

        private void InputSelectButton_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dialog = new OpenFileDialog();
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                InputFilePath.Text = dialog.FileName;
            }
        }

        private void OutputSelectButton_Click(object sender, RoutedEventArgs e)
        {

            OpenFileDialog dialog = new OpenFileDialog();
            bool? result = dialog.ShowDialog();
            if (result == true)
            {
                OutputFilePath.Text = dialog.FileName;
            }
        }

        private async void HashButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                string inputPath = InputFilePath.Text;
                string outputPath = OutputFilePath.Text;
                await simpleHash.HashFileAsync(inputPath, outputPath);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        private void Alg0_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 0;
        }

        private void Alg1_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 1;
        }

        private void Alg2_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 2;
        }

        private void Alg3_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 3;
        }

        private void Alg4_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 4;
        }

        private void Alg5_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 5;
        }

        private void Alg6_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 6;
        }

        private void Alg7_Checked(object sender, RoutedEventArgs e)
        {
            simpleHash.hashIdx = 7;
        }
    }
}