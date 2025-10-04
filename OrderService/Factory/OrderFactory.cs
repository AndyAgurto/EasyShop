using Shared;

namespace OrderService.Factory
{
    /// <summary>
    /// Factory Method para crear órdenes según el canal.
    /// </summary>
    public static class OrderFactory
    {
        public static OrderDto Create(OrderDto baseOrder)
        {
            // Puedes extender la lógica según el canal
            switch (baseOrder.Canal.ToLower())
            {
                case "web":
                    return new WebOrder(baseOrder);
                case "store":
                    return new StoreOrder(baseOrder);
                default:
                    return baseOrder;
            }
        }
    }
    
}