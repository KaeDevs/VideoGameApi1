using VideoGameApi.Models;

namespace VideoGameApi.Service
{
    public interface IVideoGameCharecterService
    {
        Task<List<Charecter>> GetCharectersAsync();

        Task<Charecter?> GetCharecterByIDAsync(int id);

        Task<Charecter> AddCharecterAsync(Charecter charecter);

        Task<bool> UpdateCharecterAsync(int id, Charecter charecter);
        Task<bool> DeleteCharecterAsync(int id);

        

    }
}
