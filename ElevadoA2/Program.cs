using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElevadoA2
{
    internal class Program
    {
        class PowersOfTwo : IEnumerable<int>
        {
            public IEnumerator<int> GetEnumerator()
            {
                return new PowersOfTwoEnumerator();
            }

            System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
            {
                return GetEnumerator();
            }

        }

        class PowersOfTwoEnumerator : IEnumerator<int>
        {
            private int currentPower = 0;
            public int Current => (int)Math.Pow(2, currentPower);
            object System.Collections.IEnumerator.Current => Current;
            public bool MoveNext()
            {
                if (currentPower < Math.Log(int.MaxValue, 2))
                {
                    currentPower++;
                    return true;
                }
                return false;
            }
            public void Reset()
            {
                currentPower = 0;
            }
            public void Dispose()
            {
                // No resources to dispose
            }
        }

        static void Main(string[] args)
        {
            var power = new PowersOfTwo();
            foreach (var p in power)
            {
                Console.WriteLine(p);
            }
        }
    }
}
