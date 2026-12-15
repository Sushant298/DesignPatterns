using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryPatternDemo
{
    public class OrderRepository : IOrderRepository
    {
        private List<Order> _orders =
            new List<Order>();

        public void Add(Order order)
        {
            _orders.Add(order);
        }

        public Order GetById(int id)
        {
            return _orders.FirstOrDefault(o => o.Id == id);
        }

        public List<Order> GetAll()
        {
            return _orders;
        }
    }
}
