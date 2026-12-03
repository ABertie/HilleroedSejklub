using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;


public class Member
{
    public string Name;
    public string Phonenumber;
    public string Email;
    public Address Address;
    public string BoatLicence;


    public Member(string name, string phonenumber, string email, Address address, string boatlicence)
    {
        Name = name;
        Phonenumber = phonenumber;
        Email = email;
        Address = address;
        BoatLicence = boatlicence;
    }

    public override string ToString()
    {
        return $$"""
                Memeber: 
                    Name: {{Name}}
                    Phonenumber: {{Phonenumber}}
                    Email: {{Email}}
                    Address: {{Address}}
                    BoatLicence: {{BoatLicence}}

                """;
    }




}

