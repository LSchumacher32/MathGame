var random = new Random();
var date = DateTime.Now;
var history = new List<string>();

string name = GetName();

bool running = true;
while (running)
{
    running = Menu(name);
}

bool Menu(string name)
{
    Console.WriteLine("---------------------------------------------------");
    Console.WriteLine($"Hello {name}. It's {date.DayOfWeek}. This is your math's game.");
    Console.WriteLine(@"What game would you like to play today? Choose from the options below:

A - Addition
S - Subtraction
M - Multiplication
D - Division
H - History
Q - Quit the game");
    Console.WriteLine("---------------------------------------------------");

    var gameSelected = Console.ReadLine()?.Trim().ToLower();

    switch (gameSelected)
    {
        case "a":
            PlayGame('+', "Addition");
            break;
        case "s":
            PlayGame('-', "Subtraction");
            break;
        case "m":
            PlayGame('*', "Multiplication");
            break;
        case "d":
            PlayGame('/', "Division");
            break;
        case "h":
            ShowHistory();
            break;
        case "q":
            Console.WriteLine("You have selected to quit the game. Goodbye!");
            return false;
        default:
            Console.WriteLine("Invalid selection. Please choose a valid option.");
            break;
    }
    return true;
}

string GetName()
{
    Console.WriteLine("Please type your name:");
    string? input = Console.ReadLine();
    while (string.IsNullOrWhiteSpace(input))
    {
        Console.WriteLine("Name can't be empty. Please type your name:");
        input = Console.ReadLine();
    }
    return input.Trim();
}

int GetNumber()
{
    int number;
    while (!int.TryParse(Console.ReadLine(), out number))
    {
        Console.WriteLine("Please enter a valid whole number:");
    }
    return number;
}

int ChooseDifficulty(out string difficultyName)
{
    while (true)
    {
        Console.WriteLine(@"Choose a difficulty:
E - Easy   (numbers up to 100)
M - Medium (numbers up to 500)
H - Hard   (numbers up to 1000)");

        switch (Console.ReadLine()?.Trim().ToLower())
        {
            case "e": difficultyName = "Easy"; return 100;
            case "m": difficultyName = "Medium"; return 500;
            case "h": difficultyName = "Hard"; return 1000;
            default: Console.WriteLine("Invalid difficulty."); break;
        }
    }
}

int ChooseRounds()
{
    Console.WriteLine("How many questions would you like to answer? (1-50)");
    int rounds = GetNumber();
    while (rounds < 1 || rounds > 50)
    {
        Console.WriteLine("Please enter a number between 1 and 50:");
        rounds = GetNumber();
    }
    return rounds;
}

void PlayGame(char op, string gameName)
{
    Console.WriteLine($"You have selected {gameName}. Let's play!");

    int max = ChooseDifficulty(out string difficultyName);
    int rounds = ChooseRounds();
    int score = 0;

    for (int i = 1; i <= rounds; i++)
    {
        var (first, second) = CreateNumbers(op, max);
        int correct = Calculate(first, second, op);

        Console.WriteLine($"Question {i}/{rounds}: {first} {op} {second}");
        int answer = GetNumber();

        if (answer == correct)
        {
            Console.WriteLine("Correct answer!");
            score++;
        }
        else
        {
            Console.WriteLine($"Incorrect answer. The correct answer is {correct}");
        }
    }

    Console.WriteLine($"Your final score is {score} out of {rounds}.");
    history.Add($"{DateTime.Now:dd.MM.yyyy HH:mm} | {gameName} | {difficultyName} | {score}/{rounds}");
}

(int, int) CreateNumbers(char op, int max)
{
    int first, second;

    switch (op)
    {
        case '+':
            first = random.Next(1, max);
            second = random.Next(1, max - first + 1);
            break;
        case '-':
            first = random.Next(1, max + 1);
            second = random.Next(1, first + 1);
            break;
        case '*':
            int limit = (int)Math.Sqrt(max);
            first = random.Next(2, limit + 1);
            second = random.Next(1, max / first + 1);
            break;
        default:
            second = random.Next(2, (int)Math.Sqrt(max) + 1);
            int quotient = random.Next(1, max / second + 1);
            first = second * quotient;
            break;
    }

    return (first, second);
}

int Calculate(int first, int second, char op)
{
    return op switch
    {
        '+' => first + second,
        '-' => first - second,
        '*' => first * second,
        '/' => first / second,
        _ => throw new ArgumentException("Unknown operator")
    };
}

void ShowHistory()
{
    Console.WriteLine("----------------- History -----------------");
    if (history.Count == 0)
    {
        Console.WriteLine("No games played yet.");
    }
    else
    {
        foreach (var entry in history)
        {
            Console.WriteLine(entry);
        }
    }
}