
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Calculator.Input;

namespace Calculator;

public class Program
{   
    
    private static void Main()
    {
        bool isRunning = true;
        while (isRunning)
        {   
            string s = InputHandeler.Read();
            Tokenizer tokenizer = new();
            var (n, l) = tokenizer.Classifier(s);
            double result = Bodmas.dmasAlgo(n, l);
            Console.WriteLine(result);
            
            
        }
    }
}
