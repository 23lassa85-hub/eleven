using System;
class Program
{
    static void Main()
    {
        int decimalNumber = 17609;
        double decimalFraction = 0.226;

// Задание 1
        string binary = Convert.ToString(decimalNumber, 2);
        string hex = Convert.ToString(decimalNumber, 16).ToUpper();
        int fromBinary = Convert.ToInt32(binary, 2);
        int fromHex = Convert.ToInt32(hex, 16);

        Console.WriteLine($"Десятичное: {decimalNumber}");
        Console.WriteLine($"Двоичная: {binary}");
        Console.WriteLine($"Шестнадцатеричная: {hex}");
        Console.WriteLine($"Обратный перевод из двоичной: {fromBinary}");
        Console.WriteLine($"Обратный перевод из шестнадцатеричной: {fromHex}");

// Задание 2
        Console.WriteLine($"Дробное число: {decimalFraction}");
        Console.WriteLine($"В двоичную СС: {DecimalToBinaryFraction(decimalFraction, 10)}");
        Console.WriteLine($"В шестнадцатеричную СС: {DecimalToHexFraction(decimalFraction, 10)}");
        
// Задание 3
        string ternary = DecimalToBase(decimalNumber, 3);
        int fromTernary = BaseToDecimal(ternary, 3);

        Console.WriteLine($"В троичной: {ternary}");
        Console.WriteLine($"Обратный перевод из троичной: {fromTernary}");

// Задание 4
        string quinary = DecimalToBase(decimalNumber, 5);
        int fromQuinary = BaseToDecimal(quinary, 5);

        Console.WriteLine($"В пятеричной: {quinary}");
        Console.WriteLine($"Обратный перевод из пятеричной: {fromQuinary}");
    }

// в двоичную
    static string DecimalToBinaryFraction(double fraction, int maxDigits)
    {
        string result = "0.";
        for (int i = 0; i < maxDigits; i++)
        {
            fraction *= 2;
            int bit = (int)fraction;
            result += bit;
            fraction -= bit;
        }
        return result;
    }

    // в шестнадцатеричную
    static string DecimalToHexFraction(double fraction, int maxDigits)
    {
        string result = "0.";
        for (int i = 0; i < maxDigits; i++)
        {
            fraction *= 16;
            int digit = (int)fraction;
            result += digit.ToString("X");
            fraction -= digit;
        }
        return result;
    }

    //в систему
    static string DecimalToBase(int num, int baseNum)
    {
        string result = "";
        int n = num;
        do
        {
            result = (n % baseNum) + result;
            n /= baseNum;
        }
        while (n > 0);
        return result;
    }

    //пр в десятичную
    static int BaseToDecimal(string numStr, int baseNum)
    {
        int result = 0;
        for (int i = 0; i < numStr.Length; i++)
        {
            result = result * baseNum + (numStr[i] - '0');
        }
        return result;
    }
}