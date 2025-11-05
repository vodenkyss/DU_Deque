using System;
using System.Collections;
using System.Collections.Generic;


namespace DU_Deque
{
    public class DequeEnumerator<T> : IEnumerator<T>    
    {
        private Deque<T> _deque;
        private int _index;
        private T _current;

        public DequeEnumerator(Deque<T> deque)
        {
            _deque = deque;
            _index = -1;
        }

        public T Current => _current;
        object IEnumerator.Current => Current;

        public bool MoveNext()
        {
            _index++;
            if (_index >= _deque.Count)
                return false;

            _current = _deque[_index];
            return true;
        }

        public void Reset()
        {
            _index = -1;
        }

        public void Dispose() { }
    }
}
