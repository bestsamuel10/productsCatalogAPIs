using ProductCatalog.Application.Interfaces;
using ProductCatalog.Domain.Entities;
using ProductCatalog.Domain.ValueObjects;

namespace ProductCatalog.Application.Services
{
    public class OrderService
    {
        private readonly IUnitOfWork _unitOfWork;

        public OrderService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<Guid> PlaceOrderAsync(string customerName, List<(Guid productId, int quantity, decimal unitPrice, string currency)> items)
        {
            var order = new Order(customerName);

            foreach (var item in items)
            {
                var money = new Money(item.unitPrice, item.currency);
                var orderItem = new OrderItem(item.productId, item.quantity, money);
                order.AddItem(orderItem);
            }

            await _unitOfWork.Orders.AddAsync(order);
            await _unitOfWork.SaveChangesAsync();

            return order.Id;
        }

        public async Task<Order?> GetOrderByIdAsync(Guid id) =>
            await _unitOfWork.Orders.GetByIdAsync(id);

        public async Task<List<Order>> GetAllOrdersAsync() =>
            await _unitOfWork.Orders.GetAllAsync();
    }
}