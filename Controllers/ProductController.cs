using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using tp_restApi.Models;

[ApiController]
[Route("inventory")]
public class ProductController : ControllerBase
{
    private static List<Product> _products = new List<Product>();

    [HttpGet]
    public ActionResult<IEnumerable<Product>> GetAllProducts()
    {
        return Ok(_products);
    }

    [HttpGet("by-price-desc")]
    public ActionResult<IEnumerable<Product>> GetAllByDescendingPrice()
    {
        return Ok(_products.OrderByDescending(p => p.Price));
    }

    [HttpGet("query")]
    public ActionResult<IEnumerable<Product>> GetByQuery(
        [FromQuery] int? barcode,
        [FromQuery] string category,
        [FromQuery] int? discount,
        [FromQuery] string name)
    {
        var result = _products.AsQueryable();

        if (barcode.HasValue)
            result = result.Where(p => p.Barcode == barcode);

        if (!string.IsNullOrWhiteSpace(category))
            result = result.Where(p => p.Category.ToLower() == category.ToLower());

        if (discount.HasValue)
            result = result.Where(p => p.Discount >= discount);

        if (!string.IsNullOrWhiteSpace(name))
            result = result.Where(p => p.Name.ToLower().Contains(name.ToLower()));

        return Ok(result);
    }

    [HttpPost]
    public ActionResult AddProduct([FromBody] Product product)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        if (_products.Any(p => p.Barcode == product.Barcode))
            return BadRequest($"Product with barcode {product.Barcode} already exists.");

        _products.Add(new Product
        {
            Barcode = product.Barcode,
            Category = product.Category,
            Discount = product.Discount,
            Name = product.Name,
            Price = product.Price
        });

        return CreatedAtAction(nameof(GetAllProducts), product);
    }

    [HttpPut("{barcode}")]
    public ActionResult UpdateProduct(int barcode, [FromBody] Product updatedProduct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var product = _products.FirstOrDefault(p => p.Barcode == barcode);
        if (product == null) return NotFound();

        product.Name = updatedProduct.Name;
        product.Category = updatedProduct.Category;
        product.Discount = updatedProduct.Discount;
        product.Price = updatedProduct.Price;

        return NoContent();
    }

    [HttpDelete("{barcode}")]
    public ActionResult DeleteProduct(int barcode)
    {
        var product = _products.FirstOrDefault(p => p.Barcode == barcode);
        if (product == null) return NotFound();

        _products.Remove(product);
        return NoContent();
    }
}
