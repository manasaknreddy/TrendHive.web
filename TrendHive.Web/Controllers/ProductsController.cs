using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using TrendHive.Web.Data;
using TrendHive.Web.Models;

namespace TrendHive.Web.Controllers
{
    public class ProductsController : Controller
    {
        private readonly TrendHiveDbContext _context;

        public ProductsController(TrendHiveDbContext context)
        {
            _context = context;
        }

        // GET: Products
        public async Task<IActionResult> Index()
        {
            var products = await _context.Products.ToListAsync();
            return View(products);
        }


        // GET: Products/Details/5
        
        // GET: Products/Create
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            if (ModelState.IsValid)
            {
                if (product.ImageFile != null)
                {
                    string folder = "images/";
                    string fileName = Guid.NewGuid().ToString() + "_" + product.ImageFile.FileName;

                    string serverFolder = Path.Combine(
                        Directory.GetCurrentDirectory(),
                        "wwwroot",
                        folder,
                        fileName
                    );

                    using (var stream = new FileStream(serverFolder, FileMode.Create))
                    {
                        await product.ImageFile.CopyToAsync(stream);
                    }

                    product.ImageUrl = "/" + folder + fileName;
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                // ⭐ CLEAR MODELSTATE
                ModelState.Clear();

                ViewBag.SuccessMessage = "Product Added Successfully!";

                // return empty form again
                return View(new Product());
            }

            return View(product);
        }




    }
}
