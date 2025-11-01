//счет
Console.Write("Введите стоимость счета: ");
double price = Convert.ToDouble(Console.ReadLine());
//кол-во человек
Console.Write("Введите количество гостей: ");
int countOfPerson = Convert.ToInt32(Console.ReadLine());
//процент чаевых
Console.Write("Введите процент чаевых: ");
int percentOfTips = Convert.ToInt32(Console.ReadLine());

double perPerson = (price + (percentOfTips * price / 100)) / countOfPerson;
Console.WriteLine($"Общий счет: {price}");
Console.WriteLine($"Количество гостей: {countOfPerson}");
Console.WriteLine($"Процент чаевых: {percentOfTips}%");
Console.WriteLine($"С каждого : {perPerson}");