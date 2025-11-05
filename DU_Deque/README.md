# Deque<T> domácí úkol

Implementace obousměrné fronty (deque) pomocí kruhového pole.  
Bez použití List/Queue/LinkedList.

## Funkce
- AddFirst / AddLast
- RemoveFirst / RemoveLast (s výjimkami)
- PeekFirst / PeekLast
- Indexer
- Contains, CopyTo
- foreach funguje (vlastní enumerátor)

## Limitace
- Není thread-safe
- Jednoduchý grow (2×)
- Reset enumerátoru jen základní
