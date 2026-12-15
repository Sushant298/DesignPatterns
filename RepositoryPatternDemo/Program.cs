using RepositoryPatternDemo;

IOrderRepository orderRepository = new OrderRepository();
OrderService orderService = new OrderService(orderRepository);

orderService.CreateOrder(new Order { Id = 1, CustomerName = "Sushant Shinde" });
orderService.CreateOrder(new Order { Id = 2, CustomerName = "John Doe" });
orderService.CreateOrder(new Order { Id = 3, CustomerName = "Jane Smith" });

//orderService.ShowOrder(1);
orderService.ShowAllOrders();
