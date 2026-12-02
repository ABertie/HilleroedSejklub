using System;
using System.Collections.Generic;
using System.Text;


public class MemberRepository
{
    static int NextId = 1;
    private Dictionary<int, Member> repository = new Dictionary<int, Member>();

    public Member Add(Member member)
    {
        repository.Add(NextId++, member);
        return member;
    }

    //public Member Update();
    















}

