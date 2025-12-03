using System.Collections.Generic;

public static class CombineLists
{
    public static void MergeLists(List<int> list1, List<int> list2)
    {
        int i = 0;
        int j = 0;

        while (j < list2.Count)
        {
            if (i < list1.Count)
            {
                if (list2[j] <= list1[i])
                {
                    list1.Insert(i, list2[j]);
                    j++;
                }
                i++;
            }
            else
            {
                list1.Add(list2[j]);
                j++;
            }
        }
    }
}