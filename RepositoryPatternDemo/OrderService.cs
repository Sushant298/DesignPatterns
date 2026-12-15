using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryPatternDemo
{
    public class OrderService
    {
        private readonly IOrderRepository _repository;

        public OrderService(IOrderRepository repository)
        {
            _repository = repository;
        }

        public void CreateOrder(Order order)
        {
            _repository.Add(order);

            Console.WriteLine("Order Created"+ order.CustomerName);
        }

        public void ShowOrder(int id)
        {
            Order order = _repository.GetById(id);

            Console.WriteLine(order.CustomerName);
        }

        public void ShowAllOrders()
        {
            IEnumerable<Order> orders = _repository.GetAll();
            var result = orders.Where(o => o.CustomerName.StartsWith("J"));
            foreach (var order in result)
            {
                Console.WriteLine(order.CustomerName);
            }

            List<Order> orderList = new List<Order>(orders);
            var resultList = orderList.Where(o => o.CustomerName.StartsWith("J"));
            foreach (var order in resultList)
            {
                Console.WriteLine(order.CustomerName);
            }

            IQueryable<Order> orderQuery = orderList.AsQueryable();
            var resultQuery = orderQuery.Where(o => o.CustomerName.StartsWith("J"));
            foreach (var order in resultQuery)
            {
                Console.WriteLine(order.CustomerName);
            }
        }
    }
}
