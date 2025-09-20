using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Super_Market_POS
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            string connectionString =
    "Data Source=YESHINI\\SQLEXPRESS;Initial Catalog=POS System;Integrated Security=True;Encrypt=False";


            try
            {
                using (var connection = new SqlConnection(connectionString))
                {
                    connection.Open();
                    // Connection successful
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection failed: " + ex.Message);
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1(connectionString));
        }
    }
}
