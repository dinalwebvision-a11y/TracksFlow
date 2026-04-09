using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class ProductRepository : IProductRepository
    {
        
            private readonly string _con;

            public ProductRepository(IConfiguration configuration)
            {
                _con = configuration.GetConnectionString("CRMDatabase");
            }

            // GET ALL (Customer wise)
            public List<Product> GetAll(int customerId)
            {
                List<Product> list = new List<Product>();

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"SELECT * FROM tblProduct 
                             WHERE CustomerID=@CustomerID AND IsDeleted=0 
                             ORDER BY ProductID DESC";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@CustomerID", customerId);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    while (dr.Read())
                    {
                        list.Add(new Product
                        {
                            ProductID = Convert.ToInt32(dr["ProductID"]),
                            ProductName = dr["ProductName"].ToString(),
                            LogDate = Convert.ToDateTime(dr["LogDate"]),
                            CustomerID = Convert.ToInt32(dr["CustomerID"])
                        });
                    }
                }
                return list;
            }

            // INSERT
            public void Add(Product p)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"INSERT INTO tblProduct (ProductName, CustomerID, LogDate)
                             VALUES (@ProductName, @CustomerID, GETDATE())";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProductName", p.ProductName);
                    cmd.Parameters.AddWithValue("@CustomerID", p.CustomerID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // UPDATE
            public void Update(Product p)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"UPDATE tblProduct 
                             SET ProductName=@ProductName 
                             WHERE ProductID=@ProductID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProductName", p.ProductName);
                    cmd.Parameters.AddWithValue("@ProductID", p.ProductID);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // SOFT DELETE
            public void Delete(int id)
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = @"UPDATE tblProduct 
                             SET IsDeleted = 1 
                             WHERE ProductID=@ProductID";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProductID", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            // GET BY ID
            public Product GetById(int id)
            {
                Product p = new Product();

                using (SqlConnection con = new SqlConnection(_con))
                {
                    string query = "SELECT * FROM tblProduct WHERE ProductID=@ProductID";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@ProductID", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        p.ProductID = Convert.ToInt32(dr["ProductID"]);
                        p.ProductName = dr["ProductName"].ToString();
                        p.CustomerID = Convert.ToInt32(dr["CustomerID"]);
                    }
                }
                return p;
            }
        }

    }

