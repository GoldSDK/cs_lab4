using System;
using System.Collections.Generic;

public static class Cafe
{
    public static void Orders(HashSet<string> allDishes, List<HashSet<string>> visitorsOrders)
    {
        HashSet<string> byAll = new HashSet<string>(allDishes);
        foreach (var order in visitorsOrders)
        {
            byAll.IntersectWith(order);
        }

        HashSet<string> bySome = new HashSet<string>();
        foreach (var order in visitorsOrders)
        {
            bySome.UnionWith(order);
        }

        HashSet<string> byNone = new HashSet<string>(allDishes);
        byNone.ExceptWith(bySome);

        Console.WriteLine("блюда, которые заказывали ВСЕ посетители:");
        if (byAll.Count > 0)
        {
            foreach (string dish in byAll)
            {
                Console.WriteLine("- " + dish);
            }
        }
        else
        {
            Console.WriteLine("таких блюд нет");
        }

        Console.WriteLine("\nблюда, которые заказывали НЕКОТОРЫЕ посетители:");
        if (bySome.Count > 0)
        {
            foreach (string dish in bySome)
            {
                Console.WriteLine("- " + dish);
            }
        }
        else
        {
            Console.WriteLine("таких блюд нет");
        }

        Console.WriteLine("\nблюда, которые НИКТО не заказывал:");
        if (byNone.Count > 0)
        {
            foreach (string dish in byNone)
            {
                Console.WriteLine("- " + dish);
            }
        }
        else
        {
            Console.WriteLine("таких блюд нет");
        }
    }
}