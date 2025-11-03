using DataAccess.Data;
using DataAccess.Models;
using DataAccess.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Contract = DataAccess.Models.Contract;

namespace DataAccess.Services
{
    public interface IContractService
    {
        Task<List<Contract>> GetAllContractsAsync(CancellationToken ct = default);
        Task<Contract> GetContractByIdAsync(string id, CancellationToken ct = default);
        Task CreateContractAsync(Contract contract, CancellationToken ct = default);
        Task UpdateContractAsync(Contract contract, CancellationToken ct = default);
        Task DeleteContractAsync(string id, CancellationToken ct = default);
        Task<(List<Contract> Contracts, int TotalCount)> SearchContractsAsync(ContractSearchViewModel searchModel, CancellationToken ct = default);
        Task<bool> ContractNumberExistsAsync(string contractNumber, string? excludeId = null, CancellationToken ct = default);
        Task<ContractSearchResult> SearchExactContractAsync(string contractNumber, CancellationToken ct = default);

        Task CreateAttachmentsAsync(ContractAttachment attachment, CancellationToken ct = default);
        Task<PagedResult<ContractSearchResult>> GetUserCombinedContractsAsync(string userId, string userDepartmentId, bool isSuperAdmin, string search, int page, int pageSize, string sortBy, bool sortDescending, CancellationToken ct = default);
        Task<List<Contract>> GetUserContractsAsync(string userId, string userDepartmentId, bool isSuperAdmin, CancellationToken ct=default);
        // در IContractService
        Task<List<Contract>> SearchContractsAsync(string searchTerm, int page = 1, int pageSize = 10, CancellationToken ct = default);



        // در IContractService
        Task<PagedResult<CombinedContractViewModel>> GetCombinedContractsAsync(
            string searchTerm = null,
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "CreatedAt",
            bool sortDescending = true,
            CancellationToken ct = default);
        Task<OldContracts> GetOldContractByIdAsync(string id, CancellationToken ct = default);

        // در IContractService
        Task<List<ContractSearchResult>> SearchContractsByNumberAsync(string contractNumber, CancellationToken ct = default);

        Task<List<ContractSearchResult>> SearchNewContractsAsync(SeparateContractSearchViewModel searchModel, CancellationToken ct = default);
        Task<List<ContractSearchResult>> SearchOldContractsAsync(SeparateContractSearchViewModel searchModel, CancellationToken ct = default);
        Task<List<OldContracts>> GetAllOldContractsAsync(CancellationToken ct = default);
        Task<List<Contract>> GetAllNewContractsAsync(CancellationToken ct = default);

        IQueryable<OldContracts> GetAllOldContractsQueryable();
    }

    public class ContractService : IContractService
    {
        private readonly AppDbContext _context;

        public ContractService(AppDbContext context)
        {
            _context = context;
        }

