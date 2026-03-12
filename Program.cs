class Proqram
{
    //public static void Main()
    //{
    //    int a =20 ;
    //    int b =5;

    //    Console.WriteLine($"cemi: {Toplama( a,  b)} ");
    //    Console.WriteLine($"ferqi : {Cixma(a, b)}");
    //    Console.WriteLine($"hasili: {Vurma(a, b)}");
    //    Console.WriteLine($"qismeti :{Bolme(a, b)}");
    //}
    //public static int Toplama(int a ,int b)
    //{   
    //    return a + b; 
    //}
    //public static int Cixma(int a, int b)
    //{   
    //    return a - b;
    //}
    //public static int Vurma(int a, int b)
    //{   
    //    return a * b;
    //}
    //public static int Bolme (int a, int b)
    //{
    //    return a / b;
    //}




    //public static void Main()
    //{
    //    int[] Arr = { 14, 20, 35, 40, 57, 60, 100 };

    //    Eded(Arr);
    //}
    //public static void Eded(int[] Arr)
    //{
    //    for (int i = 0; i < Arr.Length; i++)
    //    {
    //        if (Arr[i] % 2 == 0)
    //        {

    //            Console.WriteLine($"cut ededler {Arr[i]}");
    //        }
    //        else
    //        {
    //            Console.WriteLine($" tek ededler  {Arr[i]}");

    //        }
    //    }

    //}







    //public static void Main()
    //{
    //    int[] Arr = { 14, 20, 35, 40, 57, 60, 100 };
        

    //    Eded(Arr);
    //}
    //public static void Eded(int[] Arr)
    //{
    //    int a = 0;
    //    for (int i = 0; i < Arr.Length; i++)
    //    {
    //        if (Arr[i] %4==0 &&Arr[i] %5==0)
    //        {
    //            a += Arr[i];
                   
                
    //        }

    //    }
    //    Console.WriteLine(a);
    //   }



    public static void Main()
    {
        string a = "Bravoda endirim var";
        char b = 'a';
        Console.WriteLine( Cumle(a,b));
    }
    public static int Cumle(string a,char b)
    {
        int c = 0;
        for (int i = 0; i <a.Length ; i++)
        {
            if (a[i] == b)
            {
                c++;
            }
        }
        return c;
    }

        


























    }































