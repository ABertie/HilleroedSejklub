
public class ClubEventRegistration
{
    public Member Member;
    public int ClubEventId; 

    public ClubEventRegistration(Member member,int clubEventId)
    {
        Member = member;
        ClubEventId = clubEventId; 
    }
   
    public override string ToString()
    {
        return $$"""
            Member: {{Member}}
            Event Id: {{ClubEventId}}

            """;
    }



}
