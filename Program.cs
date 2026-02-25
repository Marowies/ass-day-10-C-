namespace ass_day_10
{
    public class Employee : ICloneable
    {
        public string Name { get; set; }
        public double Salary { get; set; }

        public object Clone()
        {
            return new Employee { Name = this.Name, Salary = this.Salary };
        }
    }
    public class SortingAlgorithm<T>
    {
        public void Sort(T[] array, Func<T, T, bool> compare)
        {
            for (int i = 0; i < array.Length - 1; i++)
            {
                for (int j = 0; j < array.Length - i - 1; j++)
                {
                    if (compare(array[j], array[j + 1]))
                    {
                        Swap(ref array[j], ref array[j + 1]);
                    }
                }
            }
        }

        public void Swap<U>(ref U a, ref U b)
        {
            U temp = a;
            a = b;
            b = temp;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            Employee[] employees =
            {
                new Employee { Name = "Ali", Salary = 5000 },
                new Employee { Name = "Omar", Salary = 3000 },
                new Employee { Name = "Sara", Salary = 7000 }
            };

            SortingAlgorithm<Employee> sorter = new SortingAlgorithm<Employee>();

            sorter.Sort(employees, (x, y) => x.Salary > y.Salary);
        }
    }
}
