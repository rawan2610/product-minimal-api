using ProductMinimalApi.Models;

namespace ProductMinimalApi.Services
{
    //for testing we will use endpoint explorer not swagger 
    public class ProductService
    {
        private readonly List<Product> _products = new List<Product>();

        public IEnumerable<Product> GetallProducts() => _products;

        public Product? GetProductById(int id) => _products.Find(p => p.Id == id);

        public void AddProduct(Product product)
        {
            product.Id = _products.Count + 1;
            _products.Add(product);
        }

        public void UpdateProduct(Product updateProduct)
        {
            var existingProduct = _products.Find(p => p.Id == updateProduct.Id);

            if (existingProduct != null)
            {
                existingProduct.Name = updateProduct.Name;
                existingProduct.Price = updateProduct.Price;
            }
        }

        public void DeleteProduct(int id) => _products.RemoveAll(p => p.Id == id);

    }
}
