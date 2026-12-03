using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;

//public enum BoatLicence
//{
//    CompetencyCertificate, 
//    SpeedboatCertificate
//}
 
public class Member
{
#nullable enable
    public string Name;
    public int Age;
    public string Phonenumber;
    public string Email;
    public Address Address;
    public bool BoatLicence;
    public string Roll;

    public Member(string name, int age, string phonenumber, string email, Address address, bool boatlicence, string roll)
    {
        ArgumentNullException.ThrowIfNullOrWhiteSpace(name);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(phonenumber);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(email);
        ArgumentNullException.ThrowIfNullOrWhiteSpace(roll);

        if (age > 15)
            throw new ArgumentException("You must be 15 year old or over to have a membership");

        if (phonenumber.Length > 8 || phonenumber.Length < 12)
            throw new ArgumentException("Phonenumber must be between 8 and 12");

        Name = name;
        Age = age;
        Phonenumber = phonenumber;
        Email = email;
        Address = address;
        BoatLicence = boatlicence;
        Roll = roll;
    }

    public override string ToString()
    {
        return $$"""
                Memeber: 
                    Name: {{Name}}
                    Age: {{Age}}
                    Phonenumber: {{Phonenumber}}
                    Email: {{Email}}
                    Address: {{Address}}
                    BoatLicence: {{BoatLicence}}
                    Roll: {{Roll}}

                """;
    }


}
 