using BusTicketSystem.Repositories;
using BusTicketSystem.Service;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Enums;

namespace BusTicketSystem;

class Program
{
    static void Main(string[] args)
    {
        // Repositories
        var userRepository = new UserRepository();
        var busRepository = new BusRepository();
        var scheduleRepository = new ScheduleRepository();
        var ticketRepository = new TicketRepository();
        var invoiceRepository = new InvoiceRepository();

        // Services
        IIdGenerator idGenerator = new IdGenerator();

        IUserService userService = new UserService(userRepository, idGenerator);

        IBusService busService = new BusService(busRepository, idGenerator);

        IScheduleService scheduleService = new ScheduleService(scheduleRepository, busRepository, idGenerator);

        ITicketService ticketService = new TicketService(ticketRepository, userRepository, scheduleRepository, invoiceRepository, idGenerator);

        IInvoiceService invoiceService = new InvoiceService(invoiceRepository);

        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔══════════════════════════════════════╗");
            Console.WriteLine("║    BUS TICKET BOOKING SYSTEM         ║");
            Console.WriteLine("╠══════════════════════════════════════╣");
            Console.WriteLine("║  1. Create User                      ║");
            Console.WriteLine("║  2. Display All Users                ║");
            Console.WriteLine("║  3. Create Bus                       ║");
            Console.WriteLine("║  4. Display All Buses                ║");
            Console.WriteLine("║  5. Create Schedule                  ║");
            Console.WriteLine("║  6. Display All Schedules            ║");
            Console.WriteLine("║  7. Show Schedule Details            ║");
            Console.WriteLine("║  8. Book Ticket                      ║");
            Console.WriteLine("║  9. Display User Invoices            ║");
            Console.WriteLine("║ 10. Pay Invoice                      ║");
            Console.WriteLine("║ 11. Display User Tickets             ║");
            Console.WriteLine("║  0. Exit                             ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":
                    CreateUser(userService);
                    break;

                case "2":
                    DisplayUsers(userService);
                    break;

                case "3":
                    CreateBus(busService);
                    break;
                case "4":

                    DisplayBuses(busService);
                    break;

                case "5":
                    CreateSchedule(scheduleService);
                    break;

                case "6":
                    DisplaySchedules(scheduleService);
                    break;

                case "7":
                    ShowScheduleDetails(scheduleService);
                    break;

                case "8":
                    BookTicket(ticketService);
                    break;

                case "9":
                    DisplayInvoices(invoiceService);
                    break;

                case "10":
                    PayInvoice(invoiceService);
                    break;
                case "11":
                    DisplayTickets(ticketService);
                    break;

                case "0":
                    Console.WriteLine("Goodbye! 👋");
                    return;

                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.WriteLine("\nPress any key to continue...");
            Console.ReadKey();
        }
    }


    static void CreateUser(IUserService userService)
    {
        Console.Write("Full Name: ");
        var fullName = Console.ReadLine()!;

        Console.Write("Mobile Number: ");
        var mobile = Console.ReadLine()!;

        Console.Write("Email: ");
        var email = Console.ReadLine()!;

        var user = userService.CreateUser(
            fullName,
            mobile,
            email);

        Console.WriteLine("\nUser Created Successfully");
        Console.WriteLine(user);
    }

    static void DisplayUsers(IUserService userService)
    {
        foreach (var user in userService.GetAllUsers())
        {
            Console.WriteLine(user);
        }
    }

    static void CreateBus(IBusService busService)
    {
        Console.Write("Coach Number: ");
        var coachNumber = Console.ReadLine()!;

        Console.WriteLine("Bus Type");
        Console.WriteLine("1. Business");
        Console.WriteLine("2. Economy");

        var choice = Console.ReadLine();

        var busType =
            choice == "1"
                ? BusType.Business
                : BusType.Economy;

        var bus = busService.AddBus(
            coachNumber,
            busType);

        Console.WriteLine("\nBus Created Successfully");
        Console.WriteLine(bus);
    }

    static void DisplayBuses(IBusService busService)
    {
        foreach (var bus in busService.GetAllBuses())
        {
            Console.WriteLine(bus);
        }
    }

