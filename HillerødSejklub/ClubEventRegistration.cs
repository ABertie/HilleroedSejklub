
public class ClubEventRegistration
{
    public Member Member;
    public int Id ;
    public string Name; 

    public ClubEventRegistration(Member member, int id,string name)
    {
        Member = member;
        Id = id;
        Name = name; 
    }
   
    public override string ToString()
    {
        return $$"""
            Member: {{Member}}
            Event Name: {{Name}}
            Event Id: {{Id}}

            """;
    }



}
