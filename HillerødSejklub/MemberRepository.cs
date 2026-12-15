public class MemberRepository
{
    private int NextId = 1;
    private Dictionary<int, Member> repository = new Dictionary<int, Member>();

    public Member Add(Member member)
    {
        member.Id = NextId++;
        repository.Add(member.Id, member);
        return member;
    }

    public Member Update(int id, Member newMember)
    {
        if (repository.ContainsKey(id))
        {
            repository[id] = newMember;
            return newMember;
        }
        throw new ArgumentException("The member you are trying to opdate does not exict");
    }

    public List<Member> GetAll()
    {
        // .. Samme som at skrive -> forech => add to new list 
        return [.. repository.Values];
    }

    public Member Get(int id)
    {
        if (repository.ContainsKey(id))
        {
            return repository[id];
        }
        throw new ArgumentException("The member you are trying to get does not exict");
    }

    public Member Delete(int id)
    {
        if (repository.ContainsKey(id))
        {
            Member member = repository[id];
            repository.Remove(id);
            return member;
        }
        throw new ArgumentException("The member you are trying to delete does not exict");
    }

}
