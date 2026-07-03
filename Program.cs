Random random = new Random();
int monsterlife = 10;
int playerlife = 10;
int attack = random.Next(1, 5);


do
{
        attack = random.Next(1, 5);
        Console.WriteLine("Monster Life: " + monsterlife);
        Console.WriteLine("Player Life: " + playerlife);
        Console.WriteLine(" ");

        Thread.Sleep(3000);
        Console.WriteLine("Doing a attack...");
        Thread.Sleep(3000);
        monsterlife -= attack;
        Console.WriteLine("Monster Life: " + monsterlife);
        Console.WriteLine(" ");
        
        if (monsterlife > 0)
        {
            attack = random.Next(1, 5);
            Thread.Sleep(3000);
        Console.WriteLine("Monster is attacking...");
        Thread.Sleep(3000);
        playerlife -= attack;
        Console.WriteLine("Player Life: " + playerlife);
        Thread.Sleep(3000);
        Console.WriteLine(" ");
        }
        else if (monsterlife <= 0)
        {
            Console.WriteLine("Monster is dead!");
            
        }
        else if (playerlife <= 0)
        {
            Console.WriteLine("Player is dead!");
            
        }

    
} while (monsterlife > 0 && playerlife > 0);