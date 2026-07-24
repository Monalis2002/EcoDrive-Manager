namespace EcoDrive.Data
{
    /// <summary>
    /// Custom dynamic linked list implementation for inventory management.
    /// Demonstrates manual memory management and dynamic data structures.
    /// </summary>
    public class DynamicLinkedList<T> where T : class
    {
        private LinkedListNode<T>? head;
        private int count;

        public int Count => count;
        public bool IsEmpty => head == null;

        public DynamicLinkedList()
        {
            head = null;
            count = 0;
        }

        /// <summary>
        /// Add element to the front of the list (O(1) operation).
        /// </summary>
        public void AddFirst(T data)
        {
            var newNode = new LinkedListNode<T>(data);
            newNode.Next = head;
            head = newNode;
            count++;
        }

        /// <summary>
        /// Add element to the end of the list (O(n) operation).
        /// </summary>
        public void AddLast(T data)
        {
            var newNode = new LinkedListNode<T>(data);
            
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                var current = head;
                while (current.Next != null)
                    current = current.Next;
                current.Next = newNode;
            }
            count++;
        }

        /// <summary>
        /// Remove element from the front of the list.
        /// </summary>
        public T? RemoveFirst()
        {
            if (head == null)
                return null;

            T data = head.Data;
            head = head.Next;
            count--;
            return data;
        }

        /// <summary>
        /// Remove specific element by reference.
        /// </summary>
        public bool Remove(T data)
        {
            if (head == null)
                return false;

            if (head.Data == data)
            {
                head = head.Next;
                count--;
                return true;
            }

            var current = head;
            while (current.Next != null)
            {
                if (current.Next.Data == data)
                {
                    current.Next = current.Next.Next;
                    count--;
                    return true;
                }
                current = current.Next;
            }

            return false;
        }

        /// <summary>
        /// Get all elements as array for easier manipulation.
        /// </summary>
        public T[] ToArray()
        {
            var array = new T[count];
            var current = head;
            int index = 0;

            while (current != null)
            {
                array[index++] = current.Data;
                current = current.Next;
            }

            return array;
        }

        /// <summary>
        /// Enumerate through all elements in the list.
        /// </summary>
        public IEnumerator<T> GetEnumerator()
        {
            var current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        /// <summary>
        /// Clear all elements from the list (proper memory cleanup).
        /// </summary>
        public void Clear()
        {
            head = null;
            count = 0;
            GC.Collect(); // Force garbage collection for memory cleanup
        }

        public override string ToString()
        {
            return $"LinkedList<{typeof(T).Name}> - Count: {count}";
        }
    }
}
