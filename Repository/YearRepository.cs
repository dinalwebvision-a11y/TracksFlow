using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
        public class YearRepository : IYearRepository
    {
            private readonly string _conn;

            public YearRepository(IConfiguration configuration)
            {
                _conn = configuration.GetConnectionString("CRMDatabase");
            }

            public List<Year> GetAll()
            {
                List<Year> list = new List<Year>();

                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM tblYear WHERE IsDeleted = 0", con);
                    con.Open();

                    SqlDataReader dr = cmd.ExecuteReader();
                    while (dr.Read())
                    {
                        list.Add(new Year
                        {
                            YearID = Convert.ToInt32(dr["YearID"]),
                            YearNo = Convert.ToInt32(dr["YearNo"]),
                            IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                        });
                    }
                }
                return list;
            }

            public void Save(Year y)
            {
                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd;

                    if (y.YearID == 0)
                    {
                        cmd = new SqlCommand("INSERT INTO tblYear (YearNo, IsDeleted) VALUES (@YearNo, 0)", con);
                    }
                    else
                    {
                        cmd = new SqlCommand("UPDATE tblYear SET YearNo=@YearNo WHERE YearID=@YearID", con);
                        cmd.Parameters.AddWithValue("@YearID", y.YearID);
                    }

                    cmd.Parameters.AddWithValue("@YearNo", y.YearNo);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }

            public Year GetById(int id)
            {
                Year y = new Year();

                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("SELECT * FROM tblYear WHERE YearID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        y.YearID = Convert.ToInt32(dr["YearID"]);
                        y.YearNo = Convert.ToInt32(dr["YearNo"]);
                    }
                }
                return y;
            }

            public void Delete(int id)
            {
                using (SqlConnection con = new SqlConnection(_conn))
                {
                    SqlCommand cmd = new SqlCommand("UPDATE tblYear SET IsDeleted = 1 WHERE YearID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }
            }
        }

    }
