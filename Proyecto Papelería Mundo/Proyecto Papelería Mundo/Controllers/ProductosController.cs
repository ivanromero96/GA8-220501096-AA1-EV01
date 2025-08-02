using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Proyecto_Papelería_Mundo.Models;
using Proyecto_Papelería_Mundo.ViewModel;

namespace Proyecto_Papelería_Mundo.Controllers
{
	[Authorize]
	public class ProductosController : Controller
    {

        private readonly PMDBContext _dbContext;

        //Constructor
        public ProductosController(PMDBContext context)
        {
            _dbContext = context;
        }

        // GET: Ver lista de productos
        public async Task<IActionResult> ListarProductos( string buscar)
        {
            List<productos> lista = await _dbContext.producto.ToListAsync();
			if (!string.IsNullOrEmpty(buscar))
			{
				lista = await _dbContext.producto.Where(c => c.nombre.Contains(buscar) || c.referencia.Contains(buscar)).ToListAsync();
			}
			return View(lista);
        }

        // GET: Ver detalles del producto
        public async Task<IActionResult> Details(int id)
        {
            if (id == null) { return NotFound(); }
            var producto = await _dbContext.producto
                .FirstOrDefaultAsync(m => m.id == id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // GET: Ver el formulario de agregar
        public ActionResult AgregarProducto()
        {
            return View();
        }

        // POST: Agregar producto
        [HttpPost]
        public async Task<IActionResult> AgregarProducto(productosViewModel productosView)
        {
            try
            {
                productos productoss = new productos()
                {
                    referencia = productosView.referencia,
                    nombre = productosView.nombre,
                    cantidad_disponible = productosView.cantidad_disponible,
                    precio = productosView.precio
                };
                await _dbContext.producto.AddAsync(productoss);
                await _dbContext.SaveChangesAsync();

                return RedirectToAction("ListarProductos", "Productos");
            }
            catch
            {
                return View();
            }
        }

        // GET:  Ver el producto y el formulario para editarlo
        public async Task<IActionResult> Edit(int id)
        {
            if (id == null) { return NotFound(); }

            var producto = await _dbContext.producto
                .FirstOrDefaultAsync(m => m.id == id);
            if (producto == null)
            { return NotFound(); }
            var pvm = new productosViewModel()
            {
                referencia = producto.referencia,
                nombre = producto.nombre,
                precio = producto.precio,
                cantidad_disponible = producto.cantidad_disponible
            };
            return View(pvm);
        }

        // POST: Editar Producto
        [HttpPost]
        public async Task<IActionResult> Edit(int id, productos productosView)
        {
            try
            {
                var producto = await _dbContext.producto
                .FirstOrDefaultAsync(m => m.id == id);
                if (producto == null) { return NotFound(); }

                producto.nombre = productosView.nombre;
                producto.precio = productosView.precio;
                producto.referencia = productosView.referencia;
                producto.cantidad_disponible = productosView.cantidad_disponible;

                _dbContext.producto.Update(producto);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("ListarProductos", "Productos");
            }
            catch
            {
                return View();
            }
        }

        // GET: Ver producto a eliminar
        public async Task<IActionResult> Delete(int id)
        {
            if (id == null) { return NotFound(); }
            var producto = await _dbContext.producto
                .FirstOrDefaultAsync(m => m.id == id);
            if (producto == null)
            {
                return NotFound();
            }
            return View(producto);
        }

        // POST: Eliminar producto
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id, productos productos1)
        {
            try
            {
                _dbContext.Remove(productos1);
                await _dbContext.SaveChangesAsync();
                return RedirectToAction("ListarProductos", "Productos");
            }
            catch
            {
                return View();
            }
        }
    }
}
