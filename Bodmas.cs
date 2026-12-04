using System;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;


namespace Calculator;

public class Bodmas
{
    public static double dmasAlgo(List<double> n , List<string> s)
    { double result = 0;
        double term = n[0];


        for(int i = 0; i < s.Count;i++ )
        {
            s[i] switch
            {
                case"*":
                    term *= n[i + 1]

                case"/":
                    term /= n[i + 1]

                case"+":
                    result += term
                    term = n[i+1]
                    break;
            default:
                    throw new InvalidOperationException("Invalid operator");
        }
        
    }
        return result + term;
               
 }           
        

