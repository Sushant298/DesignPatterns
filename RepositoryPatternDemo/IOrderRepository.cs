using System;
using System.Collections.Generic;
using System.Text;

namespace RepositoryPatternDemo
{
    public interface IOrderRepository
    {
        void Add(Order order);

        Order GetById(int id);

        List<Order> GetAll();
    }
}
