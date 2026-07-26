

//დავალება 2

//class Program
//{
//    static void ShowCurrentTime()
//    {
//        Console.WriteLine("Current Time: " + DateTime.Now.ToLongTimeString());
//    }

//    static void ShowCurrentDate()
//    {
//        Console.WriteLine("Current Date: " + DateTime.Now.ToShortDateString());
//    }

//    static void ShowCurrentDay()
//    {
//        Console.WriteLine("Current Day: " + DateTime.Now.DayOfWeek);
//    }

//    static double TriangleArea(double b, double h)
//    {
//        return (b * h) / 2;
//    }

//    static double RectangleArea(double width, double height)
//    {
//        return width * height;
//    }

//    static void Main()
//    {
//        Action showTime = ShowCurrentTime;
//        Action showDate = ShowCurrentDate;
//        Action showDay = ShowCurrentDay;

//        showTime();
//        showDate();
//        showDay();

//        Console.WriteLine();

//        Func<double, double, double> triangle = TriangleArea;
//        Func<double, double, double> rectangle = RectangleArea;

//        double triangleArea = triangle(10, 5);
//        double rectangleArea = rectangle(8, 4);

//        Console.WriteLine("Triangle Area: " + triangleArea);
//        Console.WriteLine("Rectangle Area: " + rectangleArea);

//        Console.WriteLine();

//        Predicate<double> isPositive = area => area > 0;

//        Console.WriteLine("Triangle area is positive: " + isPositive(triangleArea));
//        Console.WriteLine("Rectangle area is positive: " + isPositive(rectangleArea));
//    }
//}



//-----------------------------------------------------------------------------------------

//დავალება 3 



//class CreditCard
//{
//    public string CardNumber { get; set; }
//    public string FullName { get; set; }
//    public string ExpiryDate { get; set; }
//    public string PinCode { get; private set; }
//    public decimal CreditLimit { get; set; }
//    public decimal Balance { get; private set; }

//    public event Action<string>? MoneyTransferred;
//    public event Action<string>? MoneyWithdrawn;
//    public event Action<string>? CreditStarted;
//    public event Action<string>? LimitReached;
//    public event Action<string>? PinChanged;

//    public CreditCard(string cardNumber, string fullName, string expiryDate, string pinCode, decimal creditLimit, decimal balance)
//    {
//        CardNumber = cardNumber;
//        FullName = fullName;
//        ExpiryDate = expiryDate;
//        PinCode = pinCode;
//        CreditLimit = creditLimit;
//        Balance = balance;
//    }

//    public void Transfer(decimal amount)
//    {
//        Balance += amount;
//        MoneyTransferred?.Invoke($"Tanxis shetana: {amount}");
//    }

//    public void Withdraw(decimal amount)
//    {
//        if (amount <= Balance)
//        {
//            Balance -= amount;
//            MoneyWithdrawn?.Invoke($"Tanxis gamotana: {amount}");
//        }
//        else if (amount <= Balance + CreditLimit)
//        {
//            decimal creditUsed = amount - Balance;
//            Balance = 0;
//            CreditLimit -= creditUsed;

//            CreditStarted?.Invoke("Sakredito tanxis gamoyeneba daiwyo.");

//            if (CreditLimit == 0)
//            {
//                LimitReached?.Invoke("Sakredito limiti miaghtsia.");
//            }

//            MoneyWithdrawn?.Invoke($"Tanxis gamotana: {amount}");
//        }
//        else
//        {
//            Console.WriteLine("Ar aris sakmarisi tanxa.");
//        }
//    }

//    public void ChangePin(string newPin)
//    {
//        PinCode = newPin;
//        PinChanged?.Invoke("PIN kodi sheicvala.");
//    }
//}

//class Program
//{
//    static void Main()
//    {
//        CreditCard card = new CreditCard(
//            "1234567890123456",
//            "John Smith",
//            "12/28",
//            "1234",
//            1000,
//            500);

//        card.MoneyTransferred += message => Console.WriteLine(message);
//        card.MoneyWithdrawn += message => Console.WriteLine(message);
//        card.CreditStarted += message => Console.WriteLine(message);
//        card.LimitReached += message => Console.WriteLine(message);
//        card.PinChanged += message => Console.WriteLine(message);

//        card.Transfer(200);
//        card.Withdraw(300);
//        card.Withdraw(1400);
//        card.ChangePin("5678");
//    }
//}