    static void CreateSchedule(
        IScheduleService scheduleService)
    {
        Console.Write("Departure City: ");
        var departureCity = Console.ReadLine()!;

        Console.Write("Arrival City: ");
        var arrivalCity = Console.ReadLine()!;

        Console.Write("Departure DateTime (yyyy-MM-dd HH:mm): ");
        var departureDateTime =
            DateTime.Parse(Console.ReadLine()!);

        Console.Write("Ticket Price: ");
        var ticketPrice =
            decimal.Parse(Console.ReadLine()!);

        Console.Write("Bus Id: ");
        var busId = Console.ReadLine()!;

        try
        {
            var schedule =
                scheduleService.CreateSchedule(
                    departureCity,
                    arrivalCity,
                    departureDateTime,
                    ticketPrice,
                    busId);

            Console.WriteLine("\nSchedule Created");
            Console.WriteLine(schedule);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void DisplaySchedules(
        IScheduleService scheduleService)
    {
        foreach (var schedule in scheduleService.GetAllSchedule())
        {
            Console.WriteLine(schedule);
        }
    }

    static void BookTicket(
        ITicketService ticketService)
    {
        Console.Write("User Id: ");
        var userId = Console.ReadLine()!;

        Console.Write("Schedule Id: ");
        var scheduleId = Console.ReadLine()!;

        Console.Write("Seat Number: ");
        var seatNumber =
            int.Parse(Console.ReadLine()!);

        try
        {
            var ticket =
                ticketService.BookTicket(
                    userId,
                    scheduleId,
                    seatNumber);

            Console.WriteLine("\nTicket Booked Successfully");
            Console.WriteLine(ticket);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void DisplayTickets(
        ITicketService ticketService)
    {
        Console.Write("User Id: ");
        var userId = Console.ReadLine()!;

        foreach (var ticket in ticketService.GetUserTickets(userId))
        {
            Console.WriteLine(ticket);
        }
    }

    static void DisplayInvoices(
        IInvoiceService invoiceService)
    {
        Console.Write("User Id: ");
        var userId = Console.ReadLine()!;

        foreach (var invoice in invoiceService.GetUserInvoices(userId))
        {
            Console.WriteLine(invoice);
        }
    }

    static void PayInvoice(
        IInvoiceService invoiceService)
    {
        Console.Write("Invoice Id: ");
        var invoiceId = Console.ReadLine()!;

        try
        {
            invoiceService.PayInvoice(invoiceId);
            Console.WriteLine("Invoice paid successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }
    }

    static void ShowScheduleDetails(
        IScheduleService scheduleService)
    {
        Console.Write("Enter Schedule ID: ");
        var scheduleId = Console.ReadLine()!;

        var schedule =
            scheduleService.GetScheduleById(scheduleId);

        if (schedule == null)
        {
            Console.WriteLine("Schedule not found.");
            return;
        }

        Console.WriteLine("\n════════════════════════════");
        Console.WriteLine("      SCHEDULE DETAILS");
        Console.WriteLine("════════════════════════════");

        Console.WriteLine($"Schedule ID : {schedule.ScheduleId}");
        Console.WriteLine($"Route       : {schedule.DepartureCity} → {schedule.ArrivalCity}");
        Console.WriteLine($"Departure   : {schedule.DepartureDateTime}");
        Console.WriteLine($"Fare        : ৳{schedule.TicketPrice}");

        Console.WriteLine();
        Console.WriteLine("BUS INFORMATION");
        Console.WriteLine($"Bus ID       : {schedule.Bus.BusId}");
        Console.WriteLine($"Coach Number : {schedule.Bus.CoachNumber}");
        Console.WriteLine($"Type         : {schedule.Bus.BusType}");
        Console.WriteLine($"Total Seats  : {schedule.Bus.TotalSeats}");

        Console.WriteLine();
        Console.WriteLine("Seat Layout");
        Console.WriteLine("[A] = Available   [X] = Booked");
        Console.WriteLine();

        for (int seat = 1; seat <= schedule.Bus.TotalSeats; seat += 4)
        {
            string s1 = schedule.IsSeatAvailable(seat)
                ? $"[A]{seat:D2}"
                : $"[X]{seat:D2}";

            string s2 = schedule.IsSeatAvailable(seat + 1)
                ? $"[A]{(seat + 1):D2}"
                : $"[X]{(seat + 1):D2}";

            string s3 = schedule.IsSeatAvailable(seat + 2)
                ? $"[A]{(seat + 2):D2}"
                : $"[X]{(seat + 2):D2}";

            string s4 = schedule.IsSeatAvailable(seat + 3)
                ? $"[A]{(seat + 3):D2}"
                : $"[X]{(seat + 3):D2}";

            Console.WriteLine(
                $"{s1,-8}{s2,-8}    {s3,-8}{s4,-8}");
        }
    }
}