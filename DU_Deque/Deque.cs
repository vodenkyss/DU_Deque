using System;
using System.Collections;
using System.Collections.Generic;




namespace DU_Deque
{
    public class Deque<T>: IDeque<T>

    {
        private T[] _buffer;
        private int _head;
        private int _tail;
        private int _count;

        public int Count => _count;
        public int Capacity => _buffer.Length;

        public Deque(int capacity = 4)
        {
            _buffer = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        public void Clear()
        {
            _buffer = new T[4];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        private void Resize()
        {
            T[] newArr = new T[_buffer.Length * 2];
            int i = 0;

            foreach (var item in this)
            {
                newArr[i] = item;
                i++;
            }

            _buffer = newArr;
            _head = 0;
            _tail = _count;
        }

        public void AddLast(T item)
        {
            if (_count == _buffer.Length)
                Resize();

            _buffer[_tail] = item;
            _tail = (_tail + 1) % _buffer.Length;
            _count++;
        }

        public void AddFirst(T item)
        {
            if (_count == _buffer.Length)
                Resize();

            _head = (_head - 1 + _buffer.Length) % _buffer.Length;
            _buffer[_head] = item;
            _count++;
        }

        public T RemoveFirst()
        {
            if (_count == 0) throw new InvalidOperationException("Deque empty");

            T val = _buffer[_head];
            _head = (_head + 1) % _buffer.Length;
            _count--;
            return val;
        }

        public T RemoveLast()
        {
            if (_count == 0) throw new InvalidOperationException("Deque empty");

            _tail = (_tail - 1 + _buffer.Length) % _buffer.Length;
            T val = _buffer[_tail];
            _count--;
            return val;
        }

        public T PeekFirst()
        {
            if (_count == 0) throw new InvalidOperationException("Deque empty");
            return _buffer[_head];
        }

        public T PeekLast()
        {
            if (_count == 0) throw new InvalidOperationException("Deque empty");
            return _buffer[(_tail - 1 + _buffer.Length) % _buffer.Length];
        }

        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException();
                return _buffer[(_head + index) % _buffer.Length];
            }
            set
            {
                if (index < 0 || index >= _count) throw new ArgumentOutOfRangeException();
                _buffer[(_head + index) % _buffer.Length] = value;
            }
        }

        public bool Contains(T item)
        {
            var cmp = EqualityComparer<T>.Default;
            foreach (var x in this)
            {
                if (cmp.Equals(x, item)) return true;
            }
            return false;
        }

        public void CopyTo(T[] array, int arrayIndex)
        {
            foreach (var item in this)
            {
                array[arrayIndex++] = item;
            }
        }

        public IEnumerator<T> GetEnumerator()
        {
            return new DequeEnumerator<T>(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
