using DataAccess.Data;
using DataAccess.Extentions;
using DataAccess.Models;
using DataAccess.Services;
using DataAccess.ViewModels;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Contract = DataAccess.Models.Contract;

namespace Contract.Controllers
{
    public class ContractsController(IContractService contractService, ICustomersService customersService, IDepartmentService departmentService, IWebHostEnvironment environment) : Controller
    {
        private readonly IContractService _contractService = contractService;
        private string GetCurrentUserDepartmentId() => User.GetUserDepartmentId();
        private bool IsSuperAdmin() => User.IsSuperAdmin();
        private readonly IDepartmentService _departmentService = departmentService;
        private readonly ICustomersService _customersService = customersService;
        private readonly IWebHostEnvironment _environment = environment;

        // GET: Contracts
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var contracts = await _contractService.GetAllContractsAsync(ct);
            
            return View(contracts);
        }

    //    public async Task<IActionResult> CombinedIndex(
    //string search = "",
    //int page = 1,
    //int pageSize = 10,
    //string sortBy = "CreatedAt",
    //bool sortDescending = true,
    //CancellationToken ct = default)
    //    {
    //        ViewData["CurrentSearch"] = search;
    //        ViewData["CurrentPage"] = page;
    //        ViewData["PageSize"] = pageSize;
    //        ViewData["SortBy"] = sortBy;
    //        ViewData["SortDescending"] = sortDescending;

    //        var pagedResult = await _contractService.GetCombinedContractsAsync(
    //            search, page, pageSize, sortBy, sortDescending, ct);

    //        return View(pagedResult);
    //    }


        public async Task<IActionResult> OldDetails(string id, CancellationToken ct)
        {
            if (id==null)
            {
                return NotFound();
            }

            var oldContract = await _contractService.GetOldContractByIdAsync(id, ct);

            if (oldContract == null)
            {
                return NotFound();
            }

            return View("OldDetails", oldContract);
        }

        //public async Task<IActionResult> CombinedDetails(string sourceType, string id, CancellationToken ct)
        //{
        //    if (string.IsNullOrEmpty(id))
        //    {
        //        return NotFound();
        //    }

        //    if (sourceType == "New")
        //    {
        //        return RedirectToAction("Details", new { id });
        //    }
        //    else if (sourceType == "Old")
        //    {
        //        return RedirectToAction("OldDetails", new { id });
        //    }

        //    return NotFound();
        //}



        // GET: Contracts/Details/5
        public async Task<IActionResult> Details(string id, CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _contractService.GetContractByIdAsync(id, ct);
            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // GET: Contracts/Create
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateCustomersAsync();
            await PopulateDepartmentsAsync();
            return View();
        }

