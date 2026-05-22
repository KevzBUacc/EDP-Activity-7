using MySql.Data.MySqlClient;

namespace LibraryEnhancedProject
{
    public class DBConnection
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString = "server=localhost;port=3307;database=LibraryEnhanced;uid=root;pwd=;";
            return new MySqlConnection(connectionString);
        }
    }
}