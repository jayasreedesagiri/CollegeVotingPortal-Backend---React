namespace College_Voting_Portal.ServiceInterface
{
    public interface IFileService
    {
        Task<string> SaveImageAsync(IFormFile file, string folder);
        void DeleteImage(string imagePath);
    }
}