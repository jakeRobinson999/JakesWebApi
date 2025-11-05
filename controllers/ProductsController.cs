using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private static readonly Dictionary<int, Product> _products = new();
    private static int _nextId = 1;

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetProducts()
    {
        return Ok(_products.Values);
    }

    [HttpGet("{id}")]
    public ActionResult<Product> GetProduct(int id)
    {
        if (_products.TryGetValue(id, out var product))
            return Ok(product);
        return NotFound();
    }

    [HttpPost]
    public ActionResult<Product> CreateProduct(Product product)
    {
        string? errorMsg;
        bool valid = IsValid(product, out errorMsg);

        if (!valid)
            return BadRequest(errorMsg); 

        product.Id = _nextId++;
        _products[product.Id] = product;
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateProduct(int id, Product updatedProduct)
    {
        string? errorMsg;
        bool valid = IsValid(updatedProduct, out errorMsg);

        if (!valid)
            return BadRequest(errorMsg);        

        if (!_products.ContainsKey(id))
            return NotFound();

        _products[id] = updatedProduct;
        return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteProduct(int id)
    {
        if (!_products.ContainsKey(id))
            return NotFound();

        _products.Remove(id);
        return NoContent();
    }

    private bool IsValid(Product product, out string error)
    {
        error = null;

        if (product == null)
        {
            error = "Product cannot be null.";
            return false;
        }

        if (string.IsNullOrWhiteSpace(product.Name))
        {
            error = "Name is required.";
            return false;
        }

        if (product.Name.Length > 100)
        {
            error = "Name cannot exceed 100 characters.";
            return false;
        }

        if (product.Price <= 0 || product.Price > 10000)
        {
            error = "Price must be between 0.01 and 10,000.";
            return false;
        }

        return true;
    }
}
