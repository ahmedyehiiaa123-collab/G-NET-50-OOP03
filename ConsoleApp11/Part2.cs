
class Ticket
{
    private static int counter = 0;

    public string MovieName { get; set; }

    private decimal price;
    public decimal Price
    {
        get { return price; }
        set
        {
            if (value > 0)
                price = value;
        }
    }

    public int TicketId { get; }

    public Ticket(string movieName, decimal price)
    {
        MovieName = movieName;
        Price = price;
        TicketId = ++counter;
    }

    public decimal PriceAfterTax
    {
        get { return Price * 1.14m; }
    }

    public static int GetTotalTickets()
    {
        return counter;
    }

    public override string ToString()
    {
        return $"Ticket #{TicketId} | {MovieName} | Price: {Price} EGP | After Tax: {PriceAfterTax:F2} EGP";
    }
}



class StandardTicket : Ticket
{
    public string SeatNumber { get; set; }

    public StandardTicket(string movie, decimal price, string seat)
        : base(movie, price)
    {
        SeatNumber = seat;
    }

    public override string ToString()
    {
        return base.ToString() + $" | Seat: {SeatNumber}";
    }
}



class VIPTicket : Ticket
{
    public bool LoungeAccess { get; set; }
    public decimal ServiceFee { get; set; } = 50;

    public VIPTicket(string movie, decimal price, bool lounge)
        : base(movie, price)
    {
        LoungeAccess = lounge;
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | Lounge: {(LoungeAccess ? "Yes" : "No")} | Service Fee: {ServiceFee} EGP";
    }
}



class IMAXTicket : Ticket
{
    public bool Is3D { get; set; }

    public IMAXTicket(string movie, decimal price, bool is3D)
        : base(movie, price)
    {
        Is3D = is3D;

        if (Is3D)
            Price += 30;
    }

    public override string ToString()
    {
        return base.ToString() +
               $" | IMAX 3D: {(Is3D ? "Yes" : "No")}";
    }
}


class Projector
{
    public void Start()
    {
        Console.WriteLine("Projector started.");
    }

    public void Stop()
    {
        Console.WriteLine("Projector stopped.");
    }
}


class Cinema
{
    public string CinemaName { get; set; }

    private Ticket[] tickets = new Ticket[20];

    private Projector projector = new Projector();

    public Cinema(string name)
    {
        CinemaName = name;
    }

    public void OpenCinema()
    {
        Console.WriteLine("========= Cinema Opened =========");
        projector.Start();
    }

    public void CloseCinema()
    {
        Console.WriteLine("\n========= Cinema Closed =========");
        projector.Stop();
    }

    public void AddTicket(Ticket t)
    {
        for (int i = 0; i < tickets.Length; i++)
        {
            if (tickets[i] == null)
            {
                tickets[i] = t;
                break;
            }
        }
    }

    public void PrintAllTickets()
    {
        Console.WriteLine("\n========= All Tickets =========");

        foreach (Ticket t in tickets)
        {
            if (t != null)
                Console.WriteLine(t);
        }

        Console.WriteLine("\n========= Statistics =========");
        Console.WriteLine("Total Tickets Created: " + Ticket.GetTotalTickets());
    }
}



class Program
{
    static void Main()
    {
        Cinema cinema = new Cinema("CinemaX");

        cinema.OpenCinema();

        Ticket t1 = new StandardTicket("Inception", 120, "A-5");
        Ticket t2 = new VIPTicket("Avengers", 200, true);
        Ticket t3 = new IMAXTicket("Dune", 180, false);

        cinema.AddTicket(t1);
        cinema.AddTicket(t2);
        cinema.AddTicket(t3);

        cinema.PrintAllTickets();

        cinema.CloseCinema();
    }
}
