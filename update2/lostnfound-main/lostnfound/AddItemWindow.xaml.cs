using Microsoft.Win32;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;

namespace lostnfound
{
    public partial class AddItemWindow : Window
    {
        string photoPath = "";

        public AddItemWindow()
        {
            InitializeComponent();
        }

        void btnChoose_Click(object sender, RoutedEventArgs e)
        {
            OpenFileDialog dlg = new OpenFileDialog();
            dlg.Filter = "Images|*.jpg;*.jpeg;*.png";

            if (dlg.ShowDialog() == true)
            {
                photoPath = dlg.FileName;
                imgPhoto.Source = new BitmapImage(new Uri(photoPath));
                txtNoPhoto.Visibility = Visibility.Collapsed;
            }
        }

        void btnCancel_Click(object sender, RoutedEventArgs e)
        {

            int id = int.Parse(txtId.Text);

            if (cmbCategory.Text == "Phones")
            {
                App.Phones.Remove(id);
            }
            else if (cmbCategory.Text == "Bags")
            {
                App.Bags.Remove(id);
            }
            else if (cmbCategory.Text == "Wallets")
            {
                App.Wallets.Remove(id);
            }
            else if (cmbCategory.Text == "Keys")
            {
                App.Keys.Remove(id);
            }
            else if (cmbCategory.Text == "Other")
            {
                App.Other.Remove(id);
            }
            Close();
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            string type;
            
            if (rbLost.IsChecked == true)
            {
                type = "Lost";
            }
            else
            {
                type = "Found";
            }


            if(txtName.Text== ""|| cmbCategory.SelectedIndex==-1|| txtColor.Text==""||
                txtLocation.Text=="" || txtDescription.Text == "" || txtId.Text=="" || !int.TryParse(txtId.Text.Trim(), out int id)) 
            { MessageBox.Show("please enter the info."); 
             MessageBox.Show("incorrect id");
            }


           
               
              
            

            Item newItem = new Item(
                int.Parse(txtId.Text),
                txtDescription.Text,
                txtName.Text,
                txtLocation.Text,
                type,
                cmbCategory.Text,
                txtColor.Text
            );
            newItem.PhotoPath = photoPath;

            switch (cmbCategory.Text)
            {
                case "Phones": App.Phones.AddLast(newItem); break;
                case "Bags": App.Bags.AddLast(newItem); break;
                case "Wallets": App.Wallets.AddLast(newItem); break;
                case "Keys": App.Keys.AddLast(newItem); break;
                case "Other": App.Other.AddLast(newItem); break;
            }

            MessageBox.Show("insert successfully");

        }

        private void txtName_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void txtDescription_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void txtLocation_TextChanged(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {

        }

        private void rbLost_Checked(object sender, RoutedEventArgs e)
        {

        }

        private void txtColor_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}