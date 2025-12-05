using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Simple singly linked list (generic).
    internal class LinkedList<T>
    {
        private class Element
        {
            public T Data;
            public Element? Next;

            public Element(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Element? _head;
        private int _count;

        public LinkedList()
        {
            _head = null;
            _count = 0;
        }

        public bool IsEmpty
        {
            get { return _head == null; }
        }

        public int Count
        {
            get { return _count; }
        }

        // Add a value to the front of the list.
        public void PushFront(T value)
        {
            Element newElement = new Element(value);
            newElement.Next = _head;
            _head = newElement;
            _count++;
        }

        // Remove the first element if it exists.
        public bool PopFront(out T value)
        {
            if (_head == null)
            {
                value = default!;
                return false;
            }

            value = _head.Data;
            _head = _head.Next;
            _count--;

            return true;
        }

        // Add a value to the end of the list.
        public void PushBack(T value)
        {
            Element newElement = new Element(value);

            if (_head == null)
            {
                _head = newElement;
                _count++;
                return;
            }

            Element currentElement = _head;
            while (currentElement.Next != null)
            {
                currentElement = currentElement.Next;
            }

            currentElement.Next = newElement;
            _count++;
        }

        // Look at the first value without removing it.
        public bool PeekFront(out T value)
        {
            if (_head == null)
            {
                value = default!;
                return false;
            }

            value = _head.Data;
            return true;
        }

        // Check if the list contains a value.
        public bool Contains(T value)
        {
            Element? currentElement = _head;

            EqualityComparer<T> comparer = EqualityComparer<T>.Default;

            while (currentElement != null)
            {
                if (comparer.Equals(currentElement.Data, value))
                {
                    return true;
                }

                currentElement = currentElement.Next;
            }

            return false;
        }

        // Iterate through all values in the list.
        public IEnumerable<T> AsEnumerable()
        {
            Element? currentElement = _head;

            while (currentElement != null)
            {
                yield return currentElement.Data;
                currentElement = currentElement.Next;
            }
        }
    }
}
