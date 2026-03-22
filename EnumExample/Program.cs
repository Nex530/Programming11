namespace EnumExample
{
    internal class Program
    {
        enum Day
        {
            Monday, //0
            Tuesday,//1
            Wednesday, 
            Thursday, 
            Friday,
            Saturday, 
            Sunday
        }

        enum Level
        {
            лесно = 0, средно = 10, трудно = 100

        }
        static void Main(string[] args)
        {
           Day day1= Day.Monday;
           int day2= (int)Day.Tuesday;
            Console.WriteLine(day1);
            Console.WriteLine(day2);

            Level l1 = Level.лесно;

            Console.WriteLine(l1);
        }
    }
}
