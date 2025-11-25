using College_Voting_Portal.ServiceInterface;

namespace College_Voting_Portal.Services
{
    public class FileService : IFileService
    {
        private readonly IWebHostEnvironment _environment;

        public FileService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return null;

            // Debug logging
            Console.WriteLine($"WebRootPath: {_environment.WebRootPath}");
            Console.WriteLine($"File name: {file.FileName}, Size: {file.Length}");

            // Create uploads directory if it doesn't exist
            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", folder);
            Console.WriteLine($"Upload path: {uploadsPath}");
            Directory.CreateDirectory(uploadsPath);

            // Generate unique filename
            var fileName = $"{Guid.NewGuid()}_{file.FileName}";
            var filePath = Path.Combine(uploadsPath, fileName);
            Console.WriteLine($"Full file path: {filePath}");

            // Save file
            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            // Verify file was created
            var fileExists = File.Exists(filePath);
            Console.WriteLine($"File created successfully: {fileExists}");

            // Return relative path
            var relativePath = $"/uploads/{folder}/{fileName}";
            Console.WriteLine($"Returning relative path: {relativePath}");
            return relativePath;
        }

        public void DeleteImage(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath))
                return;

            var fullPath = Path.Combine(_environment.WebRootPath, imagePath.TrimStart('/'));
            if (File.Exists(fullPath))
            {
                File.Delete(fullPath);
            }
        }
    }
}