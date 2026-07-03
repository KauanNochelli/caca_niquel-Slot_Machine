
Console.WriteLine("Bem-vindo ao Cassino Games!");
Thread.Sleep(700);
int[] numero = { 1, 2, 3, 4 };

Random random = new Random();
int num1 = numero[random.Next(numero.Length)];
int num2 = numero[random.Next(numero.Length)];
int num3 = numero[random.Next(numero.Length)];


for (int i = 0; i < 8; i++)
    {
     num1 = numero[random.Next(numero.Length)];

     Thread.Sleep(300);
    
        if(i < 9)
        {
            Console.Clear();
        }

    Console.Write(num1);

    }


for (int i = 0; i < 8; i++)
    {
     num2 = numero[random.Next(numero.Length)];

     Thread.Sleep(300);
    
        if(i < 9)
        {
            Console.Clear();
        }
    Console.Write(num1 + " ");
    Console.Write(num2);

    }


for (int i = 0; i < 8; i++)

    {
     num3 = numero[random.Next(numero.Length)];

     Thread.Sleep(300);
    
        if(i < 9)
        {
            Console.Clear();
        }
    Console.Write(num1 + " ");
    Console.Write(num2 + " ");
    Console.Write(num3);
   
    }
if (num1 == num2 && num2 == num3 || num2 == num1 + 1 && num3 == num2 + 1 || num3 == num2 + 1 && num2 == num1 + 1)
    {
    Console.WriteLine("\n\nParabéns! Você ganhou!");
    }
else
{
    Console.WriteLine("\n\nPutz, oc perdeu!");

}
