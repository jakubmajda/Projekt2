using System;
namespace HelloWordl1
{
    class FoodItem
    {
        public string Name { get; set; }
        public int Kcal { get; set; }

        public FoodItem(string name, int kcal)
        {
            Name = name;
            Kcal = kcal;
        }
    }

    class Meal
    {
        public string Name { get; set; }
        public int Kcal { get; set; }

        public Meal(string name, int kcal)
        {
            Name = name;
            Kcal = kcal;
        }

        public void AddToMeal(FoodItem item1, FoodItem item2)
        {
            Name = item1.Name + " i " + item2.Name;
            Kcal = item1.Kcal + item2.Kcal;
        }


    }

    class DailyIntake
    {
        public int Kcal { get; set; }

        public DailyIntake(int kcal)
        {
            Kcal = kcal;
        }

        public void AddToDailyIntake(Meal meal1, Meal meal2, Meal meal3)
        {
            Kcal = meal1.Kcal + meal2.Kcal + meal3.Kcal;
        }
    }


    class Program
    {
        static void Main(string[] args)
        {
            FoodItem Potato = new FoodItem("Ziemniaki", 100);
            FoodItem Tomato = new FoodItem("Pomidory", 50);
            FoodItem ChickenMeat = new FoodItem("Mieso z kurczaka", 150);
            FoodItem Cucumber = new FoodItem("Ogorek", 40);
            FoodItem Apple = new FoodItem("Jablko", 60);
            FoodItem Banana = new FoodItem("Banan", 80);

            Meal Breakfast = new Meal("", 0);
            Meal Lunch = new Meal("", 0);
            Meal Dinner = new Meal("", 0);

            DailyIntake day = new DailyIntake(0);

            Breakfast.AddToMeal(Cucumber, Tomato);
            Lunch.AddToMeal(Potato, ChickenMeat);
            Dinner.AddToMeal(Apple, Banana);

            Console.WriteLine(Breakfast.Name);
            Console.WriteLine(Breakfast.Kcal);
            Console.WriteLine();

            Console.WriteLine(Lunch.Name);
            Console.WriteLine(Lunch.Kcal);
            Console.WriteLine();

            Console.WriteLine(Dinner.Name);
            Console.WriteLine(Dinner.Kcal);
            Console.WriteLine();

            day.AddToDailyIntake(Breakfast, Lunch, Dinner);
            Console.WriteLine("Dzienne spozycie:" + day.Kcal);
        }
    }
}