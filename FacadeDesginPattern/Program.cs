using System.Net;

namespace FacadeDesginPattern
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OrderServiceFacade orderFacade = new OrderServiceFacade();
            orderFacade.ProcessOrder("product123", "credit card", "123 Main St");
        }
    }

    #region Without Facade
    // Subsystem 1: Inventory Management
    public class InventoryService
    {
        public bool CheckStock(string productId)
        {
            Console.WriteLine($"Checking stock for product {productId}");
            // Logic to check stock
            return true;
        }

        public void ReserveStock(string productId)
        {
            Console.WriteLine($"Reserving stock for product {productId}");
            // Logic to reserve stock
        }
    }

    // Subsystem 2: Payment Processing
    public class PaymentService
    {
        public void ProcessPayment(string paymentDetails)
        {
            Console.WriteLine($"Processing payment with details: {paymentDetails}");
            // Logic to process payment
        }
    }

    // Subsystem 3: Shipping Service
    public class ShippingService
    {
        public void ArrangeShipping(string productId, string address)
        {
            Console.WriteLine($"Arranging shipping for product {productId} to address {address}");
            // Logic to arrange shipping
        }
    }

    public class Client
    {
        public void ProcessOrder(string productId, string paymentDetails, string address)
        {
            InventoryService inventoryService = new InventoryService();
            PaymentService paymentService = new PaymentService();
            ShippingService shippingService = new ShippingService();

            if (inventoryService.CheckStock(productId))
            {
                inventoryService.ReserveStock(productId);
                paymentService.ProcessPayment(paymentDetails);
                shippingService.ArrangeShipping(productId, address);
            }
        }
    }


    #endregion
    #region With Facade
    // Façade Interface
    public class OrderServiceFacade
    {
        private readonly InventoryService _inventoryService;
        private readonly PaymentService _paymentService;
        private readonly ShippingService _shippingService;

        public OrderServiceFacade()
        {
            _inventoryService = new InventoryService();
            _paymentService = new PaymentService();
            _shippingService = new ShippingService();
        }

        public void ProcessOrder(string productId, string paymentDetails, string address)
        {
            if (_inventoryService.CheckStock(productId))
            {
                _inventoryService.ReserveStock(productId);
                _paymentService.ProcessPayment(paymentDetails);
                _shippingService.ArrangeShipping(productId, address);
            }
        }
    }

    #endregion
}
