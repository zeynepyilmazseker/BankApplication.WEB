using BankApplication.WEB.Models;
using System.Data;
using System.Data.SqlClient;

namespace BankApplication.WEB.Repositories
{
    public class BankAccountRepository
    {

        public void OpenAccount(BankAccount a)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("sp_OpenAccount", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@CustomerID", a.CustomerID);
            cmd.Parameters.AddWithValue("@AccountNumber", a.AccountNumber);
            cmd.Parameters.AddWithValue("@IBAN", a.IBAN);
            cmd.Parameters.AddWithValue("@AccountType", a.AccountType);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public IEnumerable<BankAccount> List()
        {
            var list = new List<BankAccount>();
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("SELECT * FROM BankAccount", con);
            con.Open();
            using var r = cmd.ExecuteReader();
            while (r.Read())
            {
                list.Add(new BankAccount
                {
                    AccountID = (int)r["AccountID"],
                    CustomerID = (int)r["CustomerID"],
                    AccountNumber = (string)r["AccountNumber"],
                    IBAN = (string)r["IBAN"],
                    Balance = (decimal)r["Balance"],
                    AccountType = (string)r["AccountType"],
                    CreatedDate = (DateTime)r["CreatedDate"]
                });
            }
            return list;
        }

        public BankAccount? Get(int id)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("SELECT * FROM BankAccount WHERE AccountID=@id", con);
            cmd.Parameters.AddWithValue("@id", id);
            con.Open();
            using var r = cmd.ExecuteReader();
            if (!r.Read()) return null;
            return new BankAccount
            {
                AccountID = (int)r["AccountID"],
                CustomerID = (int)r["CustomerID"],
                AccountNumber = (string)r["AccountNumber"],
                IBAN = (string)r["IBAN"],
                Balance = (decimal)r["Balance"],
                AccountType = (string)r["AccountType"],
                CreatedDate = (DateTime)r["CreatedDate"]
            };
        }

        public void UpdateBalance(int AccountID, decimal amount)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("sp_UpdateBalance", con) 
            { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@AccountID", AccountID);
            cmd.Parameters.AddWithValue("@Amount", amount);
            con.Open();
            cmd.ExecuteNonQuery();
        }

        public void CloseAccount(int accountId)
        {
            using var con = new SqlConnection(DbConfig.ConnStr);
            using var cmd = new SqlCommand("sp_CloseAccount", con) { CommandType = CommandType.StoredProcedure };
            cmd.Parameters.AddWithValue("@AccountID", accountId);
            con.Open();
            cmd.ExecuteNonQuery();
        }
    }
}
