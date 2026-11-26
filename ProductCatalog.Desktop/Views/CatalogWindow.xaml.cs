using ProductCatalog.Core.Models;
using ProductCatalog.Data;
using System.Data;
using System.Security.Cryptography.X509Certificates;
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

namespace ProductCatalog.Desktop.Views
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class CatalogWindow : Window
    {
        private readonly ProductRepository _productRepo = new ProductRepository();
        public CatalogWindow()
        {
            InitializeComponent();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            LoadData();
        }
        private void LoadData()
        {
            try
            {
                dgProducts.ItemsSource = _productRepo.GetAll().DefaultView;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private Product createProductInfo()
        {
            Product productInfo = new Product();
            productInfo.ID = tb_ID.Text;
            productInfo.Name = tb_Name.Text;
            productInfo.Quantity = int.Parse(tb_Quantity.Text);
            productInfo.UnitPrice = int.Parse(tb_UnitPrice.Text);
            productInfo.Unit = cb_Unit.Text;

            return productInfo;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if(string.IsNullOrWhiteSpace(tb_ID.Text) || string.IsNullOrWhiteSpace(tb_Name.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin sản phẩm", "Lỗi nhập liệu", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            try
            {
                Product productInfo = createProductInfo();

                _productRepo.Insert(productInfo);
                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi tải dữ liệu: {ex.Message}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void dgProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(dgProducts.SelectedItem is DataRowView row)
            {
                tb_ID.Text = row["ID"].ToString();
                tb_Name.Text = row["Name"].ToString();
                tb_Quantity.Text = row["Quantity"].ToString();
                tb_UnitPrice.Text = row["UnitPrice"].ToString();
                cb_Unit.Text = row["Unit"].ToString();
            }
        }
        private void btnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_ID.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa");
                return;
            }

            var warning = MessageBox.Show($"Bạn có chắc chắn muốn xóa sản phẩm [{tb_Name.Text.Trim()}]này không ?", "Cảnh báo", MessageBoxButton.OKCancel, MessageBoxImage.Asterisk);
            if(warning != MessageBoxResult.OK)
            {
                return;
            }

            try
            {
                int res = _productRepo.Delete(tb_ID.Text);
                if(res > 0)
                {
                    LoadData();
                    MessageBox.Show("Xóa thành công", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm cần xóa", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Lỗi xóa dữ liệu: {ex.Message}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
            }

        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                Product newProduct = createProductInfo();
                int res = _productRepo.Update(newProduct);
                if(res > 0)
                {
                    LoadData();
                    MessageBox.Show("Cập nhật thành công", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sản phẩm", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Lỗi cập nhật dữ liệu: {ex.Message}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnSearch_Click(object sender, RoutedEventArgs e)
        {
            try 
            { 
                string keyWord = tb_Search.Text;
                dgProducts.ItemsSource = _productRepo.SearchByName(keyWord).DefaultView;          
            }
            catch(Exception ex)
            {
                MessageBox.Show($"Không tìm thấy dữ liệu: {ex.Message}", "Thông báo", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            
        }

    }
}