        public Task<bool> ContractNumberExistsAsync(string contractNumber, string? excludeId = null, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task CreateContractAsync(Contract contract, CancellationToken ct = default)
        {
            _context.Contracts.Add(contract);
            await _context.SaveChangesAsync(ct);
        }

        public async Task DeleteContractAsync(string id, CancellationToken ct = default)
        {
            var contract = await GetContractByIdAsync(id, ct);
            _context.Contracts.Remove(contract);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<Contract>> GetAllContractsAsync(CancellationToken ct = default)
        {
            var contracts = await _context.Contracts
                .Include(c => c.Attachments)
                .Include(c => c.Customers)
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .Include(c=>c.Author)
                .AsNoTracking()
                .ToListAsync(ct);
            return contracts;
        }


        // در کلاس ContractService
        public async Task<PagedResult<CombinedContractViewModel>> GetCombinedContractsAsync(
            string searchTerm = null,
            int pageNumber = 1,
            int pageSize = 10,
            string sortBy = "CreatedAt",
            bool sortDescending = true,
            CancellationToken ct = default)
        {
            var newContractsQuery = _context.Contracts
                .Include(c => c.Department)
                .Include(c => c.Author)
                .Include(c => c.Customers)
                .Include(c => c.Supplements)
                .AsNoTracking();

            var oldContractsQuery = _context.OldContracts
                .Include(c => c.Department)
                .Include(c => c.Author)
                .Include(c => c.Supplements)
                .AsNoTracking();

            // اعمال جستجو
            if (!string.IsNullOrEmpty(searchTerm) && searchTerm.Length >= 2)
            {
                newContractsQuery = newContractsQuery.Where(c =>
                    c.Title.Contains(searchTerm) ||
                    c.ContractNumber.Contains(searchTerm) ||
                    c.Party1.Contains(searchTerm) ||
                    (c.Description != null && c.Description.Contains(searchTerm)) ||
                    (c.ContractType != null && c.ContractType.Contains(searchTerm)));

                oldContractsQuery = oldContractsQuery.Where(c =>
                    (c.Title != null && c.Title.Contains(searchTerm)) ||
                    c.ContractNumber.Contains(searchTerm) ||
                    (c.ContractSubject != null && c.ContractSubject.Contains(searchTerm)) ||
                    (c.Employer != null && c.Employer.Contains(searchTerm)) ||
                    (c.Description != null && c.Description.Contains(searchTerm)) ||
                    (c.ContractType != null && c.ContractType.Contains(searchTerm)));
            }

            var newContracts = await newContractsQuery
                .Select(c => new CombinedContractViewModel
                {
                    Id = c.Id,
                    SourceType = "New",
                    Title = c.Title,
                    ContractNumber = c.ContractNumber,
                    Party1 = c.Party1,
                    CustomersId = c.CustomersId,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Amount = c.Amount,
                    Status = c.Status,
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department != null ? c.Department.DepartmentName : null,
                    ContractType = c.ContractType,
                    CreatedAt = c.CreatedAt,
                    AuthorName = c.Author != null ? c.Author.UserName : null,
                    DetailsUrl = $"/Contracts/Details/{c.Id}",
                    HasSupplements = c.Supplements != null && c.Supplements.Any(),
                    SupplementsCount = c.Supplements != null ? c.Supplements.Count : 0
                })
                .ToListAsync(ct);

            var oldContracts = await oldContractsQuery
                .Select(c => new CombinedContractViewModel
                {
                    Id = c.Id,
                    SourceType = "Old",
                    Title = c.Title ?? c.ContractSubject,
                    ContractNumber = c.ContractNumber,
                    Party1 = c.Employer,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    AmountString = c.Amount,
                    Status = "قدیمی",
                    DepartmentId = c.DepartmentId,
                    DepartmentName = c.Department != null ? c.Department.DepartmentName : null,
                    ContractType = c.ContractType,
                    CreatedAt = c.CreatedAt,
                    AuthorName = c.Author != null ? c.Author.UserName : null,
                    DetailsUrl = $"/Contracts/OldDetails/{c.Id}",
                    HasSupplements = c.Supplements != null && c.Supplements.Any(),
                    SupplementsCount = c.Supplements != null ? c.Supplements.Count : 0
                })
                .ToListAsync(ct);

            var combined = newContracts.Concat(oldContracts).AsQueryable();

            // مرتب‌سازی
            combined = sortBy?.ToLower() switch
            {
                "title" => sortDescending ? combined.OrderByDescending(c => c.Title) : combined.OrderBy(c => c.Title),
                "contractnumber" => sortDescending ? combined.OrderByDescending(c => c.ContractNumber) : combined.OrderBy(c => c.ContractNumber),
                "amount" => sortDescending ? combined.OrderByDescending(c => c.Amount ?? 0) : combined.OrderBy(c => c.Amount ?? 0),
                "createdat" => sortDescending ? combined.OrderByDescending(c => c.CreatedAt) : combined.OrderBy(c => c.CreatedAt),
                "status" => sortDescending ? combined.OrderByDescending(c => c.Status) : combined.OrderBy(c => c.Status),
                _ => combined.OrderByDescending(c => c.CreatedAt)
            };

            var totalCount = combined.Count();
            var items = combined
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return new PagedResult<CombinedContractViewModel>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }



        public async Task<Contract> GetContractByIdAsync(string id, CancellationToken ct = default)
        {
            var contractInfo = await _context.Contracts
                .Include(c => c.Attachments)
                .Include(c => c.Customers)
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .Include(c => c.Author)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            return contractInfo;
        }

        public async Task<OldContracts> GetOldContractByIdAsync(string id, CancellationToken ct = default)
        {
            var oldContract = await _context.OldContracts
                .Include(c => c.Author)
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .AsNoTracking()
                .FirstOrDefaultAsync(c => c.Id == id, ct);

            return oldContract;
        }

        public async Task<(List<Contract> Contracts, int TotalCount)> SearchContractsAsync(ContractSearchViewModel searchModel, CancellationToken ct = default)
        {
            var newContracts = await _context.Contracts
                .Include(c => c.Supplements)
                .FirstOrDefaultAsync(c => c.ContractNumber.Contains(searchModel.ContractNumber));

            var oldContracts = await _context.OldContracts
                .Include(c => c.Supplements)
                .FirstOrDefaultAsync(c => c.ContractNumber.Contains(searchModel.ContractNumber));

           
            throw new NotImplementedException();
        }

        // در کلاس ContractService
        public async Task<ContractSearchResult> SearchExactContractAsync(string contractNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(contractNumber))
                return null;

            // جستجو در قراردادهای جدید
            var newContract = await _context.Contracts
                .AsNoTracking()
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .Include(c => c.Customers)
                .FirstOrDefaultAsync(c => c.ContractNumber == contractNumber, ct);

            if (newContract != null)
            {
                return new ContractSearchResult
                {
                    Id = newContract.Id,
                    SourceType = "New",
                    ContractNumber = newContract.ContractNumber,
                    Title = newContract.Title,
                    Party1 = newContract.Party1,
                    StartDate = newContract.StartDate,
                    EndDate = newContract.EndDate,
                    Status = newContract.Status ?? "فعال",
                    Amount = newContract.Amount,
                    DepartmentName = newContract.Department?.DepartmentName,
                    CustomerName = newContract.Customers?.Name,
                    ContractType = newContract.ContractType,
                    Description = newContract.Description,
                    DetailsUrl = $"/Contracts/Details/{newContract.Id}",
                    HasSupplements = newContract.Supplements != null && newContract.Supplements.Any(),
                    SupplementsCount = newContract.Supplements?.Count ?? 0,
                    CreatedAt = newContract.CreatedAt,
                    ContractDate = newContract.ContractDate
                };
            }

            // جستجو در قراردادهای قدیمی
            var oldContract = await _context.OldContracts
                .AsNoTracking()
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .FirstOrDefaultAsync(c => c.ContractNumber.Contains(contractNumber), ct);

            if (oldContract != null)
            {
                return new ContractSearchResult
                {
                    Id = oldContract.Id,
                    SourceType = "Old",
                    ContractNumber = oldContract.ContractNumber,
                    Title = oldContract.Title ?? oldContract.ContractSubject,
                    Party1 = oldContract.Employer,
                    StartDate = oldContract.StartDate,
                    EndDate = oldContract.EndDate,
                    Status = "قدیمی",
                    AmountString = oldContract.Amount,
                    DepartmentName = oldContract.Department?.DepartmentName,
                    ContractType = oldContract.ContractType,
                    Description = oldContract.Description,
                    DetailsUrl = $"/Contracts/OldDetails/{oldContract.Id}",
                    HasSupplements = oldContract.Supplements != null && oldContract.Supplements.Any(),
                    SupplementsCount = oldContract.Supplements?.Count ?? 0,
                    CreatedAt = oldContract.CreatedAt,
                    ContractDate = oldContract.ContractDate
                };
            }

            return null;
        }

        public async Task<List<ContractSearchResult>> SearchContractsByNumberAsync(string contractNumber, CancellationToken ct = default)
        {
            if (string.IsNullOrEmpty(contractNumber) || contractNumber.Length < 1)
                return new List<ContractSearchResult>();

            var newContracts = await _context.Contracts
                .Include(c => c.Supplements)
                .Where(c => c.ContractNumber.Contains(contractNumber))
                .Select(c => new ContractSearchResult
                {
                    Id = c.Id,
                    SourceType = "New",
                    ContractNumber = c.ContractNumber,
                    Title = c.Title,
                    Party1 = c.Party1,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Status = c.Status,
                    DetailsUrl = $"/Contracts/Details/{c.Id}",
                    HasSupplements = c.Supplements != null && c.Supplements.Any(),
                    SupplementsCount = c.Supplements != null ? c.Supplements.Count : 0
                })
                .ToListAsync(ct);

            var oldContracts = await _context.OldContracts
                .Include(c => c.Supplements)
                .Where(c => c.ContractNumber.Contains(contractNumber))
                .Select(c => new ContractSearchResult
                {
                    Id = c.Id,
                    SourceType = "Old",
                    ContractNumber = c.ContractNumber,
                    Title = c.Title ?? c.ContractSubject,
                    Party1 = c.Employer,
                    DepartmentName=c.Department.DepartmentName,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Status = "قدیمی",
                    DetailsUrl = $"/Contracts/OldDetails/{c.Id}",
                    HasSupplements = c.Supplements != null && c.Supplements.Any(),
                    SupplementsCount = c.Supplements != null ? c.Supplements.Count : 0
                })
                .ToListAsync(ct);

            var results = newContracts.Concat(oldContracts)
                .OrderBy(c => c.ContractNumber)
                .ToList();

            return results;
        }

        public async Task UpdateContractAsync(Contract contract, CancellationToken ct = default)
        {
            _context.Contracts.Update(contract);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<List<ContractSearchResult>> SearchNewContractsAsync(SeparateContractSearchViewModel searchModel, CancellationToken ct = default)
        {
            var query = _context.Contracts
                .AsNoTracking()
                .Include(c => c.Department)
                .Include(c => c.Customers)
                .Include(c => c.Supplements)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchModel.ContractNumber))
                query = query.Where(c => c.ContractNumber.Contains(searchModel.ContractNumber));

            if (!string.IsNullOrEmpty(searchModel.Title))
                query = query.Where(c => c.Title.Contains(searchModel.Title));

            if (!string.IsNullOrEmpty(searchModel.Party1))
                query = query.Where(c => c.Party1.Contains(searchModel.Party1));

            if (!string.IsNullOrEmpty(searchModel.Employer))
                query = query.Where(c => c.Employer.Contains(searchModel.Employer));

            var results = await query
                .OrderByDescending(c => c.ContractNumber)
                .Select(c => new ContractSearchResult
                {
                    Id = c.Id,
                    SourceType = "New",
                    ContractNumber = c.ContractNumber,
                    Title = c.Title,
                    Party1 = c.Presenter,
                    Employer = c.Employer,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Status = c.Status ?? "فعال",
                    Amount = c.Amount,
                    DepartmentName = c.Department != null ? c.Department.DepartmentName : null,
                    CustomerName = c.Customers != null ? c.Customers.Name : null,
                    ContractType = c.ContractType,
                    Description = c.Description,
                    DetailsUrl = $"/Contracts/Details/{c.Id}",
                    HasSupplements = c.Supplements != null && c.Supplements.Any(),
                    SupplementsCount = c.Supplements != null ? c.Supplements.Count : 0,
                    CreatedAt = c.CreatedAt,
                    ContractDate = c.ContractDate
                })
                .ToListAsync(ct);

            return results;
        }

