class Program
{

    static void task1()
    {
        int sum = 0;
        Console.Write("enter number for sum press 'ok' foe exit");
        string number = Console.ReadLine();

        while (number != "ok")
        {
            try
            {
                sum += int.Parse(number);
            }
            catch (Exception e)
            {
                Console.WriteLine("enter valid number");
            }
            Console.WriteLine("enter number for sum press 'ok' foe exit");
            number = Console.ReadLine();
        }
        Console.WriteLine("sum:" + sum);

    }
    static void task2()
    {
        Console.WriteLine("enter numbers with comma:");
        String numbers = Console.ReadLine();
        String[] numberArray = numbers.Split(',');
        int max = int.Parse(numberArray[0]);
        foreach (string i in numberArray)
        {
            if (int.Parse(i) > max)
            {
                max = int.Parse(i);
            }
        }
        Console.WriteLine(max);

    }
    static void task3()
    {
        while (true)
        {
            Console.WriteLine("enter the numbers with comma");
            string numbers = Console.ReadLine();

            if (numbers == null)
            {
                Console.WriteLine("enter atleast 5 numbers");
                continue;
            }
            string[] numberArray = numbers.Split(',');
            if (numberArray.Length < 5)
            {
                Console.WriteLine("enter atleast 5 numbers");
                continue;
            }
            try
            {
                int[] splitnumbers = numberArray.Select(p => int.Parse(p)).ToArray();
                Array.Sort(splitnumbers);
                Console.WriteLine("small 3 numbers:{0}, {1}, {2}",
                    splitnumbers[0], splitnumbers[1], splitnumbers[2]);
                break;
            }
            catch
            {
                Console.WriteLine("enter valid numbers");
            }
        }

    }
    static void task4()
    {
        Console.WriteLine("enter numbers with comma:");
        string numbers = Console.ReadLine();

        int[] numberArray = numbers.Split(',').Select(p => int.Parse(p)).ToArray();
        for (int i = 1; i < numberArray.Length; i++)
        {
            for (int j = 0; j < numberArray.Length - i; j++)
            {
                if (numberArray[j] < numberArray[j + 1])
                {
                    int temp = numberArray[j];
                    numberArray[j] = numberArray[j + 1];
                    numberArray[j + 1] = temp;
                }
            }
        }

        foreach (int i in numberArray)
        {
            Console.WriteLine(i);
        }

    }
    static void task5()
    {
        Console.WriteLine("enter birthdate(yyyy-MM-dd):");
        String birthdate = Console.ReadLine();

        try
        {
            DateTime dob = DateTime.ParseExact(birthdate, "yyyy-MM-dd", null);
            DateTime today = DateTime.Today;
            int years = today.Year - dob.Year;
            int months = today.Month - dob.Month;
            int days = today.Day - dob.Day;
            if (days < 0)
            {
                months--;
                days = days + 30;
            }
            if (months < 0)
            {
                years--;
                months = months + 12;
            }
            Console.WriteLine($" {years} years, {months} months, {days} ");
        }
        catch (Exception e)
        {
            Console.WriteLine("enter valid format date");
        }

    }
    static void task6()
    {
        string filename = "movies.txt";
        Console.WriteLine("enter movies name and write 'done' for exit:");
        using (StreamWriter sw = new StreamWriter(filename))
        {
            while (true)
            {
                string movie = Console.ReadLine();
                if (movie == "done")
                {
                    break;
                }
                sw.WriteLine(movie);
            }
        }
        using (StreamReader sr = new StreamReader(filename))
        {
            string line;
            while ((line = sr.ReadLine()) != null)
            {
                Console.WriteLine(line.ToUpper());
            }
        }

    }

    static void Main(string []args)
    {
        while (true) 
        {
            Console.WriteLine("enter 1-6 and 0 to exit:");
            int input = int.Parse(Console.ReadLine());

            if(input == 0)
            {
                break;
            }
            switch (input)
            {
                case 1: { task1(); } break;
                case 2: { task2(); } break;
                case 3: { task3(); } break;
                case 4: { task4(); } break;
                case 5: { task5(); } break;
                case 6: { task6(); } break;
            }
        }
    }
}