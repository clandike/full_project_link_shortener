namespace UrlShortener.BAL.Interfaces.Basic
{
    public interface IDeleteByIdModel
    {
        Task DeleteByIdAsync(int id);
    }
}
