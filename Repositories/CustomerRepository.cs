using BankApplication.WEB.Models;
using System.Data;
using System.Data.SqlClient;

namespace BankApplication.WEB.Repositories
{
    public class CustomerRepository
    {
        public void AddCustomer(Customer c)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("sp_AddCustomer", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@FirstName", c.FirstName);
            cmd.Parameters.AddWithValue("@LastName", c.LastName);
            cmd.Parameters.AddWithValue("@IdentityNumber", c.IdentityNumber);
            cmd.Parameters.AddWithValue("@Phone", (object?)c.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)c.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BranchID", c.BranchID);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<Customer> List()
        {
            var list = new List<Customer>();
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("SELECT * FROM Customer", con);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new Customer
                {
                    CustomerID = (int)r["CustomerID"],
                    FirstName = (string)r["FirstName"],
                    LastName = (string)r["LastName"],
                    IdentityNumber = (string)r["IdentityNumber"],
                    Phone = r["Phone"] as string,
                    Email = r["Email"] as string,
                    BranchID = (int)r["BranchID"]
                });
            }
            return list;
        }

        public Customer? Get(int id)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("SELECT * FROM Customer WHERE CustomerID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new Customer
            {
                CustomerID = (int)r["CustomerID"],
                FirstName = (string)r["FirstName"],
                LastName = (string)r["LastName"],
                IdentityNumber = (string)r["IdentityNumber"],
                Phone = r["Phone"] as string,
                Email = r["Email"] as string,
                BranchID = (int)r["BranchID"]
            };
        }

        public void UpdateCustomer(Customer c)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("sp_UpdateCustomer", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@CustomerID", c.CustomerID);
            cmd.Parameters.AddWithValue("@FirstName", c.FirstName);
            cmd.Parameters.AddWithValue("@LastName", c.LastName);
            cmd.Parameters.AddWithValue("@Phone", (object?)c.Phone ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Email", (object?)c.Email ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@BranchID", c.BranchID);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
