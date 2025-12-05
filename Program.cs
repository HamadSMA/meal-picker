using System;

class Program
{
    static int Main(string[] args)
    {

        if (args.Length == 0 || args.Length > 1)
        {
            Console.WriteLine("You must provide only one argument.");
            return 1;
        }

        string mealTime = args[0].ToLower();

        if (mealTime == "breakfast" || mealTime == "lunch" || mealTime == "dinner")
        {

            if (mealTime == "breakfast")
            {
                string[] breakfastMeals = {
    "(Foul Medames)",
    "(Cheese and Bread)",
    "(Eggs with Tomatoes and Peppers)",
    "(Tea with Dates)",
    "(Mutabbaq - stuffed pastry)"
};
                string meal = breakfastMeals[Random.Shared.Next(breakfastMeals.Length)];
                Console.WriteLine(meal);
            }

            if (mealTime == "lunch")
            {
                string[] lunchMeals = {
    "(Chicken Kabsa)",
    "(Lamb Mandi)",
    "(Grilled Fish Mazbi)",
    "(Jareesh - cracked wheat with meat)",
    "(Madhbi - meat and rice)"
};
                string meal = lunchMeals[Random.Shared.Next(lunchMeals.Length)];
                Console.WriteLine(meal);
            }

            if (mealTime == "dinner")
            {
                string[] dinnerMeals = {
    "(Lentil Soup)",
    "(Fattoush Salad)",
    "(Sambousek - stuffed pastry)",
    "(Grilled Meat)",
    "(Fruits with Yogurt)"
};
                string meal = dinnerMeals[Random.Shared.Next(dinnerMeals.Length)];
                Console.WriteLine(meal);
            }
        }

        else
        {
            Console.WriteLine("You must choose (Breakfast), (Lunch), or (Dinner)");
            return 1;

        }
        return 0;
    }
}