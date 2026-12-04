
using System;
using System.Collections.Generic;

namespace Calculator.Input;

public class Tokenizer
{
    private List<string> _opperands = new List<string>();
    private string buffer = "";

    private List<string> Break(string s)
    {
        s = s.Replace(" ", "");
        foreach (char c in s)
        {
            if (Char.IsDigit(c))
            {
                buffer += c;
            }
            if (c=='-')
            { if (!string.IsNullOrEmpty(buffer))
                {
                    _opperands.Add(buffer);
                    _opperands.Add("+");
                }           
                buffer = "-";
                
            }

            if ("+=*/".Contains(c))
            {
                _opperands.Add(buffer);
                _opperands.Add(c.ToString());
                buffer = "";
            }

            if (Char.IsWhiteSpace(c))
            {
                _opperands.Add(buffer);
                buffer = "";
            }
        }

        _opperands.Add(buffer);

        return _opperands;
    }
    public (List<double>, List<string>) Classifier(string s)
    { 
        List<string> l =Break(s);
        List<double> n = new();

        for (int i =0; i<l.Count;i++)
        {
            if (double.TryParse(l[i], out double number))
            {
                n.Add(number);
                l.RemoveAt(i);
            }

           
        }
        return (n, l);
    }
    
}
