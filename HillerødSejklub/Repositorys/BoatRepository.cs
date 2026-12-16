using HillerødSejklubLib.Models;

namespace HillerødSejklubLib.Repositorys
{
    public class BoatRepository
    {
        private int nextId = 1;
        private Dictionary<int, Boat> repository = [];

        public BoatRepository() { }

        public Boat Add(Boat boat)
        {
            repository.Add(boat.Id = nextId++, boat);
            return boat;
        }

        public Boat Get(int id)
        {
            if (repository.ContainsKey(id))
                return repository[id];

            throw new Exception($"The boat with id {id} is not found.");
        }

        public List<Boat> GetAll()
        {
            return [.. repository.Values];
        }

        public Boat Update(int id, Boat newBoat)
        {
            if (repository.ContainsKey(id))
            {
                repository[newBoat.Id = id] = newBoat;
                return newBoat;
            }

            throw new Exception($"The boat with id {id} is not found.");
        }

        public Boat Delete(int id)
        {
            if (repository.ContainsKey(id))
            {
                Boat boat = repository[id];
                repository.Remove(id);
                return boat;
            }

            throw new Exception($"The boat with id {id} is not found.");
        }
    }
}
