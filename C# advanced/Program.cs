namespace C__advanced
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Question 1
            /*
            Q1: What is a generic class? Why use generics?

            Answer:

            A generic class is a class that can work with different data types by using
            a type parameter (usually written as T). The actual data type is specified
            when the class is used.

            Example:
            List<int>, List<string>, Dictionary<int,string>

            Why we use Generics:
            1. Code Reusability – one class can work with many data types.
            2. Type Safety – prevents type casting errors at compile time.
            3. Better Performance – avoids boxing and unboxing operations.
            4. Cleaner and more maintainable code.

            Example of a Generic Class:
            */
            //public class Box<T>
            //        {
            //            public T Value;

            //            public void SetValue(T value)
            //            {
            //                Value = value;
            //            }

            //            public T GetValue()
            //            {
            //                return Value;
            //            }
            //        }
            #endregion
            #region Question 2
            /*
            Q2: Write a generic class Container<T> with Add and Get methods.
            */

            //public class Container<T>
            //        {
            //            private T item;

            //            public void Add(T value)
            //            {
            //                item = value;
            //            }

            //            public T Get()
            //            {
            //                return item;
            //            }
            //        }
            #endregion

            #region Question 3
            /*
            Q3: What are multiple type parameters? Write Pair<TKey, TValue>.

            Answer:
            Multiple type parameters allow a generic class to work with more than one type.
            */

            //public class Pair<TKey, TValue>
            //        {
            //            public TKey Key;
            //            public TValue Value;

            //            public Pair(TKey key, TValue value)
            //            {
            //                Key = key;
            //                Value = value;
            //            }
            //        }
            #endregion
            #region Question 4
            /*
            Q4: What is a generic method? Write Swap<T> method.

            Answer:
            A generic method allows using type parameters in a method.
            */

            //public static void Swap<T>(ref T a, ref T b)
            //        {
            //            T temp = a;
            //            a = b;
            //            b = temp;
            //        }
            #endregion
            #region Question 5
            /*
            Q5: Write a generic method FindMax<T> that finds maximum value.
            */

            //public static T FindMax<T>(T a, T b) where T : IComparable<T>
            //        {
            //            return a.CompareTo(b) > 0 ? a : b;
            //        }
            #endregion
            #region Q6
            /*
            Q6: What is a generic interface? Write IRepository<T>.

            Answer:
            A generic interface defines operations using a generic type parameter.
            */

            //public interface IRepository<T>
            //        {
            //            void Add(T item);
            //            void Remove(T item);
            //            T Get(int id);
            //        }
            #endregion
            #region Q7
            /*
            Q7: What is the 'struct' constraint?

            Answer:
            The struct constraint restricts the type to value types only.
            */

            //public static void PrintValue<T>(T value) where T : struct
            //        {
            //            Console.WriteLine(value);
            //        }
            #endregion

            #region Q8
            /*
            Q8: What is the 'class' constraint?

            Answer:
            The class constraint restricts the type to reference types only.
            */

            //public static void PrintReference<T>(T obj) where T : class
            //        {
            //            Console.WriteLine(obj);
            //        }
            #endregion

            #region Q9
            /*
            Q9: What is the 'new()' constraint?

            Answer:
            It requires that the type has a parameterless constructor.
            */

            //public static T CreateObject<T>() where T : new()
            //        {
            //            return new T();
            //        }
            #endregion
            #region Q10
            /*
            Q10: What is the interface constraint?
            */

            //public static void Compare<T>(T a, T b) where T : IComparable
            //        {
            //            Console.WriteLine(a.CompareTo(b));
            //        }
            #endregion
            #region Q11
            /*
            Q11: What is the base class constraint?
            */

            //public class Animal
            //        {
            //            public void Speak()
            //            {
            //                Console.WriteLine("Animal speaking");
            //            }
            //        }

            //        public static void ShowAnimal<T>(T animal) where T : Animal
            //        {
            //            animal.Speak();
            //        }
            #endregion

            #region Q12
            /*
            Q12: How do you apply multiple constraints?
            */

            //public static void Example<T>(T obj)
            //    where T : Animal, IComparable, new()
            //        {
            //            T instance = new T();
            //        }
            #endregion
            #region Q13
            /*
            Q13: What does the 'default' keyword do in generics?

            Answer:
            default returns the default value of a type.

            int -> 0
            bool -> false
            reference type -> null
            */

            //public static T GetDefault<T>()
            //        {
            //            return default;
            //        }
            #endregion

            #region Q14
            /*
            Q14: Write a SafeList<T> that returns default when index is invalid.
            */

            //public class SafeList<T>
            //        {
            //            private List<T> items = new List<T>();

            //            public void Add(T item)
            //            {
            //                items.Add(item);
            //            }

            //            public T Get(int index)
            //            {
            //                if (index < 0 || index >= items.Count)
            //                    return default;

            //                return items[index];
            //            }
            //        }
            #endregion
            #region Q15
            /*
            Q15: What is covariance?

            Answer:
            Covariance allows using a more derived type.
            The keyword used is 'out'.
            */

            //public interface ICovariant<out T>
            //        {
            //            T Get();
            //        }
            #endregion

            #region Q16
            /*
            Q16: What is contravariance?

            Answer:
            Contravariance allows using a less derived type.
            The keyword used is 'in'.
            */

            //public interface IContravariant<in T>
            //        {
            //            void Set(T value);
            //        }
            #endregion

            #region Q17
            /*
            Q17: Difference between covariance and contravariance.

            Covariance:
            Uses 'out'
            Used for return types.

            Contravariance:
            Uses 'in'
            Used for input parameters.
            */
            #endregion
            #region Q18
            /*
            Q18: How do static members work in generic types?

            Answer:
            Static members are separate for each generic type.

            Example:
            GenericClass<int> has its own static value.
            GenericClass<string> has another static value.
            */

            //public class GenericClass<T>
            //        {
            //            public static int Counter;
            //        }
            #endregion

            #region Q19
            /*
            Q19: How can you inherit from a generic class?

            */
            // You can specify the type parameter when inheriting.
            // Example:

            //public class BaseClass<T>
            //        {
            //            public T Data;
            //        }

            //        public class DerivedClass : BaseClass<int>
            //        {

            //        }
            #endregion


            #region Q20
            /*
            Q20: Create a generic Cache<TKey,TValue>.
            */

            //public class Cache<TKey, TValue>
            //        {
            //            private Dictionary<TKey, TValue> storage = new Dictionary<TKey, TValue>();

            //            public void Add(TKey key, TValue value)
            //            {
            //                storage[key] = value;
            //            }

            //            public TValue Get(TKey key)
            //            {
            //                if (storage.ContainsKey(key))
            //                    return storage[key];

            //                return default;
            //            }

            //            public void Remove(TKey key)
            //            {
            //                storage.Remove(key);
            //            }

            //            public bool Contains(TKey key)
            //            {
            //                return storage.ContainsKey(key);
            //            }
            //        }
            #endregion
        }
    }
}
