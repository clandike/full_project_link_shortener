using Microsoft.EntityFrameworkCore;
using UrlShortener.DAL.Context;
using UrlShortener.DAL.Interfaces;
using UrlShortener.DAL.Models;

namespace UrlShortener.DAL.Repository
{
    public class UrlDetailsRepository : AbstractRepository, IUrlDetailsRepository
    {
        private readonly UrlDbContext dbContext;
        public UrlDetailsRepository(UrlDbContext context) : base(context)
        {
            this.dbContext = context;
        }

        public async Task AddEntityAsync(UrlDetailsEntity entity)
        {
            await this.dbContext.AddAsync(entity);
            await this.dbContext.SaveChangesAsync();
        }

        public async Task<UrlDetailsEntity> GetByIdEntityAsync(int id)
        {
            var entity = await this.dbContext.UrlDetails.FirstOrDefaultAsync(x => x.UrlId == id);
            return entity!;
        }
    }
}
