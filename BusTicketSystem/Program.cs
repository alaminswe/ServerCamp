using BusTicketSystem.Repositories;
using BusTicketSystem.Service;
using BusTicketSystem.Interface.Service;
using BusTicketSystem.Models;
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
            Console.WriteLine("║  7. Book Ticket                      ║");
            Console.WriteLine("║  8. Display User Invoices            ║");
            Console.WriteLine("║  9. Pay Invoice                      ║");
            Console.WriteLine("║ 10. Display User Tickets             ║");
            Console.WriteLine("║ 11. Show Schedule Details            ║");
            Console.WriteLine("║  0. Exit                             ║");
            Console.WriteLine("╚══════════════════════════════════════╝");
            Console.Write("\nChoice: ");

            var choice = Console.ReadLine();
            Console.WriteLine();

            switch (choice)
            {
                case "1":

                    Console.Write("Full Name: ");
                    var fullName = Console.ReadLine()!;

                    Console.Write("Mobile Number: ");
                    var mobile = Console.ReadLine()!;

                    Console.Write("Email: ");
                    var email = Console.ReadLine()!;

                    var user =
                        userService.CreateUser(
                            fullName,
                            mobile,
                            email);

                    Console.WriteLine("\nUser Created Successfully");
                    Console.WriteLine(user);

                    break;

                case "2":

                    var users = userService.GetAllUsers();

                    foreach (var u in users)
                    {
                        Console.WriteLine(u);
                    }

                    break;

                case "3":

                    Console.Write("Coach Number: ");
                    var coachNumber = Console.ReadLine()!;

                    Console.WriteLine("Bus Type");
                    Console.WriteLine("1. Business");
                    Console.WriteLine("2. Economy");

                    var typeChoice = Console.ReadLine();

                    var busType =
                        typeChoice == "1"
                            ? BusType.Business
                            : BusType.Economy;

                    var bus =
                        busService.AddBus(
                            coachNumber,
                            busType);

                    Console.WriteLine("\nBus Created Successfully");
                    Console.WriteLine(bus);

                    break;
                case "4":

                    var buses =
                        busService.GetAllBuses();

                    foreach (var b in buses)
                    {
                        Console.WriteLine(b);
                    }

                    break;

                case "5":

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
                        var schedul =
                            scheduleService.CreateSchedule(
                                departureCity,
                                arrivalCity,
                                departureDateTime,
                                ticketPrice,
                                busId);

                        Console.WriteLine("\nSchedule Created");
                        Console.WriteLine(schedul);
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;

                case "6":

                    var schedules =
                        scheduleService.GetAllSchedule();

                    foreach (var s in schedules)
                    {
                        Console.WriteLine(s);
                    }

                    break;

                case "7":

                    Console.Write("User Id: ");
                    var userId = Console.ReadLine()!;

                    Console.Write("Schedule Id: ");
                    var scheduleId = Console.ReadLine()!;

                    Console.Write("Seat Number: ");
                    var seatNumber = int.Parse(Console.ReadLine()!);

                    try
                    {
                        var ticket = ticketService.BookTicket(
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

                    break;

                case "8":

                    Console.Write("User Id: ");
                    var invoiceUserId = Console.ReadLine()!;

                    var invoices =
                        invoiceService.GetUserInvoices(invoiceUserId);

                    foreach (var invoice in invoices)
                    {
                        Console.WriteLine(invoice);
                    }

                    break;

                case "9":

                    Console.Write("Invoice Id: ");
                    var invoiceId = Console.ReadLine()!;

                    try
                    {
                        invoiceService.PayInvoice(invoiceId);

                        Console.WriteLine(
                            "Invoice paid successfully.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                    }

                    break;

                case "10":

                    Console.Write("User Id: ");
                    var ticketUserId = Console.ReadLine()!;

                    var tickets =
                        ticketService.GetUserTickets(ticketUserId);

                    foreach (var ticket in tickets)
                    {
                        Console.WriteLine(ticket);
                    }

                    break;
                case "11":

                    Console.Write("Enter Schedule ID: ");
                    var detailsScheduleId = Console.ReadLine()!;

                    var schedule =
                        scheduleService.GetScheduleById(detailsScheduleId);

                    if (schedule == null)
                    {
                        Console.WriteLine("Schedule not found.");
                        break;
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

                    // Console.WriteLine();
                    // Console.WriteLine("Seat Layout");
                    // Console.WriteLine("[A] = Available   [X] = Booked");
                    // Console.WriteLine();

                    // for (int seat = 1; seat <= schedule.Bus.TotalSeats; seat++)
                    // {
                    //     var status =
                    //         schedule.IsSeatAvailable(seat)
                    //             ? "[A]"
                    //             : "[X]";

                    //     Console.Write($"{status}{seat,2} ");

                    //     if (seat % 4 == 0)
                    //     {
                    //         Console.WriteLine();
                    //     }
                    // }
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

                        Console.WriteLine($"{s1,-8}{s2,-8}    {s3,-8}{s4,-8}");
                    }
                    Console.WriteLine();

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
}