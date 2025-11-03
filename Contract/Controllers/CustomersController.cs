using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using DataAccess.Data;
using DataAccess.Models;
using DataAccess.Services;

namespace Contract.Controllers
{
    public class CustomersController : Controller
    {
        private readonly ICustomersService _customersService;

        public CustomersController(ICustomersService customersService)
        {
            _customersService = customersService;
        }

        // GET: Customers
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            return View(await _customersService.GetAllCustomers(ct));
        }

        // GET: Customers/Details/5
        public async Task<IActionResult> Details(string id,CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customers = await _customersService.GetCustomersById(id, ct);
            if (customers == null)
            {
                return NotFound();
            }

            return View(customers);
        }

        // GET: Customers/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Customers/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,CompanyType,ShenaseCodeMelli,EghtesadiNO,SabtShenasnamehNO,Tel,Email,PostNo,Website,City,Address,Name,KargahiNo,TaminNo,OfficialNewspaperFile,CartMelliFile,ShenasnamehFile,OtherFile,CreateAt,UpdateAt")] Customers customers, CancellationToken ct)
        {
            if (ModelState.IsValid)
            {
                await _customersService.AddCustomer(customers, ct);
                return RedirectToAction(nameof(Index));
            }
            return View(customers);
        }

        // GET: Customers/Edit/5
        public async Task<IActionResult> Edit(string id,CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customers = await _customersService.GetCustomersById(id, ct);
            if (customers == null)
            {
                return NotFound();
            }
            return View(customers);
        }

        // POST: Customers/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,CompanyType,ShenaseCodeMelli,EghtesadiNO,SabtShenasnamehNO,Tel,Email,PostNo,Website,City,Address,Name,KargahiNo,TaminNo,OfficialNewspaperFile,CartMelliFile,ShenasnamehFile,OtherFile,CreateAt,UpdateAt")] Customers customers, CancellationToken ct)
        {
            if (id != customers.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _customersService.UpdateCustomer(customers, ct);
                }
                catch (DbUpdateConcurrencyException)
                {
                    
                }
                return RedirectToAction(nameof(Index));
            }
            return View(customers);
        }

        // GET: Customers/Delete/5
        public async Task<IActionResult> Delete(string id,CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var customers = await _customersService.GetCustomersById(id, ct);
            if (customers == null)
            {
                return NotFound();
            }

            return View(customers);
        }

        // POST: Customers/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id,CancellationToken ct)
        {
            var customers = await _customersService.GetCustomersById(id, ct);
            if (customers != null)
            {
                await _customersService.DeleteCustomer(customers, ct);
            }

            
            return RedirectToAction(nameof(Index));
        }

        
    }
}