        // POST: Contracts/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,Title,ContractNumber,Party1,CustomersId,StartDate,EndDate,Amount,Description,Status,DepartmentId,ContractPeriod,ContractDate,DescriptionOfContractPeriod,ContractCost,NatureContract,Presenter,ExecutiveSupervisor,ExecutiveSupervisorMobile,Employer,EmployerSupervisor,EmployerSupervisorMobile,WarningDescription,AlertDate,ContractFile,SymbolName,MaturityOfBonds,NominalRate,MaintenanceFee,BondsNumber,BondsPrice,RedemptionPrice,AuthorId")] DataAccess.Models.Contract contract,IFormFile? contractFile,List<IFormFile>? attachments, CancellationToken ct)
        {
            contract.AuthorId = GetCurrentUserId();
            if (ModelState.IsValid)
            {
                // مسیر پوشه ذخیره فایل‌ها
                var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "contracts");
                if (!Directory.Exists(uploadsRoot))
                    Directory.CreateDirectory(uploadsRoot);

                // ذخیره فایل قرارداد اصلی
                if (contractFile != null && contractFile.Length > 0)
                {
                    string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(contractFile.FileName);
                    string filePath = Path.Combine(uploadsRoot, uniqueFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await contractFile.CopyToAsync(stream);
                    }

                    contract.ContractFile = uniqueFileName;
                }

                await _contractService.CreateContractAsync(contract, ct);

                // ذخیره فایل‌های ضمیمه
                if (attachments != null && attachments.Any())
                {
                    var attachPath = Path.Combine(uploadsRoot, "attachments");
                    if (!Directory.Exists(attachPath))
                        Directory.CreateDirectory(attachPath);

                    foreach (var file in attachments)
                    {
                        if (file.Length > 0)
                        {
                            string attachName = Guid.NewGuid().ToString() + Path.GetExtension(file.FileName);
                            string attachFilePath = Path.Combine(attachPath, attachName);

                            using (var stream = new FileStream(attachFilePath, FileMode.Create))
                            {
                                await file.CopyToAsync(stream);
                            }

                            var attachment = new ContractAttachment
                            {
                                ContractId = contract.Id,
                                FileName = attachName,
                                OriginalFileName = file.FileName,
                                FileType = Path.GetExtension(file.FileName),
                                FileSize = file.Length,
                                UploadDate = DateTime.Now

                            };

                            // ذخیره در سرویس (در نهایت SaveChangesAsync اجرا کن)
                            await _contractService.CreateAttachmentsAsync(attachment, ct);
                        }
                    }
                }
                    
                return RedirectToAction(nameof(Index));
            }
            
            await PopulateCustomersAsync(contract.CustomersId);
            await PopulateDepartmentsAsync(contract.DepartmentId);

