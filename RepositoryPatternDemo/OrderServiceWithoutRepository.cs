using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.Data.SqlClient;

namespace RepositoryPatternDemo
{
    internal class OrderServiceWithoutRepository
    {
        public void CreateOrder(Order order)
        {
             SqlConnection connection =
                new SqlConnection("connection string");

            connection.Open();

            SqlCommand command =
                new SqlCommand("INSERT INTO Orders ...", connection);

            command.ExecuteNonQuery();

            connection.Close();
        }
    }
}
