using DataAccess.Data;
using DataAccess.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.Services
{
    public interface ICustomersService
    {
        Task<IEnumerable<Customers>> GetAllCustomers(CancellationToken ct);
        Task<Customers> GetCustomersById(string id, CancellationToken ct);
        Task AddCustomer(Customers customers, CancellationToken ct);
        Task UpdateCustomer(Customers customers, CancellationToken ct);
        Task DeleteCustomer(Customers customers, CancellationToken ct);

        Task<List<Customers>> SearchCustomersAsync(string searchTerm, int page = 1, int pageSize = 10, CancellationToken ct = default);
    }

    public class CustomersService : ICustomersService
    {
        private readonly AppDbContext _context;

        public CustomersService(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddCustomer(Customers customers, CancellationToken ct=default)
        {
            _context.Customers.Add(customers);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteCustomer(Customers customers, CancellationToken ct = default)
        {
            _context.Customers.Remove(customers);
            await _context.SaveChangesAsync(ct);
        }

        public async Task UpdateCustomer(Customers customers, CancellationToken ct = default)
        {
            _context.Customers.Update(customers);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Customers>> GetAllCustomers(CancellationToken ct = default)
        {
            var customers = await _context.Customers.ToListAsync(ct);
            return customers;
        }

        public async Task<Customers> GetCustomersById(string id, CancellationToken ct = default)
        {
            return await _context.Customers.FindAsync(id, ct);
        }

        public async Task<List<Customers>> SearchCustomersAsync(string searchTerm, int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
                return new List<Customers>();

            var query = _context.Customers
                .Where(c => c.Name.Contains(searchTerm) ||
                           (c.SabtShenasnamehNO != null && c.SabtShenasnamehNO.Contains(searchTerm)) ||
                           (c.ShenaseCodeMelli != null && c.ShenaseCodeMelli.Contains(searchTerm)) ||
                           (c.EghtesadiNO != null && c.EghtesadiNO.Contains(searchTerm)) ||
                           (c.Tel != null && c.Tel.Contains(searchTerm)))
                .OrderBy(c => c.Name)
                .Skip((page - 1) * pageSize)
                .Take(pageSize);

            return await query.ToListAsync(ct);
        }
    }
}
