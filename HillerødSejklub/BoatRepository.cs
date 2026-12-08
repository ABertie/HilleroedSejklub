namespace HillerødSejklubLib
{
    public class BoatRepository
    {
        static int nextId = 1;
        private Dictionary<int, Boat> repository = [];

        public BoatRepository() {}

        public Boat Add(Boat boat)
        {
            repository.Add(boat.Id = nextId++, boat); 
            return boat;
        }

        public Boat Get(int id)
        {
            if (!repository.ContainsKey(id))
                throw new Exception($"The boat with id {id} is not found.");

            return repository[id];
        }

        public List<Boat> GetAll()
        {     
            return [.. repository.Values];
        }

        public Boat Update(int id, Boat newBoat)
        {
            if (!repository.ContainsKey(id))
                throw new Exception($"The boat with id {id} is not found.");

            repository[newBoat.Id = id] = newBoat;
            return newBoat;
        }

        public Boat Delete(int id)
        {
            if (!repository.ContainsKey(id))
                throw new Exception($"The boat with id {id} is not found.");

            Boat boat = repository[id];
            repository.Remove(id);
            return boat;
        }
    }
}
