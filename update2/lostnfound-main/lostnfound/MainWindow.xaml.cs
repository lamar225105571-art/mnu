using System.Windows;
using System.Windows.Shapes;

namespace lostnfound
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            AddItemWindow w = new AddItemWindow();
            w.Owner = this;
            w.ShowDialog();
        }

        private void btnAll_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void btnPhones_Click(object sender, RoutedEventArgs e)
        {
            App.Phones.DisplayItem();
        }

        private void btnBags_Click(object sender, RoutedEventArgs e)
        {
            App.Bags.DisplayItem();
        }

        private void btnWallets_Click(object sender, RoutedEventArgs e)
        {
            App.Wallets.DisplayItem();
        }

        private void btnKeys_Click(object sender, RoutedEventArgs e)
        {
            App.Keys.DisplayItem();
        }

        private void btnOthers_Click(object sender, RoutedEventArgs e)
        {
            App.Other.DisplayItem();
        }
    }
}