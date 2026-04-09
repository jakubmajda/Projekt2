class FoodItem:

    def __init__(self, name, kcal):
        self.name = name
        self.kcal = kcal

class Meal:

    def __init__(self, name, kcal):
        self.name = name
        self.kcal = kcal

    def addToMeal(self, item1, item2):
        self.name = item1.name + " i " + item2.name
        self.kcal = item1.kcal + item2.kcal

class DailyIntake:

    def __init__(self, kcal):
        self.kcal = kcal

    def addToDailyIntake(self, meal1, meal2, meal3):
        self.kcal = meal1.kcal + meal2.kcal + meal3.kcal


def main():
    potato = FoodItem("Ziemniaki", 100)
    tomato = FoodItem("Pomidory", 50)
    chicken_meat = FoodItem("Mieso z kurczaka", 150)
    cucumber = FoodItem("Ogorek", 40)
    apple = FoodItem("Jablko", 60)
    banana = FoodItem("Banan", 80)
    breakfast=Meal("", 0)
    lunch=Meal("", 0)
    dinner=Meal("", 0)

    

    breakfast.addToMeal(cucumber, tomato)
    lunch.addToMeal(potato, chicken_meat)
    dinner.addToMeal(apple, banana)

    print(breakfast.name)
    print(breakfast.kcal)
    print()

    print(lunch.name)
    print(lunch.kcal)
    print()

    print(dinner.name)
    print(dinner.kcal)
    print()

    day = DailyIntake(0)
    day.addToDailyIntake(breakfast, lunch, dinner)
    print("Dzienne spozycie:", day.kcal)

main()

