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

namespace ProductCatalog.Desktop.Views
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        

        private void btnCancel_Click(object sender, RoutedEventArgs e)
        {
           MessageBoxResult res = MessageBox.Show("Bạn chắc chắn muốn thoát chương trình ?", 
                                  "Xác nhận thoát",
                                  MessageBoxButton.OKCancel,
                                  MessageBoxImage.Question);

            if(res == MessageBoxResult.OK)
            {
                Application.Current.Shutdown();
            }
        }

        private void btnOk_Click(object sender, RoutedEventArgs e)
        {
            if(txtBox_Username.Text == "Admin" && txtBox_Password.Password == "123")
            {
                MessageBox.Show("Đăng nhập thành công !",
                                "Thông báo đăng nhập",
                                MessageBoxButton.OK);

                var catalog = new CatalogWindow();
                catalog.Show();

                this.Close();
            }
            else
            {
                MessageBoxResult res = MessageBox.Show("Sai thông tin đăng nhập !",
                                                       "Lỗi đăng nhập",
                                                       MessageBoxButton.RetryCancel,
                                                       MessageBoxImage.Error);

                if(res == MessageBoxResult.Retry)
                {
                    txtBox_Password.Clear();
                    txtBox_Password.Focus();
                }
                else
                {
                    Application.Current.Shutdown();
                }
            }
        }
    }
}
