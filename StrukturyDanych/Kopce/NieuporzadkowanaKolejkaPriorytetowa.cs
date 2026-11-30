using StrukturyDanych.Abstractions;

namespace StrukturyDanych.Heaps;

public class UnsortedListPriorityQueue<T> : IPriorityQueue<T> where T : IComparable<T>
{
    List<T> heap = new List<T>();
    public void Insert(T item)
    {
        heap.Add(item);
        
    }
    public T DeleteMax()
    {
        if (heap.Count == 0)
        {
            throw new InvalidOperationException("Heap is empty");
        }
        T  max =  heap[0];
        int maxIndex = 0;
        
        for (int i = 0; i < heap.Count; i++)
        {
            if (heap[i].CompareTo(max) > 0)  
            {
                maxIndex = i;
                max = heap[i];
                
            }
            
        }

        heap.RemoveAt(maxIndex);
        return max;

    }
    


}