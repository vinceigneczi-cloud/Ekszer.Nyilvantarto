using System;

public class Aru
{
	public Aru() { }
    public int Id { get; set; }
		public string Title { get; set; }
		public string Description { get; set; }
		public decimal Price { get; set; }

	
	
	public Aru(string row)
	{
		string[] adat = row.Split(';');
		Id = int.Parse(adat[0]);
		Title = adat[1];
		Description = adat[2];
		Price = decimal.Parse(adat[3]);
	}

    public Aru(string title, string description, decimal price)
    {
        Title = title;
        Description = description;
        Price = price;
    }


    public override string ToString()
    {
        return $"{Id}: {Title} - {Price} Ft";

    }
}

