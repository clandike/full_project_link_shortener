using UrlShortener.BAL.Interfaces.Basic;
using UrlShortener.BAL.Models;

namespace UrlShortener.BAL.Interfaces
{
    public interface IUrlDetailsService : ICreateModel<UrlDetailsModel>, IGetByIdModel<UrlDetailsModel>
    {
    }
}
