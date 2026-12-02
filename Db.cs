using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;

namespace EmployeeManagementSystem
{
    /// <summary>
    /// Data access layer (ADO.NET). Every query uses SqlParameter objects,
    /// so user input is never concatenated into SQL (prevents SQL injection).
    /// </summary>
    public static class Db
    {
        private static string ConnectionString
        {
            get { return ConfigurationManager.ConnectionStrings["EmployeeDb"].ConnectionString; }
        }

        // ---------- Database set-up (runs once when the application starts) ----------
        public static void Initialise()
        {
            // 1. Create the database in SQL Server LocalDB if it does not exist yet
            string master = ConfigurationManager.ConnectionStrings["MasterDb"].ConnectionString;
            using (SqlConnection con = new SqlConnection(master))
            using (SqlCommand cmd = new SqlCommand("IF DB_ID('EmployeeDB') IS NULL CREATE DATABASE EmployeeDB;", con))
            {
                con.Open();
                cmd.ExecuteNonQuery();
            }

            // 2. Create the tables
            Execute(@"
IF OBJECT_ID('dbo.Admins') IS NULL
    CREATE TABLE dbo.Admins (
        AdminID      INT IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(50)  NOT NULL UNIQUE,
        PasswordHash NVARCHAR(200) NOT NULL);
IF OBJECT_ID('dbo.Employees') IS NULL
    CREATE TABLE dbo.Employees (
        EmployeeID INT PRIMARY KEY,
        FirstName  NVARCHAR(50)  NOT NULL,
        LastName   NVARCHAR(50)  NOT NULL,
        Department NVARCHAR(20)  NOT NULL,
        JobTitle   NVARCHAR(100) NOT NULL,
        Email      NVARCHAR(100) NOT NULL,
        Salary     DECIMAL(10,2) NOT NULL);");

            // 3. Add the admin account (login details are stored in the database)
            if (Count("SELECT COUNT(*) FROM dbo.Admins") == 0)
            {
                Execute("INSERT INTO dbo.Admins (Username, PasswordHash) VALUES (@u, @p);",
                    new SqlParameter("@u", "admin"),
                    new SqlParameter("@p", HashPassword("Admin123!")));
            }

            // 4. Add sample employees for the three departments
            if (Count("SELECT COUNT(*) FROM dbo.Employees") == 0)
            {
                AddEmployee(1001, "Emma", "Clarke", "IT", "Software Developer", "emma.clarke@example.com", 42000m);
                AddEmployee(1002, "James", "Patel", "IT", "Network Administrator", "james.patel@example.com", 38500m);
                AddEmployee(1003, "Sophie", "Turner", "HR", "HR Manager", "sophie.turner@example.com", 45000m);
                AddEmployee(1004, "Daniel", "Hughes", "HR", "Recruitment Officer", "daniel.hughes@example.com", 31000m);
                AddEmployee(1005, "Olivia", "Bennett", "Finance", "Financial Analyst", "olivia.bennett@example.com", 40000m);
                AddEmployee(1006, "Liam", "Walker", "Finance", "Accounts Assistant", "liam.walker@example.com", 27500m);
            }
        }

        // ---------- Admin login ----------
        public static bool CheckAdmin(string username, string password)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT PasswordHash FROM dbo.Admins WHERE Username = @u;", con))
            {
                cmd.Parameters.AddWithValue("@u", username);
                con.Open();
                object stored = cmd.ExecuteScalar();
                return stored != null && VerifyPassword(password, stored.ToString());
            }
        }

        // ---------- Employees ----------
        public static DataTable GetEmployeesByDepartment(string department)
        {
            return Query("SELECT EmployeeID, FirstName, LastName, JobTitle, Email FROM dbo.Employees " +
                         "WHERE Department = @d ORDER BY EmployeeID;",
                         new SqlParameter("@d", department));
        }

        public static DataRow GetEmployee(int id)
        {
            DataTable table = Query("SELECT * FROM dbo.Employees WHERE EmployeeID = @id;",
                                    new SqlParameter("@id", id));
            return table.Rows.Count == 1 ? table.Rows[0] : null;
        }

        public static int UpdateEmployee(int id, string firstName, string lastName, string department,
                                         string jobTitle, string email, decimal salary)
        {
            return Execute(@"UPDATE dbo.Employees
                             SET FirstName = @fn, LastName = @ln, Department = @dep,
                                 JobTitle = @job, Email = @email, Salary = @sal
                             WHERE EmployeeID = @id;",
                new SqlParameter("@fn", firstName),
                new SqlParameter("@ln", lastName),
                new SqlParameter("@dep", department),
                new SqlParameter("@job", jobTitle),
                new SqlParameter("@email", email),
                new SqlParameter("@sal", salary),
                new SqlParameter("@id", id));
        }

        private static void AddEmployee(int id, string fn, string ln, string dep, string job, string email, decimal sal)
        {
            Execute("INSERT INTO dbo.Employees VALUES (@id, @fn, @ln, @dep, @job, @email, @sal);",
                new SqlParameter("@id", id), new SqlParameter("@fn", fn), new SqlParameter("@ln", ln),
                new SqlParameter("@dep", dep), new SqlParameter("@job", job),
                new SqlParameter("@email", email), new SqlParameter("@sal", sal));
        }

        // ---------- ADO.NET helpers ----------
        private static DataTable Query(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
            {
                cmd.Parameters.AddRange(parameters);
                DataTable table = new DataTable();
                adapter.Fill(table);   // the adapter opens and closes the connection itself
                return table;
            }
        }

        private static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        private static int Count(string sql)
        {
            using (SqlConnection con = new SqlConnection(ConnectionString))
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                con.Open();
                return (int)cmd.ExecuteScalar();
            }
        }

        // ---------- Password hashing (PBKDF2 with a random salt) ----------
        private const int Iterations = 10000;

        public static string HashPassword(string password)
        {
            byte[] salt = new byte[16];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            byte[] hash = Derive(password, salt);
            return Iterations + ":" + Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
        }

        private static bool VerifyPassword(string password, string stored)
        {
            string[] parts = stored.Split(':');
            if (parts.Length != 3) return false;
            byte[] salt = Convert.FromBase64String(parts[1]);
            byte[] expected = Convert.FromBase64String(parts[2]);
            byte[] actual = Derive(password, salt);

            // Compare every byte so the time taken does not reveal where they differ
            int diff = expected.Length ^ actual.Length;
            for (int i = 0; i < expected.Length && i < actual.Length; i++)
            {
                diff |= expected[i] ^ actual[i];
            }
            return diff == 0;
        }

        private static byte[] Derive(string password, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(32);
            }
        }
    }
}
