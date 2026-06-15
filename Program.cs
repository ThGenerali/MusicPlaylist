string welcomeMessage = "Welcome to Sounds Good!";
void printWelcomeMessage()
{
    //This @(verbatim literal) let us write the way as we can see
    Console.WriteLine(@"
       
█▀ █▀█ █░█ █▄░█ █▀▄ █▀   █▀▀ █▀█ █▀█ █▀▄
▄█ █▄█ █▄█ █░▀█ █▄▀ ▄█   █▄█ █▄█ █▄█ █▄▀
");
    Console.WriteLine(welcomeMessage);
}
void printMenuOptions()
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
    
    switch(ChoosenOption)
    {
        case 1: Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        case 2: Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        case 3: Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        case 4: Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        case 0: Console.WriteLine("You choose the option " + ChoosenOption);
            break;
        default: Console.WriteLine("Invalid Option");
            break;
    }
}
printWelcomeMessage();
printMenuOptions();