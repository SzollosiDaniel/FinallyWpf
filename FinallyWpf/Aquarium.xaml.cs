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

namespace FinallyWpf
{
    /// <summary>
    /// Interaction logic for Aquarium.xaml
    /// </summary>
    public partial class Aquarium : Window
    {
        public Aquarium()
        {
            
            InitializeComponent();
            Loading();
        }
        public async void Loading()
        {
            textBlock.Visibility = Visibility.Visible;
            for (int i = 0; i < 3; i++)
            {
                textBlock.Text = "Loading...";
                await Task.Delay(500);
                textBlock.Text = "Loading..";
                await Task.Delay(500);
            }
            textBlock.Text = "Aquarium";
            textBlock.Visibility = Visibility.Collapsed;
        }
    }
}
