using System;

public class CharWrap
{
    public char Symbol;
    
    public CharWrap(char symbol)
    {
        Symbol = symbol;
    }
    
    // Перегрузка + для объединения символов в строку
    public static string operator +(CharWrap a, CharWrap b)
    {
        return a.Symbol.ToString() + b.Symbol.ToString();
    }
    
    // Перегрузка - для вычисления разности кодов символов
    public static int operator -(CharWrap a, CharWrap b)
    {
        return a.Symbol - b.Symbol;
    }
    
    // Неявное преобразование в string для оператора +=
    public static implicit operator string(CharWrap c)
    {
        return c.Symbol.ToString();
    }
    
    // Неявное преобразование в int для оператора -=
    public static implicit operator int(CharWrap c)
    {
        return c.Symbol;
    }
}

class Program
{
    static void Main()
    {
        CharWrap c1 = new CharWrap('A');
        CharWrap c2 = new CharWrap('D');
        
        // Использование оператора + (объединение символов в строку)
        string result1 = c1 + c2;
        Console.WriteLine(result1); // Выведет: "AD"
        
        int result2 = c1 - c2;
        Console.WriteLine(result2); 
        
        string text = "+=:";
       text += c1; // Работает из-за неявного преобразования в string
       text += c2;
        Console.WriteLine(text); // Выведет: "+=: AD"
        
        // -= благодаря преобразованию в int
        int number = 100;
        number -= c1; 
        Console.WriteLine($"-=:{number}");
        
        number -= c2;
        Console.WriteLine($"-=:{number}"); 
    }
}