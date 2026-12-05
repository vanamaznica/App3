using System;

interface ICalc
{
    int Less(int valueToCompare);
    int Greater(int valueToCompare);
}

interface IOutput2
{
    void ShowEven();
    void ShowOdd();
}

interface ICalc2
{
    int CountDistinct();
    int EqualToValue(int valueToCompare);
}

class Array : ICalc, IOutput2, ICalc2
{
    private int[] numbers;

    public Array(int[] numbers)
    {
        this.numbers = numbers;
    }

    public int Less(int valueToCompare)
    {
        int count = 0;

        foreach (int number in numbers)
        {
            if (number < valueToCompare)
                count++;
        }

        return count;
    }

    public int Greater(int valueToCompare)
    {
        int count = 0;

        foreach (int number in numbers)
        {
            if (number > valueToCompare)
                count++;
        }

        return count;
    }

    public void ShowEven()
    {
        foreach (int number in numbers)
        {
            if (number % 2 == 0)
                Console.Write(number + " ");
        }

        Console.WriteLine();
    }

    public void ShowOdd()
    {
        foreach (int number in numbers)
        {
            if (number % 2 != 0)
                Console.Write(number + " ");
        }

        Console.WriteLine();
    }

    public int CountDistinct()
    {
        int count = 0;

        for (int i = 0; i < numbers.Length; i++)
        {
            bool found = false;

            for (int j = 0; j < i; j++)
            {
                if (numbers[i] == numbers[j])
                    found = true;
            }

            if (!found)
                count++;
        }

        return count;
    }

    public int EqualToValue(int valueToCompare)
    {
        int count = 0;

        foreach (int number in numbers)
        {
            if (number == valueToCompare)
                count++;
        }

        return count;
    }
}

interface IRemoteControl
{
    void TurnOn();
    void TurnOff();
    void SetChannel(int channel);
}

class Television : IRemoteControl
{
    public void TurnOn()
    {
        Console.WriteLine("television is on");
    }

    public void TurnOff()
    {
        Console.WriteLine("television is off");
    }

    public void SetChannel(int channel)
    {
        Console.WriteLine("television channel: " + channel);
    }
}

class Radio : IRemoteControl
{
    public void TurnOn()
    {
        Console.WriteLine("radio is on");
    }

    public void TurnOff()
    {
        Console.WriteLine("radio is off");
    }

    public void SetChannel(int channel)
    {
        Console.WriteLine("radio frequency: " + channel);
    }
}

interface IValidator
{
    bool Validate();
}

class PasswordValidator : IValidator
{
    public string Password;

    public PasswordValidator(string password)
    {
        Password = password;
    }

    public bool Validate()
    {
        return Password.Length >= 8;
    }
}

class EmailValidator : IValidator
{
    public string Email;

    public EmailValidator(string email)
    {
        Email = email;
    }

    public bool Validate()
    {
        return Email.Contains("@") && Email.Contains(".");
    }
}

class Program
{
    static void Main()
    {
        Array array = new Array(new int[] { 1, 2, 3, 4, 5, 2, 6, 3 });

        Console.WriteLine("less than 4: " + array.Less(4));
        Console.WriteLine("greater than 4: " + array.Greater(4));

        Console.Write("even numbers: ");
        array.ShowEven();

        Console.Write("odd numbers: ");
        array.ShowOdd();

        Console.WriteLine("distinct values: " + array.CountDistinct());
        Console.WriteLine("equal to 2: " + array.EqualToValue(2));

        Television tv = new Television();
        tv.TurnOn();
        tv.SetChannel(5);
        tv.TurnOff();

        Radio radio = new Radio();
        radio.TurnOn();
        radio.SetChannel(101);
        radio.TurnOff();
     
        PasswordValidator password = new PasswordValidator("hello123");
        EmailValidator email = new EmailValidator("test@gmail.com");

        Console.WriteLine("password valid: " + password.Validate());
        Console.WriteLine("email valid: " + email.Validate());
    }
}