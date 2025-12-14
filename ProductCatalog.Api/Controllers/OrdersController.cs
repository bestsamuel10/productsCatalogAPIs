using Microsoft.AspNetCore.Mvc;
using ProductCatalog.Application.Services;
using Production_Grade_C__Web_API.ProductCatalog.Api.DTOs;

namespace Production_Grade_C__Web_API.ProductCatalog.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrdersController : ControllerBase
    {
        private readonly OrderService _orderService;

        public OrdersController(OrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpPost]
        public async Task<IActionResult> PlaceOrder([FromBody] OrderDto dto)
        {
            var items = dto.Items.Select(i => (i.ProductId, i.Quantity, i.UnitPrice, i.Currency)).ToList();
            var id = await _orderService.PlaceOrderAsync(dto.CustomerName, items);
            return Ok(new { OrderId = id });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetOrder(Guid id)
        {
            var order = await _orderService.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpGet]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderService.GetAllOrdersAsync();
            return Ok(orders);
        }
    }
}
