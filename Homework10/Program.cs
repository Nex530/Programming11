namespace Programming11
{
    internal class Program
    {
        static List<char> FromDecimalToTwo(int decimalN)
        {
            List<char> Ostatuci = new List<char>();
            while (decimalN != 0)
            {
                int ostatuc = (decimalN % 2);
                switch (ostatuc)
                {
                    case 0:
                        Ostatuci.Add('0');
                        break;
                    case 1:
                        Ostatuci.Add('1');
                        break;
                }

                decimalN /= 2;
            }
            Ostatuci.Reverse();

            return Ostatuci;
        }
        static List<char> FromDecimalToSixteen(int decimalN)
        {
            List<char> Ostatuci = new List<char>();
            while (decimalN != 0)
            {
                int ostatuc = (decimalN % 16);
                switch (ostatuc)
                {
                    case 0:
                        Ostatuci.Add('0');
                        break;
                    case 1:
                        Ostatuci.Add('1');
                        break;
                    case 2:
                        Ostatuci.Add('2');
                        break;
                    case 3:
                        Ostatuci.Add('3');
                        break;
                    case 4:
                        Ostatuci.Add('4');
                        break;
                    case 5:
                        Ostatuci.Add('5');
                        break;
                    case 6:
                        Ostatuci.Add('6');
                        break;
                    case 7:
                        Ostatuci.Add('7');
                        break;
                    case 8:
                        Ostatuci.Add('8');
                        break;
                    case 9:
                        Ostatuci.Add('9');
                        break;
                    case 10:
                        Ostatuci.Add('A');
                        break;
                    case 11:
                        Ostatuci.Add('B');
                        break;
                    case 12:
                        Ostatuci.Add('C');
                        break;
                    case 13:
                        Ostatuci.Add('D');
                        break;
                    case 14:
                        Ostatuci.Add('E');
                        break;
                    case 15:
                        Ostatuci.Add('F');
                        break;
                }

                decimalN /= 16;
            }
            Ostatuci.Reverse();
            return Ostatuci;
        }

        static List<char> FromDecimalToEight(int eightN)
        {
            List<char> Ostatuci = new List<char>();
            while (eightN != 0)
            {
                int ostatuc = (eightN % 8);
                switch (ostatuc)
                {
                    case 0:
                        Ostatuci.Add('0');
                        break;
                    case 1:
                        Ostatuci.Add('1');
                        break;
                    case 2:
                        Ostatuci.Add('2');
                        break;
                    case 3:
                        Ostatuci.Add('3');
                        break;
                    case 4:
                        Ostatuci.Add('4');
                        break;
                    case 5:
                        Ostatuci.Add('5');
                        break;
                    case 6:
                        Ostatuci.Add('6');
                        break;
                    case 7:
                        Ostatuci.Add('7');
                        break;
                }
                eightN /= 8;
            }
            Ostatuci.Reverse();
            return Ostatuci;
        }
        static int fromTwoToDecimal(List<char> TwoN)
        {
            int result = 0;
            for (int i = 0; i < TwoN.Count; i++)
            {
                char Ostatuc = TwoN.ElementAt(i);
                switch (Ostatuc)
                {
                    case '0': break;
                    case '1': result += (int)(1 * Math.Pow(2, TwoN.Count - 1 - i)); break;
                }
            }
            return result;
        }
        static int fromSixteenToDecimal(List<char> SixteenNum)
        {
            int result = 0;
            for (int i = 0; i < SixteenNum.Count; i++)
            {
                char Ostatuc = SixteenNum.ElementAt(i);
                switch (Ostatuc)
                {
                    case '0': break;
                    case '1': result += (int)(1 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '2': result += (int)(2 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '3': result += (int)(3 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '4': result += (int)(4 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '5': result += (int)(5 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '6': result += (int)(6 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '7': result += (int)(7 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '8': result += (int)(8 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case '9': result += (int)(9 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case 'A': result += (int)(10 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case 'B': result += (int)(11 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case 'C': result += (int)(12 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case 'D': result += (int)(13 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case 'E': result += (int)(14 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                    case 'F': result += (int)(15 * Math.Pow(16, SixteenNum.Count - 1 - i)); break;
                }
            }
            return result;
        }

        static int fromEightToDecimal(List<char> EightNum)
        {
            int result = 0;
            for (int i = 0; i < EightNum.Count; i++)
            {
                char Ostatuc = EightNum.ElementAt(i);
                switch (Ostatuc)
                {
                    case '0': break;
                    case '1': result += (int)(1 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                    case '2': result += (int)(2 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                    case '3': result += (int)(3 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                    case '4': result += (int)(4 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                    case '5': result += (int)(5 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                    case '6': result += (int)(6 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                    case '7': result += (int)(7 * Math.Pow(8, EightNum.Count - 1 - i)); break;
                }
            }
            return result;
        }

        static void sumNumbers(List<char> num1, List<char> num2, string countingSystem)
        {
            switch (countingSystem)
            {
                case "2": sumTwoNumbers(num1, num2); break;
                case "8": sumEightNumbers(num1, num2); break;
                case "16": sumSixteenNumbers(num1, num2); break;
                //default: Console.WriteLine("Incorrect counting system.");
            }
            Console.WriteLine();
        }

        static void sumTwoNumbers(List<char> num1, List<char> num2) //num 1 i 2 sa dvoichni
        {
            int num1Decimal = fromTwoToDecimal(num1);
            int num2Decimal = fromTwoToDecimal(num2);
            int sumDecimal = num1Decimal + num2Decimal;
            List<char> result = FromDecimalToTwo(sumDecimal);
           foreach (char a in result)
            {
                Console.Write(a);
            }
        }
        static void sumEightNumbers(List<char> num1, List<char> num2)
        {
            int num1Decimal = fromEightToDecimal(num1);
            int num2Decimal = fromEightToDecimal(num2);
            int sumDecimal = num1Decimal + num2Decimal;
            List<char> result = FromDecimalToEight(sumDecimal);
            foreach (char b in result)
            {
                Console.Write(b);
            }
        }
        static void sumSixteenNumbers(List<char> num1, List<char> num2)
        {
            int num1Decimal = fromSixteenToDecimal(num1);
            int num2Decimal = fromSixteenToDecimal(num2);
            int sumDecimal = num1Decimal + num2Decimal;
            List<char> result = FromDecimalToSixteen(sumDecimal);
            foreach (char c in result)
            {
                Console.Write(c);
            }
        }
        static void Main(string[] args)
            {
            sumNumbers("1001".ToCharArray().ToList(), "1100".ToCharArray().ToList(), "2"); 
            sumNumbers("1234".ToCharArray().ToList(), "7777".ToCharArray().ToList(), "8");
            sumNumbers("AB76".ToCharArray().ToList(), "A1C1".ToCharArray().ToList(), "16");
        }
    }
    }