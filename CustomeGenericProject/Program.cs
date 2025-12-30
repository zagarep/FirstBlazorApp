using System;

namespace GenericDatabaseApp
{


    public class Database<TKey, TValue>
    {
        private TKey[] keys;
        private TValue[] values;
        private int count;
        private int capacity;

        public int Count => count;

        public Database(int initialCapacity = 4)
        {
            capacity = initialCapacity;
            keys = new TKey[capacity];
            values = new TValue[capacity];
            count = 0;
        }

        public void Add(TKey key, TValue value)
        {
            if (count == capacity)
                Resize(capacity * 2);

            keys[count] = key;
            values[count] = value;
            count++;
            Console.WriteLine("A pair of key/value has been added to the database.");
        }

        public bool Remove(TKey key)
        {
            int index = IndexOf(key);
            if (index == -1)
                return false;

            // Shift elements left
            for (int i = index; i < count - 1; i++)
            {
                keys[i] = keys[i + 1];
                values[i] = values[i + 1];
            }

            count--;

            if (count > 0 && count < capacity / 4)
                Resize(capacity / 2);

            return true;
        }

        public bool TryGetValue(TKey key, out TValue value)
        {
            int index = IndexOf(key);
            if (index != -1)
            {
                value = values[index];
                return true;
            }

            value = default;
            return false;
        }

        private int IndexOf(TKey key)
        {
            for (int i = 0; i < count; i++)
            {
                if (keys[i].Equals(key))
                    return i;
            }
            return -1;
        }

        private void Resize(int newCapacity)
        {
            TKey[] newKeys = new TKey[newCapacity];
            TValue[] newValues = new TValue[newCapacity];

            for (int i = 0; i < count; i++)
            {
                newKeys[i] = keys[i];
                newValues[i] = values[i];
            }

            keys = newKeys;
            values = newValues;
            capacity = newCapacity;
        }
    }


    public static class Utility
    {
        public static void Swap<T>(ref T a, ref T b)
        {
            T temp = a;
            a = b;
            b = temp;
        }
    }

    public class CustomClass
    {
        public int Value { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Database<int, string> db = new Database<int, string>();

            db.Add(1, "One");
            db.Add(2, "Two");
            db.Add(3, "Three");
            db.Add(4, "Four");

            Console.WriteLine("\nBefore remove:");
            Console.WriteLine("Count: " + db.Count);

            if (db.TryGetValue(2, out string result))
            {
                Console.WriteLine("Value for key 2: " + result);
            }

            db.Remove(3);

            Console.WriteLine("\nAfter remove:");
            Console.WriteLine("Count: " + db.Count);

            // Swap int values
            int a = 1, b = 2;
            Utility.Swap(ref a, ref b);
            Console.WriteLine($"a = {a}, b = {b}");

            // Swap custom class objects
            CustomClass c1 = new CustomClass() { Value = 1 };
            CustomClass c2 = new CustomClass() { Value = 2 };
            Utility.Swap(ref c1, ref c2);
            Console.WriteLine($"c1.Value = {c1.Value}, c2.Value = {c2.Value}");
        }
    }
}


