using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DU_Deque
{
    public interface IDeque<T>: IEnumerable<T>
    {
        int Count { get; }
        int Capacity { get; }

        void Clear();

        void AddFirst(T item);
        void AddLast(T item);

        T RemoveFirst();
        T RemoveLast();

        T PeekFirst();
        T PeekLast();

        T this[int index] { get; set; }

        bool Contains(T item);
        void CopyTo(T[] array, int arrayIndex);
    }
}
