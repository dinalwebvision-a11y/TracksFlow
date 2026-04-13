using Microsoft.Data.SqlClient;
using WEBIXAProduct.Models;
using WEBIXAProduct.Repository.IRepository;

namespace WEBIXAProduct.Repository
{
    public class CouponRepository : ICouponRepository
    {
        private readonly string _con;

        public CouponRepository(IConfiguration config)
        {
            _con = config.GetConnectionString("CRMDatabase");
        }

        // GET ALL
        public List<Coupon> GetAll()
        {
            List<Coupon> list = new List<Coupon>();

            using (SqlConnection con = new SqlConnection(_con))
            {
                UpdateExpiredCoupons();

                SqlCommand cmd = new SqlCommand("SELECT * FROM tblCoupon WHERE IsDeleted = 0", con);
                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                while (dr.Read())
                {
                    list.Add(new Coupon
                    {
                        CouponID = Convert.ToInt32(dr["CouponID"]),
                        CouponName = dr["CouponName"].ToString(),
                        Discount = Convert.ToDecimal(dr["Discount"]),
                        CreateDate = Convert.ToDateTime(dr["CreateDate"]),
                        ExpiredDate = Convert.ToDateTime(dr["ExpiredDate"]),
                        IsExpired = Convert.ToBoolean(dr["IsExpired"]),
                        IsDeleted = Convert.ToBoolean(dr["IsDeleted"])
                    });
                }
            }
            return list;
        }

        // INSERT / UPDATE
        public void Save(Coupon c)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd;

                if (c.CouponID == 0)
                {
                    cmd = new SqlCommand(@"INSERT INTO tblCoupon 
                (CouponName, Discount, CreateDate, ExpiredDate, IsDeleted)
                VALUES (@CouponName, @Discount, GETDATE(), @ExpiredDate, 0)", con);
                }
                else
                {
                    cmd = new SqlCommand(@"UPDATE tblCoupon SET 
                CouponName=@CouponName,
                Discount=@Discount,
                ExpiredDate=@ExpiredDate
                WHERE CouponID=@CouponID", con);

                    cmd.Parameters.AddWithValue("@CouponID", c.CouponID);
                }

                cmd.Parameters.AddWithValue("@CouponName", c.CouponName);
                cmd.Parameters.AddWithValue("@Discount", c.Discount);
                cmd.Parameters.AddWithValue("@ExpiredDate", c.ExpiredDate);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // GET BY ID
        public Coupon GetById(int id)
        {
            Coupon c = new Coupon();

            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("SELECT * FROM tblCoupon WHERE CouponID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    c.CouponID = Convert.ToInt32(dr["CouponID"]);
                    c.CouponName = dr["CouponName"].ToString();
                    c.Discount = Convert.ToDecimal(dr["Discount"]);
                    c.CreateDate = Convert.ToDateTime(dr["CreateDate"]);
                    c.ExpiredDate = Convert.ToDateTime(dr["ExpiredDate"]);
                    c.IsExpired = Convert.ToBoolean(dr["IsExpired"]);
                }
            }
            return c;
        }

        public void UpdateExpiredCoupons()
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                string query = @"UPDATE tblCoupon
                         SET IsExpired = 1
                         WHERE ExpiredDate < GETDATE()
                         AND IsExpired = 0";

                SqlCommand cmd = new SqlCommand(query, con);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }
        // DELETE (Soft Delete)
        public void Delete(int id)
        {
            using (SqlConnection con = new SqlConnection(_con))
            {
                SqlCommand cmd = new SqlCommand("UPDATE tblCoupon SET IsDeleted=1 WHERE CouponID=@id", con);
                cmd.Parameters.AddWithValue("@id", id);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

    }
}
