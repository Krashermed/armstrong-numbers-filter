using System.Collections.Concurrent;
namespace ArmstrongNumbersFilter;

public static class ArmstrongFilter
{
    public static IList<int> GetArmstrongNumbers(IList<int> numbers) 
    {
        ArgumentNullException.ThrowIfNull(numbers, nameof(numbers));

        var concurrentBag = new ConcurrentBag<int>();
        using var countdown = new CountdownEvent(numbers.Count);
        foreach (int number in numbers)
        {
            ThreadPool.QueueUserWorkItem(_ =>
             {
                 try
                 {
                     if (IsArmstrong(number))
                     {
                         concurrentBag.Add(number);
                     }
                 }
                 finally
                 {
                     countdown.Signal();
                 }
             });
        };
        countdown.Wait();
        return [.. concurrentBag];
    }
    private static bool IsArmstrong(int number)
    {
        if(number<0) return false;
        if (number < 10) return true;        
        
        long final = CalculateDigitPowerSum(number, GetDigitCount(number));
        return final == number;
    }
    
    private static long CalculateDigitPowerSum(int number, int power) 
    { 
        if(number == 0) 
        {
            return 0;
        }
        return (long)Math.Pow(number % 10, power) + CalculateDigitPowerSum(number / 10, power);
    }
    private static int GetDigitCount(int number) => number switch
    {
        < 10 => 1,
        < 100 => 2,
        < 1_000 => 3,
        < 10_000 => 4,
        < 100_000 => 5,
        < 1_000_000 => 6,
        < 10_000_000 => 7,
        < 100_000_000 => 8,
        < 1_000_000_000 => 9,
        _ => 10,
    };        
}
