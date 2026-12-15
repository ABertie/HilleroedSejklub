using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Xml.Linq;

 
public class Member
{
#nullable enable
    private string _name;
    private int _age;
    private string _phonenumber;
    private string _email;
    public Address Address;
    public bool BoatLicence;
    private string _roll;

    public int Id { get; set; }

    public string Name
    {
        get { return _name; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name can not be empty or white space");
            _name = value;
        }
    }

    public int Age
    {
        get { return _age; }
        set
        {
            if (value < 15)
                throw new ArgumentException("You must be 15 year old or over to have a membership");
            _age = value;
        }
    }

    public string Phonenumber
    {
        get { return _phonenumber; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Phonenumber can not be empty or white space");
            if (value.Length < 8 || value.Length > 12)
                throw new ArgumentException("Phonenumber must be between 8 and 12");
            _phonenumber = value;
        }
    }

    public string Email
    {
        get { return _email; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Email can not be empty or white space");
            _email = value; 
        }
    }

    public string Roll
    {
        get { return _roll; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Roll can not be empty or white space");
            _roll = value; 
        }
    }
    public Member(string name, int age, string phonenumber, string email, Address address, bool boatlicence, string roll)
    {
     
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
                Member: 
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
