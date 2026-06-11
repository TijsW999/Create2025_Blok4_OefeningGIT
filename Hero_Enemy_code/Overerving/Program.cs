
using System;

namespace Overerving
{
    internal class Program
    {
        static void Main(string[] args)
        {
            void main()
            {
                Hero defaultHero = new Hero("Bob", 10, 5);

                Enemy defaultEnemy = new Enemy("Rob", 15, 1);
            }
        }
    }
    public class Enemy
    {
        public string Name { get; private set; }
        public int Health { get; private set; }
        public int Attackdamage { get; private set; }

        public Enemy(string name, int health, int attackDamage)
        {
            this.Name = name;
            this.Health = health;
            this.Attackdamage = attackDamage;
        }

        public void Receivedamage(int attackDamage)
        {
            this.Health = attackDamage;

            if (this.Health <= 0)
            {
                this.Health = 0;
                Console.WriteLine($"{this.Name} has died!");

            }
        }
    }
    public class Hero
    {
        public string Name { get; private set; }
        public int Health { get; private set; }
        public int Attackdamage { get; private set; }

        public Hero(string name, int health, int attackDamage)
        {
            this.Name = name;
            this.Health = health;
            this.Attackdamage = attackDamage;
        }

        public void Attack(int attackDamage)
        {
            this.Attackdamage -= attackDamage;

        }
    }
}

