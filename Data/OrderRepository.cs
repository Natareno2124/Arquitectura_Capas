using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain;
using System.Data.Odbc;

namespace Data //CONEXION CON MYSQL
{
    public class OrderRepository
    {
        private readonly string connectionString =
            "DSN=MySqlArquitecturaCapas;";

        public void Add(Order order)
        {
            using (OdbcConnection conn = new OdbcConnection(connectionString))
            {
                conn.Open();

                string sql = @"
            INSERT INTO orders (customer, quantity, price, total)
            VALUES (?, ?, ?, ?)";

                using (OdbcCommand cmd = new OdbcCommand(sql, conn))
                {
                    // customer
                    var p1 = new OdbcParameter
                    {
                        OdbcType = OdbcType.VarChar,
                        Size = 100,
                        Value = order.Customer
                    };

                    // quantity
                    var p2 = new OdbcParameter
                    {
                        OdbcType = OdbcType.Int,
                        Value = order.Quantity
                    };

                    // price
                    var p3 = new OdbcParameter
                    {
                        OdbcType = OdbcType.Decimal,
                        Precision = 10,
                        Scale = 2,
                        Value = order.Price
                    };

                    // total
                    var p4 = new OdbcParameter
                    {
                        OdbcType = OdbcType.Decimal,
                        Precision = 10,
                        Scale = 2,
                        Value = order.Total
                    };

                    cmd.Parameters.Add(p1);
                    cmd.Parameters.Add(p2);
                    cmd.Parameters.Add(p3);
                    cmd.Parameters.Add(p4);

                    cmd.ExecuteNonQuery();
                }
            }
        }




        public List<Order> GetAll()
        {
            List<Order> orders = new List<Order>();

            using (OdbcConnection conn = new OdbcConnection(connectionString))
            {
                conn.Open();

                string sql = "SELECT * FROM orders";
                using (OdbcCommand cmd = new OdbcCommand(sql, conn))
                using (OdbcDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        orders.Add(new Order
                        {
                            Id = reader.GetInt32(0),
                            Customer = reader.GetString(1),
                            Quantity = reader.GetInt32(2),
                            Price = reader.GetDecimal(3),
                            Total = reader.GetDecimal(4)
                        });

                    }
                }
            }

            return orders;
        }


    }
}
