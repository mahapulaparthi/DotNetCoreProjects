using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BosApi.DataLayer.Model;
using Microsoft.Data.SqlClient;

namespace BosApi.DataLayer.Repositories
{
    public class AccountRepositoryADONet : IAccountRepositoryImpl
    {
        public bool StoreIntoRepository(AccountModel account)
        {
            bool isStored = false;
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=BankDB;Integrated Security=True;";
            conn.Open();
            string sqlInsert = $"INSERT INTO Accounts VALUES({account.AccountNo},'{account.IsActive}','{account.ActivatedDate}',{account.Balance},'{account.PinNumber}','{account.ClosedDate}')";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlInsert;
            cmd.Connection = conn;
            try
            {
                cmd.ExecuteNonQuery();
                isStored = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isStored;
        }
        public AccountModel GetAccountFromRepository(int accountNo)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=BankDB;Integrated Security=True;";
            conn.Open();
            string sqlSelect = $"SELECT * FROM Accounts WHERE AccountNo={accountNo}";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlSelect;
            cmd.Connection = conn;
            AccountModel account = new AccountModel();
            try
            {
                SqlDataReader reader = cmd.ExecuteReader();
                reader.Read();
                account.AccountNo = (int)reader[0];
                account.IsActive = (bool)reader[1];
                account.ActivatedDate = Convert.ToDateTime(reader[2]);
                account.Balance = (double)reader[3];
                account.PinNumber = reader[4].ToString();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return account;
        }
        public void UpdateBalanceInRepository(int accountNo, double amount)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=BOSDB;Integrated Security=True;";
            conn.Open();
            string sqlUpdate = $"UPDATE Accounts SET Balance = {amount} WHERE AccountNo ={accountNo}";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlUpdate;
            cmd.Connection = conn;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public void UpdateActiveStatusInRepository(int accountNo, bool isActive, DateTime closedDate)
        {
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=BOSDB;Integrated Security=True;";
            conn.Open();
            string sqlUpdate = $"UPDATE Accounts SET IsActive = '{isActive}',ClosedDate='{closedDate}' WHERE AccountNo ={accountNo}";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlUpdate;
            cmd.Connection = conn;
            try
            {
                cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }
        public bool StoreIntoTransactionLog(TransferModel account)
        {
            bool isStored = false;
            SqlConnection conn = new SqlConnection();
            conn.ConnectionString = "Data Source=(localdb)\\mssqllocaldb;Initial Catalog=BankDB;Integrated Security=True;";
            conn.Open();
            string sqlInsert = $"INSERT INTO TransferLog VALUES({account.FromAccount},{account.ToAccount},{account.Amount},'{account.TransferMode}','{account.TransferDate}')";
            SqlCommand cmd = new SqlCommand();
            cmd.CommandText = sqlInsert;
            cmd.Connection = conn;
            try
            {
                cmd.ExecuteNonQuery();
                isStored = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            return isStored;
        }
        public List<TransferModel> GetTransactionsFromLog(int accountNo)
        {
            throw new NotImplementedException();
        }
    }
}

