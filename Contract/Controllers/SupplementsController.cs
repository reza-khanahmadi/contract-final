using DataAccess.Data;
using DataAccess.Models;
using DataAccess.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Hosting;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Contract.Controllers
{
    public class SupplementsController : Controller
    {
        private readonly ISupplementService _supplementService;
        private readonly IContractService _contractService;
        private readonly IWebHostEnvironment _environment;

        public SupplementsController(ISupplementService supplementService, IContractService contractService, IWebHostEnvironment environment)
        {
            _supplementService = supplementService;
            _contractService = contractService;
            _environment = environment;
        }

        // GET: Supplements
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var supplements = await _supplementService.GetAllSupplementsAsync(ct);
            return View(supplements);
        }

        // GET: Supplements/Details/5
        public async Task<IActionResult> Details(string id)
        {
            try
            {
                var supplement = await _supplementService.GetSupplementByIdAsync(id);
                if (supplement == null)
                {
                    TempData["Error"] = "الحاقیه مورد نظر یافت نشد";
                    return RedirectToAction("Index", "Contracts");
                }

                return View(supplement);
            }
            catch(Exception ex)
            {
                TempData["Error"] = "خطا در دریافت اطلاعات الحاقیه";
                return RedirectToAction("Index", "Contracts");
            }

        }

        // GET: Supplements/Create
        public async Task<IActionResult> Create(string contractId,CancellationToken ct)
        {
            try
            {
                var contract = await _contractService.GetContractByIdAsync(contractId, ct);
                //if (contract==null)
                //{
                //    TempData["Error"] = "قرارداد مورد نظر یافت نشد.";
                //    return RedirectToAction("Index", "Contracts");
                //}

                //ViewBag.ContractId = contractId;
                //ViewBag.ContractNumber = contract.ContractNumber;
                //ViewBag.ContractTitle = contract.Title;
                //ViewBag.AuthorId = GetCurrentUserId();
                //var supplement = new Supplement
                //{
                //    ContractId = contractId,
                //    AuthorId = GetCurrentUserId()
                //};

                await PopulateContractsAsync();
                return View();
            }
            catch (Exception ex)
            {
                TempData["Error"] = "خطا در بارگذاری فرم ایجاد الحاقیه";
                return RedirectToAction("Details", "Contracts", new { id = contractId });
            }
            
        }

        // POST: Supplements/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,ContractType,SupplementNumber,SupplementSubject,StartDate,EndDate,SupplementPeriod,DescriptionOfSupplementPeriod,SupplementCost,SupplementTitle,Description,SymbolName,BondsNumber,BondsPrice,RedemptionPrice,MaintenanceFee,MaturityOfBonds,NominalRate,SupplementFile,AuthorId,ContractId,OldContractsId")] Supplement supplement, IFormFile? supplementFile, CancellationToken ct)
        {
            try
            {
                supplement.AuthorId = GetCurrentUserId();

                if (ModelState.IsValid)
                {
                    var uploadsRoot = Path.Combine(_environment.WebRootPath, "uploads", "contracts");
                    if (!Directory.Exists(uploadsRoot))
                        Directory.CreateDirectory(uploadsRoot);

                    if (supplementFile != null && supplementFile.Length > 0)
                    {
                        string uniqueFileName = Guid.NewGuid().ToString() + Path.GetExtension(supplementFile.FileName);
                        string filePath = Path.Combine(uploadsRoot, uniqueFileName);

                        using (var stream = new FileStream(filePath, FileMode.Create))
                        {
                            await supplementFile.CopyToAsync(stream);
                        }

                        supplement.SupplementFile = uniqueFileName;
                       
                    }


                    await _supplementService.CreateSupplementAsync(supplement, ct);

                    TempData["Success"] = "الحاقیه با موفقیت ایجاد شد";

                    // تعیین مسیر بازگشت بسته به نوع قرارداد
                    if (!string.IsNullOrEmpty(supplement.OldContractsId))
                        return RedirectToAction("OldDetails", "Contracts", new { id = supplement.OldContractsId });

                    return RedirectToAction("Details", "Contracts", new { id = supplement.ContractId });
                }

                await PopulateContractsAsync();
                return View(supplement);
            }
            catch (Exception)
            {
                TempData["Error"] = "خطا در ایجاد الحاقیه";
                await PopulateContractsAsync();
                return View(supplement);
            }
        }

        //public async Task<IActionResult> Create([Bind("Id,ContractType,SupplementId,SupplementSubject,StartDate,EndDate,SupplementPeriod,DescriptionOfSupplementPeriod,SupplementCost,SupplementTitle,Description,SymbolName,BondsNumber,BondsPrice,RedemptionPrice,MaintenanceFee,MaturityOfBonds,NominalRate,SupplementFile,AuthorId,ContractId")] Supplement supplement,CancellationToken ct)
        //{

        //    try
        //    {
        //        supplement.AuthorId = GetCurrentUserId();

        //        if (ModelState.IsValid)
        //        {
        //             await _supplementService.CreateSupplementAsync(supplement);

        //            TempData["Success"] = "الحاقیه با موفقیت ایجاد شد";
        //            if (!string.IsNullOrEmpty(supplement.OldContractsId))
        //                return RedirectToAction("OldDetails", "Contracts", new { id = supplement.OldContractsId });

        //            return RedirectToAction("Details", "Contracts", new { id = supplement.ContractId });



        //        }

        //        var contract=await _contractService.GetContractByIdAsync(supplement.ContractId);
        //        ViewBag.ContractTitle = contract.Title;
        //        ViewBag.ContractNumber = contract.ContractNumber;
        //        ViewData["AuthorId"] = GetCurrentUserId();

        //        return View(supplement);
        //    }
        //    catch (Exception ex)
        //    {
        //        TempData["Error"] = "خطا در ایجاد الحاقیه";

        //        var contract = await _contractService.GetContractByIdAsync(supplement.ContractId);
        //        ViewBag.ContractTitle = contract.Title;
        //        ViewBag.ContractNumber = contract.ContractNumber;

        //        return View(supplement);
        //    }

        //}

        // GET: Supplements/Edit/5
        public async Task<IActionResult> Edit(string id)
        {
            try
            {
                var supplement=await _supplementService.GetSupplementByIdAsync(id);
                if (supplement == null)
                {
                    TempData["Error"] = "الحاقیه مورد نظر یافت نشد";
                    return RedirectToAction("Index", "Contracts");
                }

                var contract = await _contractService.GetContractByIdAsync(supplement.ContractId);
                ViewBag.ContractTitle = contract.Title;
                ViewBag.ContractNumber = contract.ContractNumber;
                ViewData["AuthorId"] = GetCurrentUserId();

                return View(supplement);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "خطا در بارگذاری فرم ویرایش";
                return RedirectToAction("Index", "Contracts");
            }
           
        }

        // POST: Supplements/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(string id, [Bind("Id,ContractType,SupplementId,SupplementSubject,StartDate,EndDate,SupplementPeriod,DescriptionOfSupplementPeriod,SupplementCost,SupplementTitle,Description,SymbolName,BondsNumber,BondsPrice,RedemptionPrice,MaintenanceFee,MaturityOfBonds,NominalRate,SupplementFile,AuthorId,ContractId")] Supplement supplement,CancellationToken ct)
        {
            try
            {
                if (id != supplement.Id)
                {
                    TempData["Error"] = "شناسه الحاقیه نامعتبر است";
                    return RedirectToAction("Index", "Contracts");
                }

                var existingSupplement = await _supplementService.GetSupplementByIdAsync(id);

                supplement.AuthorId = existingSupplement.AuthorId;
                if (ModelState.IsValid)
                {
                     await _supplementService.UpdateSupplementAsync(supplement, ct);

                    TempData["Success"] = "الحاقیه با موفقیت ویرایش شد";
                    return RedirectToAction("Details", "Contracts", new { id = supplement.ContractId });
                }

                var contract = await _contractService.GetContractByIdAsync(supplement.ContractId, ct);

                ViewBag.ContractNumber = contract.ContractNumber;
                ViewBag.ContractTitle = contract.Title;

                return View(supplement);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "خطا در ویرایش الحاقیه";

                var contract = await _contractService.GetContractByIdAsync(supplement.ContractId);
                ViewBag.ContractTitle = contract.Title;
                ViewBag.ContractNumber = contract.ContractNumber;
                ViewData["AuthorId"] = GetCurrentUserId();

                return View(supplement);
            }
            

           
        }

        // GET: Supplements/Delete/5
        public async Task<IActionResult> Delete(string id,CancellationToken ct)
        {
            if (id == null)
            {
                return NotFound();
            }

            var supplement = await _supplementService.GetSupplementByIdAsync(id, ct);
            if (supplement == null)
            {
                TempData["Error"] = "الحاقیه مورد نظر یافت نشد";
                return NotFound();
            }

            return View(supplement);
        }

        // POST: Supplements/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(string id, CancellationToken ct)
        {
            try
            {
                var supplement = await _supplementService.GetSupplementByIdAsync(id, ct);
                if(supplement == null)
            {
                    TempData["Error"] = "الحاقیه مورد نظر یافت نشد";
                    return RedirectToAction("Index", "Contracts");
                }

                var contractId=supplement.ContractId;
                var result=await _supplementService.DeleteSupplementAsync(id, ct);
                if (result)
                {
                    TempData["Success"] = "الحاقیه با موفقیت حذف شد";
                }
                else
                {
                    TempData["Error"] = "خطا در حذف الحاقیه";
                }

                return RedirectToAction("Details", "Contracts", new { id = contractId });
            }
            catch (Exception ex)
            {
                TempData["Error"] = "خطا در حذف الحاقیه";
                return RedirectToAction("Index", "Contracts");
            }

        }



        [HttpGet]
        public async Task<IActionResult> SearchContracts(string searchTerm, int page = 1, int pageSize = 10, CancellationToken ct = default)
        {
            try
            {
                var combinedContracts = await _contractService.GetCombinedContractsAsync(searchTerm, pageNumber: page, pageSize: pageSize, ct: ct);

                var results = combinedContracts.Items.Select(c => new
                {
                    id = c.Id,
                    title = $"{c.Title} ({(c.SourceType == "Old" ? "قدیمی" : "جدید")})",
                    contractNumber = c.ContractNumber,
                    sourceType = c.SourceType,
                    text = $"{c.ContractNumber} - {c.Title} ({(c.SourceType == "Old" ? "قدیمی" : "جدید")})"
                }).ToList();

                return Json(new
                {
                    results = results,
                    totalCount = combinedContracts.TotalCount
                });

                //var contracts = await _contractService.SearchContractsAsync(searchTerm, page, pageSize, ct);

                //var results = contracts.Select(c => new
                //{
                //    id = c.Id,
                //    title = c.Title,
                //    contractNumber = c.ContractNumber,
                //    text = $"{c.ContractNumber} - {c.Title}"
                //}).ToList();

                //return Json(new
                //{
                //    results = results,
                //    totalCount = contracts.Count
                //});
            }
            catch (Exception ex)
            {
                // Log error
                return Json(new { results = new List<object>(), totalCount = 0 });
            }
        }




        private async Task PopulateContractsAsync(string? selectedId = null, CancellationToken ct = default)
        {
            var contracts = await _contractService.GetAllContractsAsync(ct);
            ViewData["ContractId"] = new SelectList(contracts, "Id", "Title", selectedId);
        }

        private string GetCurrentUserId()
        {
            return User.FindFirstValue(ClaimTypes.NameIdentifier);
        }
    }
}
