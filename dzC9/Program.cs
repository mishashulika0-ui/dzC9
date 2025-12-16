using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace dzC9
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("---- PLUGINS ----");

            var pipeline = new PluginPipeline();
            pipeline.AddPlugin(new UpperCasePlugin());
            pipeline.AddPlugin(new CensorshipPlugin());
            pipeline.AddPlugin(new ReversePlugin());
            pipeline.AddPlugin(new RandomColorPlugin());

            string result = pipeline.Execute("I like pizza and banana");
            Console.WriteLine(result);

            Console.ResetColor();
            Console.WriteLine();


            Console.WriteLine("---- COMMAND ----");

            var collection = new MyCollection<int>();
            var commands = new Stack<ICommand>();

            var add = new AddCommand<int>(collection, 10);
            add.Execute();
            commands.Push(add);

            var remove = new RemoveCommand<int>(collection, 10);
            remove.Execute();
            commands.Push(remove);

            Console.WriteLine("Items count: " + collection.Items.Count);

            commands.Pop().Undo();
            Console.WriteLine("Undo last action. Items count: " + collection.Items.Count);

            Console.WriteLine();


            Console.WriteLine("---- CACHE ----");

            var cache = new MemoryCache<int, int>();
            var service = new MathService(cache);

            Console.WriteLine(service.SlowSquare(5)); 
            Console.WriteLine(service.SlowSquare(5)); 

            Console.WriteLine();


            Console.WriteLine("---- JSON ----");

            var student = new Student
            {
                Id = Guid.NewGuid(),
                Name = "Joe",
                Surname = "Due",
                BirthDate = new DateTime(2000, 5, 12)
            };

            var journal = new StudentJournal();
            journal.Add(student);
            journal.Add(student);

            Console.WriteLine(student.ToJson());
            Console.WriteLine(journal.ToJson());

            Console.ReadKey();
        }
    }



    public interface IPlugin
    {
        string Process(string input);
    }

    public class UpperCasePlugin : IPlugin
    {
        public string Process(string input) => input.ToUpper();
    }

    public class CensorshipPlugin : IPlugin
    {
        private readonly string[] banned = { "pizza", "banana", "orange" };

        public string Process(string input)
        {
            foreach (var word in banned)
                input = input.Replace(word, "🤬", StringComparison.OrdinalIgnoreCase);

            return input;
        }
    }

    public class ReversePlugin : IPlugin
    {
        public string Process(string input)
            => new string(input.Reverse().ToArray());
    }

    public class RandomColorPlugin : IPlugin
    {
        private static readonly Random rnd = new();

        public string Process(string input)
        {
            var colors = Enum.GetValues(typeof(ConsoleColor));
            Console.ForegroundColor = (ConsoleColor)colors.GetValue(rnd.Next(colors.Length));
            return input;
        }
    }

    public class PluginPipeline
    {
        private readonly List<IPlugin> plugins = new();

        public void AddPlugin(IPlugin plugin) => plugins.Add(plugin);

        public string Execute(string input)
        {
            foreach (var plugin in plugins)
                input = plugin.Process(input);

            return input;
        }
    }



    public interface ICommand
    {
        void Execute();
        void Undo();
    }

    public class MyCollection<T>
    {
        private readonly List<T> items = new();

        public void Add(T item) => items.Add(item);
        public void Remove(T item) => items.Remove(item);

        public IReadOnlyList<T> Items => items.AsReadOnly();
    }

    public class AddCommand<T> : ICommand
    {
        private readonly MyCollection<T> collection;
        private readonly T item;

        public AddCommand(MyCollection<T> collection, T item)
        {
            this.collection = collection;
            this.item = item;
        }

        public void Execute() => collection.Add(item);
        public void Undo() => collection.Remove(item);
    }

    public class RemoveCommand<T> : ICommand
    {
        private readonly MyCollection<T> collection;
        private readonly T item;

        public RemoveCommand(MyCollection<T> collection, T item)
        {
            this.collection = collection;
            this.item = item;
        }

        public void Execute() => collection.Remove(item);
        public void Undo() => collection.Add(item);
    }



    public interface ICache<TKey, TValue>
    {
        void Set(TKey key, TValue value);
        TValue Get(TKey key);
        bool Exist(TKey key);
    }

    public class MemoryCache<TKey, TValue> : ICache<TKey, TValue>
    {
        private readonly Dictionary<TKey, TValue> cache = new();

        public void Set(TKey key, TValue value) => cache[key] = value;
        public TValue Get(TKey key) => cache[key];
        public bool Exist(TKey key) => cache.ContainsKey(key);
    }

    public class MathService
    {
        private readonly ICache<int, int> cache;

        public MathService(ICache<int, int> cache)
        {
            this.cache = cache;
        }

        public int SlowSquare(int x)
        {
            if (cache.Exist(x))
                return cache.Get(x);

            int result = x * x;
            cache.Set(x, result);
            return result;
        }
    }


    public interface IJson
    {
        string ToJson();
    }

    public class Student : IJson
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Surname { get; set; }
        public DateTime BirthDate { get; set; }

        public string ToJson()
        {
            return $@"{{
  ""Id"" : ""{Id}"",
  ""Name"" : ""{Name}"",
  ""Surname"" : ""{Surname}"",
  ""BirthDate"" : ""{BirthDate:dd-MM-yyyy}""
}}";
        }
    }

    public class StudentJournal : IJson
    {
        private readonly List<Student> students = new();

        public void Add(Student student) => students.Add(student);

        public string ToJson()
        {
            var sb = new StringBuilder();
            sb.AppendLine("[");
            for (int i = 0; i < students.Count; i++)
            {
                sb.Append(students[i].ToJson());
                if (i < students.Count - 1)
                    sb.AppendLine(",");
            }
            sb.AppendLine("]");
            return sb.ToString();
        }
    }
}
