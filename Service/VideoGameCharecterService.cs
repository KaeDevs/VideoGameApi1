using VideoGameApi.Models;

namespace VideoGameApi.Service
{
    public class VideoGameCharecterService : IVideoGameCharecterService
    {
        static List<Charecter> charecters = new List<Charecter>
        {
            new Charecter{ Id = 1, Game="Mario", Name="Mario", Role="MC"},
            new Charecter{ Id = 2, Game="Mario", Name="Luigi", Role="MC fried"},
            new Charecter{ Id = 3, Game="Mario", Name="Peach", Role="Queen"},
        };
        public Task<Charecter> AddCharecterAsync(Charecter charecter)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteCharecterAsync(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<Charecter?> GetCharecterByIDAsync(int id)
        {
            var result = charecters.FirstOrDefault(c => c.Id == id);

            return await Task.FromResult(result);
        }

        public async Task<List<Charecter>> GetCharectersAsync()
        => await Task.FromResult(charecters);

        public Task<bool> UpdateCharecterAsync(int id, Charecter charecter)
        {
            throw new NotImplementedException();
        }
    }
}