            return View(contract);
        }

        // GET: Contracts/Edit/5
        public async Task<IActionResult> Edit(string id, CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _contractService.GetContractByIdAsync(id, ct);
            if (contract == null)
            {
                return NotFound();
            }
            await PopulateCustomersAsync(contract.CustomersId);
            await PopulateDepartmentsAsync(contract.DepartmentId);
            return View(contract);
        }

        // POST: Contracts/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,Title,ContractNumber,Party1,CustomersId,StartDate,EndDate,Amount,Description,Status,DepartmentId,ContractPeriod,ContractDate,DescriptionOfContractPeriod,ContractCost,NatureContract,Presenter,ExecutiveSupervisor,ExecutiveSupervisorMobile,Employer,EmployerSupervisor,EmployerSupervisorMobile,WarningDescription,AlertDate,ContractFile,SymbolName,MaturityOfBonds,NominalRate,MaintenanceFee,BondsNumber,BondsPrice,RedemptionPrice,AuthorId")] DataAccess.Models.Contract contract, CancellationToken ct)
        {
            if (id != contract.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var contractInfo = await _contractService.GetContractByIdAsync(id, ct);
                    await _contractService.UpdateContractAsync(contractInfo, ct);
                }
                catch (DbUpdateConcurrencyException)
                {
                    
                }
                return RedirectToAction(nameof(Index));
            }
            await PopulateCustomersAsync(contract.CustomersId);
            await PopulateDepartmentsAsync(contract.DepartmentId);
            return View(contract);
        }

        // GET: Contracts/Delete/5
        public async Task<IActionResult> Delete(string id,CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var contract = await _contractService.GetContractByIdAsync(id, ct);
            if (contract == null)
            {
                return NotFound();
            }

            return View(contract);
        }

        // POST: Contracts/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id, CancellationToken ct)
        {
            var contract = await _contractService.GetContractByIdAsync(id, ct);
            if (contract != null)
            {
                await _contractService.DeleteContractAsync(id, ct);
            }

            
            return RedirectToAction(nameof(Index));
        }


        [HttpPost]
        public async Task<IActionResult> SearchCustomers(string searchTerm, int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            try
            {
                var customers = await _customersService.SearchCustomersAsync(searchTerm, page, pageSize, ct);

                var result = new
                {
                    items = customers.Select(c => new
                    {
                        id = c.Id,
                        text = c.Name,
                        phone = c.Tel ?? "ندارد",
                        code = c.ShenaseCodeMelli ?? "ندارد"
                    }),
                    totalCount = customers.Count,
                    pagination = new { more = customers.Count >= pageSize }
                };

                return Json(result);
            }
            catch (Exception ex)
            {
                // لاگ خطا
                return Json(new { items = new List<object>(), totalCount = 0, pagination = new { more = false } });
            }
        }


        public IActionResult SeparateSearch()
        {
            var model = new SeparateContractSearchViewModel
            {
                SearchType = "Old" // پیش‌فرض جستجو در هر دو
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SeparateSearch(SeparateContractSearchViewModel model, CancellationToken ct = default)
        {
            model.HasSearched = true;
            try
            {
                List<ContractSearchResult> results = new List<ContractSearchResult>();
                switch (model.SearchType)
                {
                    case "New":
                        results = await _contractService.SearchNewContractsAsync(model, ct);
                        model.Message = $"تعداد {results.Count} قرارداد جدید یافت شد";
                        break;

                    case "Old":
                        results = await _contractService.SearchOldContractsAsync(model, ct);
                        model.Message = $"تعداد {results.Count} قرارداد قدیمی یافت شد";
                        break;
                }
                model.Results = results;
                if (!results.Any())
                {
                    model.Message = "هیچ قراردادی با مشخصات وارد شده یافت نشد";
                }

            }
            catch(Exception ex)
            {
                model.Message = "خطا در انجام جستجو";

            }
            return View(model);
        }

        // Action برای جستجوی AJAX
        [HttpPost]
        public async Task<IActionResult> QuickSeparateSearch([FromBody] SeparateContractSearchViewModel searchModel, CancellationToken ct = default)
        {
            try
            {
                List<ContractSearchResult> results = new List<ContractSearchResult>();
                switch (searchModel.SearchType)
                {
                    case "New":
                        results = await _contractService.SearchNewContractsAsync(searchModel, ct);
                        break;

                    case "Old":
                        results = await _contractService.SearchOldContractsAsync(searchModel, ct);
                        break;
                }
                var searchResults = results.Select(c => new
                {
                    id = c.Id,
                    sourceType = c.SourceType,
                    contractNumber = c.ContractNumber,
                    title = c.Title,
                    party1 = c.Party1,
                    startDate = c.StartDate,
                    endDate = c.EndDate,
                    status = c.Status,
                    amount = c.SourceType == "New" ? c.Amount?.ToString("N0") : c.AmountString,
                    departmentName = c.DepartmentName,
                    customerName = c.CustomerName,
                    contractType = c.ContractType,
                    detailsUrl = c.DetailsUrl,
                    hasSupplements = c.HasSupplements,
                    supplementsCount = c.SupplementsCount,
                    createdAt = c.CreatedAt?.ToString("yyyy/MM/dd"),
                    contractDate = c.ContractDate,
                    badgeClass = c.SourceType == "New" ? "bg-success" : "bg-secondary",
                    statusClass = c.Status == "فعال" ? "bg-success" : "bg-warning"
                }).ToList();

                return Json(new
                {
                    success = true,
                    data = searchResults,
                    count = results.Count,
                    newCount = results.Count(r => r.SourceType == "New"),
                    oldCount = results.Count(r => r.SourceType == "Old")
                });
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = "خطا در جستجو" });
            }
        }


        [HttpGet]
        public async Task<IActionResult> OldContracts( CancellationToken ct = default)
        {
            var oldContracts = await _contractService.GetAllOldContractsAsync(ct);
            return View(oldContracts);
        }

        [HttpGet]
        public async Task<IActionResult> NewContracts(CancellationToken ct)
        {
            var newContracts = await _contractService.GetAllContractsAsync(ct);
            return View(newContracts);
        }

        [HttpGet]
        public async Task<IActionResult> GetOldContractsPaged(string search = "", int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            try
            {
                var query = _contractService.GetAllOldContractsQueryable();

                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(c =>
                        c.Title.Contains(search) ||
                        c.ContractNumber.Contains(search) ||
                        c.Department.DepartmentName.Contains(search));
                }

                int totalCount = await query.CountAsync(ct);
                var items = await query
                    .OrderByDescending(c => c.ContractNumber)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(c => new
                    {
                        id = c.Id,
                        title = c.Title,
                        contractNumber = c.ContractNumber,
                        amount = c.Amount,
                        contractType = c.ContractType,
                        startDate = c.StartDate,
                        endDate = c.EndDate,
                        departmentName = c.Department.DepartmentName,
                        contractFile = c.ContractFile,
                        hasSupplement = c.Supplements.Count
                    })
                    .ToListAsync(ct);

                return Json(new
                {
                    success = true,
                    totalCount,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize),
                    page,
                    items
                });
            }
            catch (TaskCanceledException)
            {
                return new EmptyResult();
            }
            catch(Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
            
        }

        //    [HttpPost]
        //    public async Task<IActionResult> SearchCombinedContracts(
        //string searchTerm = null,
        //int pageNumber = 1,
        //int pageSize = 10,
        //string sortBy = "CreatedAt",
        //bool sortDescending = true,
        //CancellationToken ct = default)
        //    {
        //        if (!string.IsNullOrEmpty(searchTerm) && searchTerm.Length < 2)
        //        {
        //            return Json(new { success = false, message = "حداقل ۲ کاراکتر وارد کنید" });
        //        }

        //        try
        //        {
        //            var pagedResult = await _contractService.GetCombinedContractsAsync(
        //                searchTerm, pageNumber, pageSize, sortBy, sortDescending, ct);

        //            var result = new
        //            {
        //                success = true,
        //                data = pagedResult.Items.Select(c => new
        //                {
        //                    id = c.Id,
        //                    sourceType = c.SourceType,
        //                    title = c.Title,
        //                    contractNumber = c.ContractNumber,
        //                    party1 = c.Party1,
        //                    startDate = c.StartDate,
        //                    endDate = c.EndDate,
        //                    amount = c.SourceType == "New" ? c.Amount?.ToString("N0") : c.AmountString,
        //                    status = c.Status,
        //                    departmentName = c.DepartmentName,
        //                    contractType = c.ContractType,
        //                    hasSupplements = c.HasSupplements,
        //                    supplementsCount = c.SupplementsCount,
        //                    detailsUrl = c.DetailsUrl,
        //                    badgeClass = c.SourceType == "New" ? "bg-success" : "bg-secondary",
        //                    statusClass = c.Status == "فعال" ? "bg-success" : "bg-warning",
        //                    createdAt = c.CreatedAt?.ToString("yyyy/MM/dd")
        //                }).ToList(),
        //                pagination = new
        //                {
        //                    totalCount = pagedResult.TotalCount,
        //                    pageNumber = pagedResult.PageNumber,
        //                    pageSize = pagedResult.PageSize,
        //                    totalPages = pagedResult.TotalPages,
        //                    hasPrevious = pagedResult.HasPrevious,
        //                    hasNext = pagedResult.HasNext
        //                }
        //            };

        //            return Json(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            return Json(new { success = false, message = "خطا در جستجو" });
        //        }
        //    }

        // در ContractsController
        //public IActionResult ExactSearch()
        //{
        //    return View(new ExactContractSearchViewModel());
        //}

        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> ExactSearch(ExactContractSearchViewModel model, CancellationToken ct = default)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        model.HasSearched = true;

        //        var result = await _contractService.SearchExactContractAsync(model.ContractNumber, ct);

        //        if (result != null)
        //        {
        //            model.Result = result;
        //            model.Message = "قرارداد با موفقیت یافت شد";
        //        }
        //        else
        //        {
        //            model.Message = "قراردادی با این شماره یافت نشد";
        //        }
        //    }
        //    else
        //    {
        //        model.HasSearched = true;
        //        model.Message = "لطفاً شماره قرارداد را وارد کنید";
        //    }

        //    return View(model);
        //}

        // Action برای جستجوی سریع (AJAX)
        //[HttpPost]
        //public async Task<IActionResult> QuickExactSearch(string contractNumber, CancellationToken ct = default)
        //{
        //    if (string.IsNullOrEmpty(contractNumber))
        //    {
        //        return Json(new { success = false, message = "شماره قرارداد را وارد کنید" });
        //    }

        //    try
        //    {
        //        var result = await _contractService.SearchExactContractAsync(contractNumber, ct);

        //        if (result != null)
        //        {
        //            var searchResult = new
        //            {
        //                id = result.Id,
        //                sourceType = result.SourceType,
        //                contractNumber = result.ContractNumber,
        //                title = result.Title,
        //                party1 = result.Party1,
        //                startDate = result.StartDate,
        //                endDate = result.EndDate,
        //                status = result.Status,
        //                amount = result.SourceType == "New" ? result.Amount?.ToString("N0") : result.AmountString,
        //                departmentName = result.DepartmentName,
        //                customerName = result.CustomerName,
        //                contractType = result.ContractType,
        //                detailsUrl = result.DetailsUrl,
        //                hasSupplements = result.HasSupplements,
        //                supplementsCount = result.SupplementsCount,
        //                createdAt = result.CreatedAt?.ToString("yyyy/MM/dd"),
        //                contractDate = result.ContractDate,
        //                badgeClass = result.SourceType == "New" ? "bg-success" : "bg-secondary",
        //                statusClass = result.Status == "فعال" ? "bg-success" : "bg-warning"
        //            };

        //            return Json(new { success = true, data = searchResult });
        //        }
        //        else
        //        {
        //            return Json(new { success = false, message = "قراردادی با این شماره یافت نشد" });
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "خطا در جستجو" });
        //    }
        //}


        //public IActionResult SearchByNumber()
        //{
        //    return View(new ContractViewModel());
        //}

        //[HttpPost]
        //public async Task<IActionResult> SearchByNumber(ContractViewModel model, CancellationToken ct = default)
        //{
        //    if (!string.IsNullOrEmpty(model.ContractNumber))
        //    {
        //        model.Results = await _contractService.SearchContractsByNumberAsync(model.ContractNumber, ct);
        //    }
        //    return View(model);
        //}

        [HttpPost]
        public async Task<IActionResult> SearchContractsAjax(string contractNumber, CancellationToken ct = default)
        {
            try
            {
                var results = await _contractService.SearchContractsByNumberAsync(contractNumber, ct);

                var searchResults = results.Select(c => new
                {
                    id = c.Id,
                    sourceType = c.SourceType,
                    contractNumber = c.ContractNumber,
                    title = c.Title,
                    party1 = c.Party1,
                    startDate = c.StartDate,
                    endDate = c.EndDate,
                    status = c.Status,
                    detailsUrl = c.DetailsUrl,
                    hasSupplements = c.HasSupplements,
                    supplementsCount = c.SupplementsCount,
                    badgeClass = c.SourceType == "New" ? "bg-success" : "bg-secondary",
                    statusClass = c.Status == "فعال" ? "bg-success" : "bg-warning"
                }).ToList();

                return Json(new { success = true, data = searchResults });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "خطا در جستجو" });
            }
        }



        private async Task PopulateCustomersAsync(string? selectedId = null,CancellationToken ct=default)
        {
            var customers = await _customersService.GetAllCustomers(ct);
            ViewData["CustomersId"] = new SelectList(customers, "Id", "Name", selectedId);
        }
        private async Task PopulateDepartmentsAsync(string? selectedId = null, CancellationToken ct = default)
        {
            var departments = await _departmentService.GetAllDepartment(ct);
            ViewData["DepartmentId"] = new SelectList(departments, "Id", "DepartmentName", selectedId);
        }



        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
