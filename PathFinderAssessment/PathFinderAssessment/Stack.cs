using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Stack adapter built on top of LinkedList (LIFO).
    internal class Stack<T>
    {
        private LinkedList<T> _list;

        public Stack()
        {
            _list = new LinkedList<T>();
        }

        public bool IsEmpty
        {
            get { return _list.IsEmpty; }
        }

        public int Count
        {
            get { return _list.Count; }
        }

        // Push a value on to the stack.
        public void Push(T value)
        {
            _list.PushFront(value);
        }

        // Pop a value from the stack.
        public T Pop()
        {
            if (!_list.PopFront(out T value))
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return value;
        }

        // Iterate over the values on the stack.
        public IEnumerable<T> Items
        {
            get { return _list.AsEnumerable(); }
        }
    }
}
