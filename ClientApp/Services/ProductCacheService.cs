using ClientApp.Models;

namespace ClientApp.Services
{
    public class ProductCacheService
    {
        private Product[]? _products;
        private DateTime? _cacheTime;
        private readonly TimeSpan _expiration = TimeSpan.FromMinutes(5); // Cache expires after 5 minutes

        public Product[]? Products
        {
            get
            {
                if (_products == null || _cacheTime == null)
                    return null;
                if (DateTime.UtcNow - _cacheTime > _expiration)
                {
                    // Cache expired
                    _products = null;
                    _cacheTime = null;
                    return null;
                }
                return _products;
            }
        }

        public void SetProducts(Product[] products)
        {
            _products = products;
            _cacheTime = DateTime.UtcNow;
        }
    }
}
