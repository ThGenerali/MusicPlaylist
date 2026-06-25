List<string> bandList = new List<string>();

void PrintWelcomeMessage()
{
    //This @(verbatim literal) let us write the way as we can see
    Console.WriteLine(@"
       
█▀ █▀█ █░█ █▄░█ █▀▄ █▀   █▀▀ █▀█ █▀█ █▀▄
▄█ █▄█ █▄█ █░▀█ █▄▀ ▄█   █▄█ █▄█ █▄█ █▄▀
");
}
void PrintMenuOptions()
{
    Console.WriteLine(@"
What would you like to do?

1 to register a band
2 to show all bands
3 to rate a band
4 to show the average of a band
0 to exit");

    Console.Write("\nPleas select an option: ");
    int ChoosenOption = int.Parse(Console.ReadLine()!); //You use the ! symbol to express that there isnt an null option.

    switch (ChoosenOption)
    {
        case 1:
            Console.Clear();
            BandRegister();
            break;
        case 2:
            Console.Clear();
            ShowAllBands();
            break;
        case 3:
            Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        case 4:
            Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        case 0:
            Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        default:
            Console.WriteLine("Invalid Option");
            break;
    }



    void BandRegister()
    {
        Console.Clear();
        Console.WriteLine("Which band do you want to register?");
        string bandName = Console.ReadLine();
        bandList.Add(bandName);
        Console.WriteLine($"the band {bandName} was registered successfully!");
        Thread.Sleep(2000); //Wait 2 seconds before returning to the menu
        Console.Clear();
        PrintMenuOptions();
    }

    void ShowAllBands()
    {
        Console.Clear();
        Console.WriteLine("List of registered bands:");
        for (int i = 0; i < bandList.Count; i++)
        {
            Console.WriteLine($"Band {i + 1}: {bandList[i]}");
        }
        Console.WriteLine("Press any key to return to the menu...");
        Console.ReadKey();
        Console.Clear();
        PrintMenuOptions();
    }
}
PrintWelcomeMessage();
PrintMenuOptions();