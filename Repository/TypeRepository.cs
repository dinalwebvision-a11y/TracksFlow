using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class TypeRepository : ITypeRepository
    {
        private readonly string _con;

        public TypeRepository(IConfiguration configuration)
        {
            _con = configuration.GetConnectionString("CRMDatabase");
        }

        public List<TypeModel> GetAll(int customerId)
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"SELECT * FROM tblType WHERE CustomerID = @CustomerID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new TypeModel
                    {
                        TypeID = Convert.ToInt32(dr["TypeID"]),
                        TypeName = dr["TypeName"].ToString(),
                        TypeMode = dr["TypeMode"].ToString()
                    });
                }
            }

            return list;
        }

        public TypeModel GetById(int id)
        {
            TypeModel model = new TypeModel();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblType WHERE TypeID=@TypeID", con);
                cmd.Parameters.AddWithValue("@TypeID", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    model.TypeID = Convert.ToInt32(dr["TypeID"]);
                    model.TypeName = dr["TypeName"].ToString();
                    model.TypeMode = dr["TypeMode"].ToString();
                }
            }
            return model;
        }

        public bool Insert(TypeModel model, int customerId)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                con.Open();

                // ✅ Check duplicate (same customer + same mode + same name)
                string checkQuery = @"SELECT COUNT(*) FROM tblType
                              WHERE CustomerID = @CustomerID
                              AND TypeMode = @TypeMode
                              AND TypeName = @TypeName";

                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@CustomerID", customerId);
                checkCmd.Parameters.AddWithValue("@TypeMode", model.TypeMode);
                checkCmd.Parameters.AddWithValue("@TypeName", model.TypeName.Trim());

                int count = (int)checkCmd.ExecuteScalar();

                if (count > 0)
                {
                    // ❌ Duplicate found
                    return false;
                }

                // ✅ Insert
                string query = @"INSERT INTO tblType (TypeName, TypeMode, CustomerID)
                         VALUES (@TypeName, @TypeMode, @CustomerID)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TypeName", model.TypeName.Trim());
                cmd.Parameters.AddWithValue("@TypeMode", model.TypeMode);
                cmd.Parameters.AddWithValue("@CustomerID", customerId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public void Update(TypeModel model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblType 
                             SET TypeName=@TypeName, TypeMode=@TypeMode
                             WHERE TypeID=@TypeID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TypeID", model.TypeID);
                cmd.Parameters.AddWithValue("@TypeName", model.TypeName);
                cmd.Parameters.AddWithValue("@TypeMode", model.TypeMode);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public string Delete(int id)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(_con))
                {
                    SqlCommand cmd = new SqlCommand("DELETE FROM tblType WHERE TypeID=@TypeID", con);
                    cmd.Parameters.AddWithValue("@TypeID", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                return "Deleted";
            }
            catch (SqlException ex)
            {
                if (ex.Number == 547) // FK constraint error
                {
                    return "Already used in Income or Expense. Cannot delete.";
                }
                else
                {
                    throw;
                }
            }
        }


    }

}
