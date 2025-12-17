using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Textäventyr
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Player player = new Player
            {
                name = "cool spelare",
                health = 20
            };

            Room cell = new Room
            {
                messages = new string[]
                {
                    "Du vaknar i en kall fängelsecell.",
                    "Det finns en dörr, ett litet fönster och en säng."
                },

                actions = new string[]
                {
                    "Öppna fönstret",
                    "Öppna dörren",
                    "Leta i rummet"
                }
            };
            /*
            Game game = new Game
            {
                player = player,
                currentRoom = cell
            };
            */
            cell.PrintMessages();
            cell.ListActions();

            while (true)
            {
                string input = Console.ReadLine();

                int valtAlternativ = 0;
                try
                {
                    valtAlternativ = int.Parse(input);
                }
                catch (Exception)
                {
                    Console.WriteLine("Fel: skriv en siffra!");
                    continue;
                }

                if (valtAlternativ == 1)
                {
                    Console.WriteLine("Fönstret är låst.");
                }
                else if (valtAlternativ == 2)
                {
                    if (player.hasKey)
                    {
                        Console.WriteLine("Du låser upp dörren och flyr!");
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Dörren är låst. Det kanske finns en nyckel?");
                    }
                }
                else if (valtAlternativ == 3)
                {
                    if (!player.hasKey)
                    {
                        Console.WriteLine("Du hittar en nyckel under sängen!");
                        player.hasKey = true;
                    }
                    else
                    {
                        Console.WriteLine("Du hittar inget nytt.");
                    }
                }
                else
                {
                    Console.WriteLine("Fel: välj ett giltigt alternativ!");
                }

                /*
                switch (valtAlternativ)
                {
                    case 1: Console.WriteLine("Fönstret är låst!\n");
                        break;
                    case 2: Console.WriteLine("Du hittar en nyckel under sängen!");
                        break;
                    default: Console.WriteLine("Fel: välj ett alternativ!");
                        break;
                }
                */
            }
        }
    }

    class Player
    {
        public string name;
        public int health;
        public bool hasKey;

        public void PrintStatus()
        {
            Console.WriteLine($"{name} har {health} hälsa kvar.");
        }

        public int TakeDamage(int amount) => health -= amount;
    }

    class Enemy
    {
        public string name;
        public int health;
        public int damage;

        public void PrintInfo()
        {
            Console.WriteLine($"Fienden {name} gör {damage} skada och har {health} hälsa kvar.");
        }

        public void Attack(Player player)
        {
            player.health -= damage;
            Console.WriteLine($"Spelaren blir attackerad och har nu {player.health} hälsa kvar.");
        }
    }

    class Room
    {
        public string[] messages;
        public string[] actions;

        public Enemy enemy;
        public bool hasTreasure;
        public Room north, south, east, west;

        public void Enter(Player player)
        {
            player.hasKey = false;
            Console.WriteLine($"{player.name} går in i ett nytt rum.");

            PrintMessages();
        }

        public void PrintMessages()
        {
            foreach (string message in messages)
            {
                Console.WriteLine(message);
            }

            Console.WriteLine("\nVad vill du göra?");
        }

        public void ListActions()
        {
            for (int i = 0; i < actions.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {actions[i]}");
            }
        }

        public void Move(string direction)
        {

        }
    }
    /*
    class Game
    {
        public Player player;
        public Room currentRoom;

        public void Start()
        {
            player.hasKey = false;

            Console.WriteLine("Vill du:");
            currentRoom.ListActions();
        }

        public void HandleInput(string input)
        {
            int valtAlternativ = 0;
            try
            {
                valtAlternativ = int.Parse(input);
            }
            catch (Exception)
            {
                Console.WriteLine("Fel: skriv en siffra!");
                return; // was continue;
            }
        }
    }
    */
}
