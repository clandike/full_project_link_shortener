using UrlShortener.BAL.Interfaces.Basic;
using UrlShortener.BAL.Models;

namespace UrlShortener.BAL.Interfaces
{
    public interface IUrlService : IDeleteByIdModel, ICreateModel<UrlModel>, IGetAllModels<UrlModel>, IGetByIdModel<UrlModel>
    {
    }
}
