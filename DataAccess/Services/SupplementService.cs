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
    public interface ISupplementService
    {
        Task CreateSupplementAsync(Supplement supplement, CancellationToken ct = default);
        Task<Supplement> GetSupplementByIdAsync(string id, CancellationToken ct = default);
        Task<List<Supplement>> GetSupplementsByContractIdAsync(string contractId, CancellationToken ct = default);
        Task<List<Supplement>> GetAllSupplementsAsync(CancellationToken ct = default);
        Task UpdateSupplementAsync(Supplement supplement, CancellationToken ct = default);
        Task<bool> DeleteSupplementAsync(string id, CancellationToken ct = default);

        Task<bool> CanUserEditSupplementAsync(string supplementId, string userId);
    }

    public class SupplementService : ISupplementService
    {
        private readonly AppDbContext _context;

        public SupplementService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> CanUserEditSupplementAsync(string supplementId, string userId)
        {
            var supplement = await _context.Supplements.FindAsync(supplementId);
            return supplement != null && supplement.AuthorId == userId;
        }

        public async Task CreateSupplementAsync(Supplement supplement, CancellationToken ct = default)
        {
            _context.Supplements.Add(supplement);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> DeleteSupplementAsync(string id, CancellationToken ct = default)
        {
            var supplement=await _context.Supplements.FindAsync(id, ct);
            if (supplement==null)
            {
                return false;
            }

            _context.Supplements.Remove(supplement);
            await _context.SaveChangesAsync(ct);
            return true;
        }

        public async Task<List<Supplement>> GetAllSupplementsAsync(CancellationToken ct = default)
        {
            var supplements=await _context.Supplements
                .Include(s=>s.Author)
                .Include(s=>s.Contract)
                .Include(s=>s.OldContracts)
                .AsNoTracking()
                .ToListAsync(ct);

            return supplements;
        }

        public async Task<Supplement> GetSupplementByIdAsync(string id, CancellationToken ct = default)
        {
            return await _context.Supplements
                .Include(s => s.Contract)
                .Include(s => s.OldContracts)
                .Include(s => s.Author)
                .FirstOrDefaultAsync(s => s.Id == id, ct);
        }

        public async Task<List<Supplement>> GetSupplementsByContractIdAsync(string contractId, CancellationToken ct = default)
        {
            return await _context.Supplements
                .Include(s => s.Author)
                .Where(s => s.ContractId == contractId || s.OldContractsId == contractId)
                .OrderByDescending(s => s.SupplementNumber)
                .ToListAsync(ct);
        }

        public async Task UpdateSupplementAsync(Supplement supplement, CancellationToken ct = default)
        {
            var existingSupplement = await _context.Supplements.FindAsync(supplement.Id, ct);
            if (existingSupplement == null)
            {
                throw new Exception("الحاقیه یافت نشد.");
            }

            _context.Entry(existingSupplement).CurrentValues.SetValues(supplement);
            existingSupplement.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(ct);
            
        }


    }
}
