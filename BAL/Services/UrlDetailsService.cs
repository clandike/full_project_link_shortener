using UrlShortener.BAL.Interfaces;
using UrlShortener.BAL.Models;
using UrlShortener.DAL.Interfaces;
using UrlShortener.DAL.Models;

namespace UrlShortener.BAL.Services
{
    public class UrlDetailsService : IUrlDetailsService
    {
        private readonly IUrlDetailsRepository urlDetailsRepository;

        public UrlDetailsService(IUrlDetailsRepository urlRepositiory)
        {
            this.urlDetailsRepository = urlRepositiory;
        }

        public async Task CreateAsync(UrlDetailsModel model)
        {
            var entity = new UrlDetailsEntity()
            {
                UrlId = model.UrlId,
                CreatedBy = model.CreatedBy,
            };
            await urlDetailsRepository.AddEntityAsync(entity);
        }

        public async Task<UrlDetailsModel> GetByIdAsync(int id)
        {
            var entity = await urlDetailsRepository.GetByIdEntityAsync(id);
            var model = new UrlDetailsModel()
            {
                UrlId = entity.UrlId,
                CreatedBy = entity.CreatedBy,
                ClickCount = entity.ClickCount,
                CreatedAt = entity.CreatedAt,
            };

            return model;
        }
    }
}
