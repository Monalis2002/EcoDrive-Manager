namespace EcoDrive.Data
{
    /// <summary>
    /// Generic node for dynamic linked list implementation using pointers (references).
    /// Demonstrates manual memory management in C#.
    /// </summary>
    public class LinkedListNode<T> where T : class
    {
        public T Data { get; set; }
        public LinkedListNode<T>? Next { get; set; }

        public LinkedListNode(T data)
        {
            Data = data;
            Next = null;
        }
    }
}
