namespace HillerødSejklubLib
{
    public class BoatRepository
    {
        static int nextId = 1;
        private Dictionary<int, Boat> repository = [];

        public BoatRepository() {}

        public Boat Add(Boat boat)
        {
            //Boat Boat = new(nextId++, boat.Name, boat.Type, boat.Model, boat.Engine, boat.YearOfManufacture, boat.Length, boat.Width, boat.Weight);
            boat.Id = nextId++;
            repository.Add(boat.Id, boat); 
            return boat;
        }

        public Boat Get(int id)
        {
            return repository[id];
        }

        public List<Boat> GetAll()
        {
            List<Boat> list = [];
            foreach (Boat boat in repository.Values)
                list.Add(boat);
           
            return list;
        }

        public Boat Update(int id, Boat newBoat)
        {
            repository[id] = newBoat;
            return newBoat;
        }

        public Boat Delete(int id)
        {
            Boat boat = repository[id];
            repository.Remove(id);
            return boat;
        }
    }
}
