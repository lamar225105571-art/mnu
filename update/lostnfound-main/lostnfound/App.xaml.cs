using System.Configuration;
using System.Data;
using System.Windows;

namespace lostnfound
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {

      public static  LinkedList Phones = new LinkedList();
        public static LinkedList Bags = new LinkedList();
        public static LinkedList Wallets = new LinkedList();
        public static LinkedList Keys = new LinkedList();
        public static LinkedList Other = new LinkedList();
    }

}
