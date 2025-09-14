using UrlShortener.BAL.Interfaces;
using UrlShortener.DAL.Interfaces;
using UrlShortener.BAL.Models;
using UrlShortener.DAL.Models;

namespace UrlShortener.BAL.Services
{
    public class UrlService : IUrlService
    {
        private readonly IUrlRepository repository;

        public UrlService(IUrlRepository repository)
        {
            this.repository = repository;
        }

        public async Task CreateAsync(UrlModel model)
        {
            var entity = new UrlEntity()
            {
                Id = 0,
                OriginalUrl = model.OriginalUrl,
                ShortedUrl = model.ShortedUrl,
            };
            await repository.AddEntityAsync(entity);
        }

        public async Task DeleteByIdAsync(int id)
        {
            await repository.DeleteEntityByIdAsync(id);
        }

        public IEnumerable<UrlModel> GetAllModels()
        {
            var enities = repository.GetAllEntities();
            var models = new List<UrlModel>();
            foreach (var entity in enities)
            {
                var model = new UrlModel()
                {
                    Id = entity.Id,
                    OriginalUrl = entity.OriginalUrl,
                    ShortedUrl = entity.ShortedUrl,
                };
                models.Add(model);
            }
            return models;
        }

        public async Task<UrlModel> GetByIdAsync(int id)
        {
            var entity = await repository.GetByIdEntityAsync(id);
            var model = new UrlModel()
            {
                Id = entity.Id,
                OriginalUrl = entity.OriginalUrl,
                ShortedUrl = entity.ShortedUrl,
            };
            return model;
        }
    }
}