        public async Task<List<ContractSearchResult>> SearchOldContractsAsync(SeparateContractSearchViewModel searchModel, CancellationToken ct = default)
        {
            var query = _context.OldContracts
                .AsNoTracking()
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchModel.ContractNumber))
            {
                query = query.Where(c => c.ContractNumber.Contains(searchModel.ContractNumber));
            }
            if (!string.IsNullOrEmpty(searchModel.Title))
                query = query.Where(c =>
                (c.Title != null && c.Title.Contains(searchModel.Title)) ||
                (c.ContractSubject != null && c.ContractSubject.Contains(searchModel.Title)));

            if (!string.IsNullOrEmpty(searchModel.Party1))
                query = query.Where(c => c.Employer != null && c.Employer.Contains(searchModel.Party1));

            var results = await query
                .OrderByDescending(c => c.ContractNumber)
                .Select(c => new ContractSearchResult
                {
                    Id = c.Id,
                    SourceType = "Old",
                    ContractNumber = c.ContractNumber,
                    Title = c.Title ?? c.ContractSubject,
                    Party1 = c.Presenter,
                    Employer = c.Employer,
                    StartDate = c.StartDate,
                    EndDate = c.EndDate,
                    Status = "قدیمی",
                    AmountString = c.Amount,
                    //DepartmentName = c.Department != null ? c.Department.DepartmentName : null,
                    DepartmentName = c.Department.DepartmentName ,
                    ContractType = c.ContractType,
                    Description = c.Description,
                    DetailsUrl = $"/Contracts/OldDetails/{c.Id}",
                    HasSupplements = c.Supplements != null && c.Supplements.Any(),
                    SupplementsCount = c.Supplements != null ? c.Supplements.Count : 0,
                    CreatedAt = c.CreatedAt,
                    ContractDate = c.ContractDate
                })
                .ToListAsync(ct);

