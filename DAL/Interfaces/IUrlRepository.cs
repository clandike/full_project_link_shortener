using UrlShortener.DAL.Interfaces.Basic;
using UrlShortener.DAL.Models;

namespace UrlShortener.DAL.Interfaces
{
    public interface IUrlRepository : IDeleteById, IAddEnitity<UrlEntity>, IGetByIdEntity<UrlEntity>, IGetAllEntity<UrlEntity> 
    {
    }
}
