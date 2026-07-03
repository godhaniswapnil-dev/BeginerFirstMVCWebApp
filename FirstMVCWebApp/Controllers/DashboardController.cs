using FirstMVCWebApp.Data;
using FirstMVCWebApp.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Drawing;

namespace FirstMVCWebApp.Controllers
{
    [Authorize]
    public class DashboardController(AppDbContext context) : Controller
    {
        public IActionResult Index()
        {
            var list = context.Products.Select(x => new ProductDto
            {
                Id = x.Id,
                Color = x.Color,
                Description = x.Description,
                Price = x.Price,
                ProductName = x.ProductName
            }).ToList();
            return View(list);
        }
        public IActionResult ProductForm() => View();

        public IActionResult UpdateProductForm(int id)
        {
           var data
                = context.Products.Select(x=>new ProductDto {
               Id = x.Id,
               Color = x.Color,
               Description = x.Description,
               Price = x.Price,
               ProductName = x.ProductName
           }).FirstOrDefault(x => x.Id == id);
            return View(data);
        }

        public async Task<IActionResult> CreateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Product data is required.";
                return View("ProductForm");
            }
            context.Products.Add(new Models.Product
            {
                ProductName = dto.ProductName,
                Description = dto.Description,
                Price = dto.Price,
                Color = dto.Color
            });

            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public async Task<IActionResult> DeleteProduct(int productid)
        {
            var product = await context.Products.FirstOrDefaultAsync(x => x.Id == productid);
            context.Products.Remove(product);
            await context.SaveChangesAsync();
            return RedirectToAction("Index");
        }

        public IActionResult UpdateProduct(ProductDto dto)
        {
            if (dto == null)
            {
                ViewBag.ErrorMessage = "Please Fill All The Details.";
                return View("UpdateProductForm");
            }
            var data = context.Products.FirstOrDefault(x => x.Id == dto.Id);
            if (data != null)
            {
                data.ProductName = dto.ProductName;
                data.Description = dto.Description;
                data.Price = dto.Price;
                data.Color = dto.Color; 
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
    }
}
