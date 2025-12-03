using System.Collections.Generic;

public static class NeighborCounter
{
    public static int Count(LinkedList<int> list)
    {
        int count = 0;

        if (list == null || list.Count < 3)
        {
            return 0;
        }

        LinkedListNode<int> current = list.First.Next;

        while (current != null && current.Next != null)
        {
            if (current.Previous.Value == current.Next.Value)
            {
                count++;
            }
            current = current.Next;
        }

        return count;
    }
}