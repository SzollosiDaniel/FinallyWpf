using System.Runtime.CompilerServices;
using System.Security.Cryptography;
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

namespace FinallyWpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            OpenAquariums.Click += OpenAquarium_Click;
            OpenCages.Click += OpenCages_Click;
        }

        public void OpenAquarium_Click(object sender, EventArgs args)
        {
            Aquarium aquarium = new Aquarium();
            this.Hide();
            aquarium.Show();
            aquarium.Closing += (s, e) => { this.Show(); };
        }
        public void OpenCages_Click(object sender, EventArgs args)
        {
            Cages cages = new Cages();
            this.Hide();
            cages.Show();
            cages.Closing += (s, e) => { this.Show(); };
        }
    }
}