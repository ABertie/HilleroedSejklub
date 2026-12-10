public class ClubEventRepository
{
    static int NextId = 1; 
    public Dictionary<int, ClubEvent> repository = new Dictionary<int, ClubEvent>() ;
    
    public ClubEventRepository(){ }

    public List<ClubEvent> GetFutureEvents()
    {
      
        List<ClubEvent> list = [];
        foreach (ClubEvent clubEvent in repository.Values)
        {
            if (clubEvent.Date > DateTime.Now)
            {
                list.Add(clubEvent);
            }
        }
        if (list.Count == 0)
            throw new InvalidOperationException("There is no future club evnts scheduled");
            
        return list; 
    }


    public ClubEvent Add(ClubEvent clubEvent)
    {
        clubEvent.Id = NextId++;
        repository.Add(clubEvent.Id, clubEvent);
        return clubEvent;
    }

    public ClubEvent Update(int key, ClubEvent newClubEvent)
    {
        if (repository.ContainsKey(key))
        {
            repository[key] = newClubEvent;
            return newClubEvent;
        }
        throw new Exception("The Club Event you are trying to update does not exict");
    }

    public void GetAll()
    {
        foreach (var clubEvent in repository.Values)
            Console.WriteLine(clubEvent);
    }

    public ClubEvent Delete(int key)
    {
        if (repository.ContainsKey(key))
        {
            ClubEvent clubEvent = repository[key];
            repository.Remove(key);
            return clubEvent;
        }
        throw new Exception("The Club Event you are trying to delete does not exict");
    }

    public ClubEvent Get(int key)
    {
        if (repository.ContainsKey(key))
        {
            return repository[key];
        }
        throw new Exception("The Club Event you are trying to find does not exict");
    }








}