            return results;
                
        }

        public async Task<List<OldContracts>> GetAllOldContractsAsync(CancellationToken ct = default)
        {
            var contracts = await _context.OldContracts
                .Include(c => c.Author)
                .Include(c => c.Department)
                .Include(c => c.Supplements)
                .AsNoTracking()
                .ToListAsync(ct);
            return contracts;
        }


        


        public Task<List<Contract>> GetAllNewContractsAsync(CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

        public async Task CreateAttachmentsAsync(ContractAttachment attachment, CancellationToken ct = default)
        {
            _context.ContractAttachments.Add(attachment);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<PagedResult<ContractSearchResult>> GetUserCombinedContractsAsync(string userId, string userDepartmentId, bool isSuperAdmin, string search, int page, int pageSize, string sortBy, bool sortDescending, CancellationToken ct)
        {
            var query = _context.Contracts
            .Where(c => isSuperAdmin || c.DepartmentId == userDepartmentId)
            .AsQueryable();

            // اعمال فیلتر جستجو
            if (!string.IsNullOrEmpty(search))
            {
                query = query.Where(c =>
                    c.Title.Contains(search) ||
                    c.ContractNumber.Contains(search) ||
                    c.Party1.Contains(search));
            }

            // اعمال مرتب‌سازی
            query = sortBy?.ToLower() switch
            {
                "title" => sortDescending ? query.OrderByDescending(c => c.Title) : query.OrderBy(c => c.Title),
                "contractnumber" => sortDescending ? query.OrderByDescending(c => c.ContractNumber) : query.OrderBy(c => c.ContractNumber),
                "createdat" => sortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt),
                _ => sortDescending ? query.OrderByDescending(c => c.CreatedAt) : query.OrderBy(c => c.CreatedAt)
            };

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => new ContractSearchResult
                {
                    Id = c.Id,
                    SourceType = "New",
                    Title = c.Title,
                    ContractNumber = c.ContractNumber,
                    DepartmentId = c.DepartmentId,
                    
                    // سایر properties...
                })
                .ToListAsync(ct);

            return new PagedResult<ContractSearchResult>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = page,
                PageSize = pageSize
            };
        }

        public Task<List<Contract>> GetUserContractsAsync(string userId, string userDepartmentId, bool isSuperAdmin, CancellationToken ct = default)
        {
            throw new NotImplementedException();
        }

       

        public IQueryable<OldContracts> GetAllOldContractsQueryable()
        {
            return _context.OldContracts
                .Include(c => c.Department)
                .Include(c => c.Author)
                .Include(c => c.Supplements)
                .AsNoTracking();
        }

        public async Task<List<Contract>> SearchContractsAsync(string searchTerm, int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            var query = _context.Contracts.AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(c =>
                    c.Title.Contains(searchTerm) ||
                    c.ContractNumber.Contains(searchTerm)

                );
            }

            return await query
                .OrderByDescending(c => c.ContractNumber)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);
        }
    }
}
