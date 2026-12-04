public class MemberRepository
{
    static int NextId = 1;
    private Dictionary<int, Member> repository = new Dictionary<int, Member>();

    public Member Add(Member member)
    {
        repository.Add(NextId++, member);
        return member;
    }

    public Member Update(int key, Member newMember)
    {
        if (repository.ContainsKey(key))
        {
            repository[key] = newMember;
            return newMember;
        }
        throw new ArgumentException("The member you are trying to opdate does not exict");
    }

    public void GetAll()
    {
        foreach (var member in repository.Values)
            Console.WriteLine(member);
    }

    public Member Delete(int key)
    {
        if (repository.ContainsKey(key))
        {
            Member member = repository[key];
            repository.Remove(key);
            return member;
        }
        throw new ArgumentException("The member you are trying to delete does not exict");
    }

}
