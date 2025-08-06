



using Boolean.CSharp.Main.Misc;
using NUnit.Framework.Internal.Execution;
using System.Reflection.Metadata.Ecma335;
using System.Security.Cryptography.X509Certificates;
using System.Xml.Linq;

namespace Boolean.CSharp.Main
{
    public class Extension
    {        

        //Implement the following methods:

        //TODO: 1. add, which accepts two floats and returns a float (both floats added together)
        public float add(float f1, float f2)
        {
            return f1 + f2;

        }
        //TODO: 2. add, which accepts two doubles and returns a double (both doubles added together)
        public double add(double d1, double d2)
        {
            return d1 + d2;

        }

        //TODO: 3. subtract, which accepts two floats and returns a float (first float minus second float)
        public float subtract(float f1, float f2)
        {
            return f1 - f2;

        }

        //TODO: 4. subtract, which accepts a String and a char and returns a string with all instances of the provided char removed
        public string subtract(string s, char c)
        {
            return s.Replace(c.ToString(), "");

        }

        //TODO: 5. multiply, which accepts two ints and returns an int (first int multiplied by second int)
        public int multiply(int i1, int i2)
        {
            return i1 * i2;
        }

        //TODO: 6. multiply, which accepts a string and an int, and returns a string containing the provided string as many times as the provided int separated by a comma. E.g. multiply("Hello", 3) -> "Hello,Hello,Hello"
        public string multiply(string s, int i2)
        {
            string result = "";

            for (int i = 0;  i < i2; i++) {
                result = String.Concat(result, s);

                if (i < i2 - 1)
                {
                    result = String.Concat(result, ",");
                }
            }
            return result;
        }

        //TODO: 7. multiply, which accepts an array of Strings that each contain a number, and an int. The method should return an array of ints that contain the value of multiplying each String number by the provided int E.g. multiply(["2", "7", "3"], 3) -> [6, 21, 9]
        public int[] multiply(string[] s, int i2)
        {
            int[] newArray = new int[s.Length];
            for (int i = 0; i < s.Length; i++)
            {
                int number = int.Parse(s[i]);
                newArray[i] = number * i2;
            }
  
            return newArray;
        }
    }
}