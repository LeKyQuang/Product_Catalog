using System.Data;
using Microsoft.Data.SqlClient;
using ProductCatalog.Core.Models;

namespace ProductCatalog.Data
{
    public class ProductRepository
    {
        private readonly SqlProvider _provider = new SqlProvider();

        public DataTable GetAll()
        {
            return _provider.Select("sp_GetAllProducts", CommandType.StoredProcedure);
        }

        public int Insert(Product product)
        {
            return _provider.ExecuteNonQuery("sp_InsertProduct", CommandType.StoredProcedure,
                new SqlParameter("@Id", product.ID),
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Quantity", product.Quantity),
                new SqlParameter("@UnitPrice", product.UnitPrice),
                new SqlParameter("@Unit", product.Unit));
        }

        public int Update(Product product)
        {
            return _provider.ExecuteNonQuery("sp_UpdateProduct", CommandType.StoredProcedure,
                new SqlParameter("@Id", product.ID),
                new SqlParameter("@Name", product.Name),
                new SqlParameter("@Quantity", product.Quantity),
                new SqlParameter("@UnitPrice", product.UnitPrice),
                new SqlParameter("@Unit", product.Unit));
        }

        public int Delete(string id)
        {
            return _provider.ExecuteNonQuery("sp_DeleteProduct", CommandType.StoredProcedure,
                new SqlParameter("@Id", id));
        }

        public DataTable SearchByName(string keyword)
        {
            return _provider.Select("sp_SearchProductByName", CommandType.StoredProcedure,
                new SqlParameter("@Name", keyword));
        }

        public bool CheckExists(string id)
        {
            DataTable dt = _provider.Select("sp_CheckProductExists", CommandType.StoredProcedure,
                new SqlParameter("@Id", id));
            return dt.Rows.Count > 0;
        }
    }
}