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
    public interface IDepartmentService
    {
        Task<IEnumerable<Department>> GetAllDepartment( CancellationToken ct = default);
        Task<Department> GetDepartmentById(string id, CancellationToken ct = default);
        Task AddDepartment(Department department, CancellationToken ct = default);
        Task UpdateDepartment(Department department, CancellationToken ct = default);
        Task DeleteDepartment(Department department, CancellationToken ct = default);
        Task DeleteDepartmentById(string id, CancellationToken ct = default);
    }


    public class DepartmentService : IDepartmentService
    {
        private readonly AppDbContext _context;


        public DepartmentService(AppDbContext context)
        {
            _context = context;
        }


        public async Task AddDepartment(Department department, CancellationToken ct = default)
        {
            _context.Departments.Add(department);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteDepartment(Department department, CancellationToken ct = default)
        {
            _context.Departments.Remove(department);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteDepartmentById(string id, CancellationToken ct = default)
        {
            var data = await GetDepartmentById(id);
            _context.Departments.Remove(data);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<IEnumerable<Department>> GetAllDepartment(CancellationToken ct = default)
        {
            var data = await _context.Departments.ToListAsync(ct);
            return data;
        }

        public async Task<Department> GetDepartmentById(string id, CancellationToken ct = default)
        {
            return await _context.Departments.FindAsync(id,ct);
        }

        public async Task UpdateDepartment(Department department, CancellationToken ct = default)
        {
            _context.Departments.Update(department);
            await _context.SaveChangesAsync(ct);
        }
    }

}
