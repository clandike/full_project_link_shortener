namespace UrlShortener.DAL.Interfaces.Basic
{
    public interface IDeleteById
    {
        Task DeleteEntityByIdAsync(int id);
    }
}
