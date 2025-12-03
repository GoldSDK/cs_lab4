using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        while (true)
        {
            Console.Write("1 - задание на List\n2 - задание на LinkedList\n3 - задание на HashSet\nчто выбираешь? ");
            int choice = Convert.ToInt32(Console.ReadLine());

            switch (choice)
            {
                case 1:
                    List<int> list1 = new List<int>();
                    List<int> list2 = new List<int>();

                    Console.WriteLine("сколько чисел в L1?");
                    int count1 = int.Parse(Console.ReadLine());

                    for (int i = 0; i < count1; i++)
                    {
                        Console.WriteLine("введите число " + (i + 1) + " для L1:");
                        int number = int.Parse(Console.ReadLine());
                        list1.Add(number);
                    }

                    Console.WriteLine("сколько чисел в L2?");
                    int count2 = int.Parse(Console.ReadLine());

                    for (int i = 0; i < count2; i++)
                    {
                        Console.WriteLine("введите число " + (i + 1) + " для L2:");
                        int number = int.Parse(Console.ReadLine());
                        list2.Add(number);
                    }

                    CombineLists.MergeLists(list1, list2);

                    Console.WriteLine("результат слияния:");
                    for (int i = 0; i < list1.Count; i++)
                    {
                        Console.Write(list1[i]);
                        if (i < list1.Count - 1)
                        {
                            Console.Write(" ");
                        }
                    }
                    break;
                case 2:
                    LinkedList<int> list = new LinkedList<int>();

                    Console.WriteLine("сколько чисел в списке?");
                    int count = int.Parse(Console.ReadLine());

                    for (int i = 0; i < count; i++)
                    {
                        Console.WriteLine("введите число " + (i + 1) + ":");
                        int number = int.Parse(Console.ReadLine());
                        list.AddLast(number);
                    }

                    int result = NeighborCounter.Count(list);

                    Console.WriteLine("количество элементов с равными соседями: " + result);

                    Console.WriteLine("весь список:");
                    foreach (int number in list)
                    {
                        Console.Write(number + " ");
                    }
                    break;
                case 3:
                    HashSet<string> allDishes = new HashSet<string>();

                    Console.WriteLine("введите количество блюд в меню:");
                    int dishCount = int.Parse(Console.ReadLine());

                    for (int i = 0; i < dishCount; i++)
                    {
                        Console.WriteLine("введите название блюда " + (i + 1) + ":");
                        string dish = Console.ReadLine();
                        allDishes.Add(dish);
                    }

                    List<HashSet<string>> visitorsOrders = new List<HashSet<string>>();

                    Console.WriteLine("введите количество посетителей:");
                    int visitorsCount = int.Parse(Console.ReadLine());

                    for (int i = 0; i < visitorsCount; i++)
                    {
                        Console.WriteLine("посетитель " + (i + 1) + ":");
                        HashSet<string> visitorOrder = new HashSet<string>();

                        Console.WriteLine("сколько блюд заказал этот посетитель?");
                        int orderCount = int.Parse(Console.ReadLine());

                        for (int j = 0; j < orderCount; j++)
                        {
                            Console.WriteLine("введите название блюда " + (j + 1) + " для этого посетителя:");
                            string dish = Console.ReadLine();
                            visitorOrder.Add(dish);
                        }

                        visitorsOrders.Add(visitorOrder);
                    }

                    Cafe.Orders(allDishes, visitorsOrders);
                    break;
                default:
                    Console.WriteLine("неверный ввод!!!!");
                    break;
            }
            Console.WriteLine("\nнажми любую клавишу для продолжения");
            Console.ReadKey();
            Console.Clear();
        }
    }
}