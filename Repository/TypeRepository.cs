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

        public List<TypeModel> GetAll()
        {
            List<TypeModel> list = new List<TypeModel>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblType", con);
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

        public void Insert(TypeModel model)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"INSERT INTO tblType (TypeName, TypeMode)
                             VALUES (@TypeName, @TypeMode)";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@TypeName", model.TypeName);
                cmd.Parameters.AddWithValue("@TypeMode", model.TypeMode);

                con.Open();
                cmd.ExecuteNonQuery();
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

        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM tblType WHERE TypeID=@TypeID", con);
                cmd.Parameters.AddWithValue("@TypeID", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
    
    }

}
