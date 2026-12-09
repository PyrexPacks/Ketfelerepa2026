namespace Ketfelerepa2026;

class Program
{
    static void Main(string[] args)
    {
        int legnagyobbFeherrepa = 0;
        int legnagyobbSargarepa = 0;
        int sargarepaDb = 0;
        int feherrepaDb = 0;
        long tomeguk = 0;
        long sargarepaTomeg = 0;
        long feherrepaTomeg = 0;
        int db = 0;
        
        int n = int.Parse(Console.ReadLine());

        for (int i = 0; i < n; i++)
        {
            /*
            Console.WriteLine();
            Console.WriteLine($"{i + 1}. DEBUG-----------------");
            Console.WriteLine(legnagyobbFeherrepa + " legnagyobb feherrepa");
            Console.WriteLine(legnagyobbSargarepa + " legnagyobb sargarepa");
            Console.WriteLine(sargarepaDb + " db sargarepa");
            Console.WriteLine(feherrepaDb + " db feherrepa");
            Console.WriteLine(tomeguk + " tomeguk");
            Console.WriteLine(sargarepaTomeg + " sargarepa tomeg");
            Console.WriteLine(feherrepaTomeg + " feherrepa tomeg");
            Console.WriteLine(db + " db");
            Console.WriteLine($"{i + 1}. DEBUG-----------------");
            Console.WriteLine();
            Console.WriteLine();
            */
            
            string[] input = Console.ReadLine().Split(' ', StringSplitOptions.RemoveEmptyEntries);
            
            int a = int.Parse(input[0]);
            int b = int.Parse(input[1]);

            if (b == 0) // vagyis feherrepa
            {
                if (a > legnagyobbFeherrepa)
                {
                    //Console.WriteLine($"nagyobb az a mint a legnagyobb feherrepa");
                    tomeguk = (tomeguk-feherrepaTomeg)+a;
                    db = (db - feherrepaDb) +1;
                    legnagyobbFeherrepa = a;
                    feherrepaTomeg=a;
                    feherrepaDb=1;
                }
                else
                {
                    //Console.WriteLine($"kisebb az a mint a legnagyobb feherrepa");
                    tomeguk+=a;
                    feherrepaTomeg+=a;
                    feherrepaDb++;
                    db++;
                }
            }
            else if (b == 1) // vagyis sargarepa
            {
                if (a > legnagyobbSargarepa)
                {
                    //Console.WriteLine($"nagyobb az a mint a legnagyobb sargarepa");
                    
                    tomeguk = (tomeguk-sargarepaTomeg)+a;
                    db = (db - sargarepaDb) +1;
                    legnagyobbSargarepa = a;
                    sargarepaTomeg=a;
                    sargarepaDb=1;
                }
                else
                {
                    //Console.WriteLine($"kisebb az a mint a legnagyobb sargarepa");
                    tomeguk+=a;
                    sargarepaTomeg+=a;
                    sargarepaDb++;
                    db++;
                }
            }
        }
        Console.WriteLine($"{db} {tomeguk}");
    }
}