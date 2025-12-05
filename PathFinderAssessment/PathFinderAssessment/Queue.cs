using System;
using System.Collections.Generic;

namespace PathFinderAssessment
{
    // Queue adapter built on top of LinkedList (FIFO).
    internal class Queue<T>
    {
        private LinkedList<T> _list;

        public Queue()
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

        // Add a value to the back of the queue.
        public void Enqueue(T value)
        {
            _list.PushBack(value);
        }

        // Remove a value from the front of the queue.
        public T Dequeue()
        {
            if (!_list.PopFront(out T value))
            {
                throw new InvalidOperationException("Queue is empty.");
            }

            return value;
        }

        // Iterate over the values in the queue.
        public IEnumerable<T> Items
        {
            get { return _list.AsEnumerable(); }
        }
    }
}
