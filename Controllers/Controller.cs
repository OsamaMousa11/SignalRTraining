using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using SignalRTraining.Data;
using SignalRTraining.Entites;
using SignalRTraining.Hubs;

namespace SignalRTraining.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HomeController : ControllerBase
    {
        private readonly IHubContext<BasicChatHub> _Chat;
        private readonly IHubContext<CartHub> _Cart;
        private readonly IHubContext<NotificationHub> _Notification;
        private readonly IHubContext<OrderHub> _Order;
        private readonly IHubContext<ProductHub> _Product;
        private readonly AppDbContext _context;

        public HomeController(
            IHubContext<BasicChatHub> chat,
            IHubContext<CartHub> cart,
            IHubContext<NotificationHub> notification,
            IHubContext<OrderHub> order,
            IHubContext<ProductHub> product,
            AppDbContext context)
        {
            _Chat = chat;
            _Cart = cart;
            _Notification = notification;
            _Order = order;
            _Product = product;
            _context = context;
        }

       
        [HttpPost("CreateOrder")]
        public async Task<IActionResult> CreateOrder(Order order)
        {
            order.Id = Guid.NewGuid();
            order.CreatedAt = DateTime.UtcNow;

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();

            await _Order.Clients.All.SendAsync(
                "OrderCreated",
                new
                {
                    order.Id,
                    Message = "New order created"
                });

            return Ok(new
            {
                OrderId = order.Id,
                Message = "Order created successfully"
            });
        }

    
        [HttpPost("CreateProduct")]
        public async Task<IActionResult> CreateProduct(Product product)
        {
            product.Id = Guid.NewGuid();

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            await _Product.Clients.All.SendAsync(
                "ProductCreated",
                new
                {
                    product.Id,
                    product.Name
                });

            return Ok(new
            {
                ProductId = product.Id,
                Message = "Product created successfully"
            });
        }

        [HttpPost("NotifyAll")]
        public async Task<IActionResult> NotifyAll(string message)
        {
            await _Notification.Clients.All.SendAsync(
                "ReceiveNotification",
                message
            );

            return Ok("Notification sent to all clients");
        }

    
        [HttpPost("SendMessage")]
        public async Task<IActionResult> SendMessage(string sender, string message)
        {
            if (string.IsNullOrWhiteSpace(message))
                return BadRequest("Message cannot be empty");

            await _Chat.Clients.All.SendAsync(
                "MessageReceived",
                sender ?? "Guest",
                message
            );

            return Ok("Message sent");
        }

        [HttpPost("AddToCart")]
        public async Task<IActionResult> AddToCart(string productName, int quantity)
        {
            await _Cart.Clients.All.SendAsync(
                "CartUpdated",
                new
                {
                    ProductName = productName,
                    Quantity = quantity
                });

            return Ok("Product added to cart");
        }
    }
}
