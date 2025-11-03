using DataAccess.Data;
using DataAccess.Models;

namespace Contract.Services
{
    public interface IFileService
    {
        Task<ContractAttachment> SaveAttachmentAsync(IFormFile file, string contractId, string description = null);
        Task<bool> DeleteAttachmentAsync(int attachmentId);
        Task<ContractAttachment> GetAttachmentAsync(int attachmentId);
        string GetFilePath(ContractAttachment attachment);
    }


    public class FileService : IFileService
    {
        private readonly AppDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private const string UploadsFolder = "uploads";

        public FileService(AppDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public async Task<ContractAttachment> SaveAttachmentAsync(IFormFile file, string contractId, string description = null)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("فایل معتبر نیست");

            // ایجاد پوشه آپلود اگر وجود ندارد
            var uploadsPath = Path.Combine(_environment.WebRootPath, UploadsFolder);
            if (!Directory.Exists(uploadsPath))
                Directory.CreateDirectory(uploadsPath);

            // تولید نام فایل منحصر به فرد
            var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
            var filePath = Path.Combine(uploadsPath, fileName);

            // ذخیره فایل
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // ایجاد رکورد پیوست
            var attachment = new ContractAttachment
            {
                ContractId = contractId,
                FileName = fileName,
                OriginalFileName = file.FileName,
                FileType = Path.GetExtension(file.FileName),
                FileSize = file.Length,
                Description = description,
                UploadDate = DateTime.Now
            };

            _context.ContractAttachments.Add(attachment);
            await _context.SaveChangesAsync();

            return attachment;
        }

        public async Task<bool> DeleteAttachmentAsync(int attachmentId)
        {
            var attachment = await _context.ContractAttachments.FindAsync(attachmentId);
            if (attachment == null)
                return false;

            // حذف فایل فیزیکی
            var filePath = GetFilePath(attachment);
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
            }

            // حذف از دیتابیس
            _context.ContractAttachments.Remove(attachment);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<ContractAttachment> GetAttachmentAsync(int attachmentId)
        {
            return await _context.ContractAttachments.FindAsync(attachmentId);
        }

        public string GetFilePath(ContractAttachment attachment)
        {
            return Path.Combine(_environment.WebRootPath, UploadsFolder, attachment.FileName);
        }



    }
}
