using System.Data;
using Microsoft.Data.SqlClient;
using ProductCatalog.Core.Models;

namespace ProductCatalog.Data
{
    public class ProductRepository
    {
        private readonly SqlProvider _provider = new SqlProvider();

        // 1. Lấy tất cả sản phẩm (Dùng AS để map đúng tên Binding trên DataGrid)
        public DataTable GetAll()
        {
            string query = "SELECT * FROM Products";
            return _provider.Select(query);
        }

        // 2. Thêm sản phẩm mới
        public int Insert(Product product)
        {
            string query = "INSERT INTO Products (ID, Name, Quantity, UnitPrice, Unit) " +
                           "VALUES (@ID, @Name, @Quantity, @UnitPrice, @Unit)";
            return _provider.ExecuteNonQuery(query,
                new SqlParameter("@ID", product.ID),
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Quantity", product.Quantity),
                new SqlParameter("@UnitPrice", product.UnitPrice),
                new SqlParameter("@Unit", product.Unit));
        }

        // 3. Cập nhật thông tin sản phẩm theo ProductID
        public int Update(Product product)
        {
            string query = "UPDATE Products SET Name = @Name, Quantity = @Quantity, " +
                           "UnitPrice = @UnitPrice, Unit = @Unit WHERE ID = @ID";
            return _provider.ExecuteNonQuery(query,
                new SqlParameter("@ID", product.ID),
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Quantity", product.Quantity),
                new SqlParameter("@UnitPrice", product.UnitPrice),
                new SqlParameter("@Unit", product.Unit));
        }

        // 4. Xóa sản phẩm theo ProductID
        public int Delete(string id)
        {
            string query = "DELETE FROM Products WHERE ID = @ID";
            return _provider.ExecuteNonQuery(query, new SqlParameter("@ID", id));
        }

        // 5. Tìm kiếm sản phẩm theo tên
        public DataTable SearchByName(string keyword)
        {
            string query = "SELECT ID, Name, Quantity, UnitPrice, Unit " +
                           "FROM Products WHERE Name LIKE '%' + @Keyword + '%'";
            return _provider.Select(query, new SqlParameter("@Keyword", keyword));
        }
    }
}