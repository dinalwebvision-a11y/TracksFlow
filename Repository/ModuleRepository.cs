using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class ModuleRepository : IModuleRepository
    {
        private readonly string _connection;

        public ModuleRepository(IConfiguration configuration)
        {
            _connection = configuration.GetConnectionString("CRMDatabase");
        }

        // GET ALL
        public List<Module> GetAll()
        {
            List<Module> list = new List<Module>();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = "SELECT * FROM tblModule WHERE IsDeleted = 0";

                SqlCommand cmd = new SqlCommand(query, con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Module
                    {
                        ModuleID = Convert.ToInt32(dr["ModuleID"]),
                        ModuleName = dr["ModuleName"].ToString(),
                        Price = Convert.ToDecimal(dr["Price"]),
                        IsDisplay = Convert.ToBoolean(dr["IsDisplay"]),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                    });
                }
            }

            return list;
        }

        // INSERT / UPDATE
        public void Save(Module m)
        {
            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query;

                if (m.ModuleID == 0)
                {
                    query = @"INSERT INTO tblModule 
                          (ModuleName, Price, IsDisplay, IsDeleted) 
                          VALUES (@ModuleName, @Price, 1, 0)";
                }
                else
                {
                    query = @"UPDATE tblModule 
                          SET ModuleName=@ModuleName,
                              Price=@Price
                            WHERE ModuleID=@ModuleID";
                }

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@ModuleID", m.ModuleID);
                cmd.Parameters.AddWithValue("@ModuleName", m.ModuleName);
                cmd.Parameters.AddWithValue("@Price", m.Price);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // GET BY ID
        public Module GetById(int id)
        {
            Module m = new Module();

            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = "SELECT * FROM tblModule WHERE ModuleID=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    m.ModuleID = Convert.ToInt32(dr["ModuleID"]);
                    m.ModuleName = dr["ModuleName"].ToString();
                    m.Price = Convert.ToDecimal(dr["Price"]);
                }
            }

            return m;
        }

        // SOFT DELETE
        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_connection))
            {
                string query = "UPDATE tblModule SET IsDeleted = 1 WHERE ModuleID=@id";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    }

}
