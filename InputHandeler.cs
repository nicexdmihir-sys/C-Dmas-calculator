
using System;

namespace Calculator.Input;

public class InputHandeler
{
    public static string Read()
    {
        return Console.ReadLine() ?? string.Empty;
    }
}
