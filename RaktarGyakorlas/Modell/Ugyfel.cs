using System;

public class Ugyfel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public string Phone { get; set; }
    public string Address { get; set; }


    public Ugyfel()
    {
    }

    public Ugyfel(string row)
    {
        string[] adatok = row.Split(';');
        Id = int.Parse(adatok[0]);
        Name = adatok[1];
        Email = adatok[2];
        Phone = adatok[3];
        Address = adatok[4];
    }

    public Ugyfel(string name, string email, string phone, string address)
    {
        Name = name;
        Email = email;
        Phone = phone;
        Address = address;
    }

    public override string ToString()
    {
        return $"{Id}: {Name}, {Email}, {Phone}, {Address}";
    }
}