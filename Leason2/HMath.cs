using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Leaspm2
{
    internal class HMath : Leason1.MMath
    {

        public int testSum(int[] numbers)
        {
            return sum(numbers);
        }

        public string text()
        {
            return "Выводимый текст";
        }

        public int[] getArray()
        {
            Console.Write("Введите длинну массива ");
            int count;
            try
            {
                count = Convert.ToInt32(Console.ReadLine());
            }
            catch
            {
                return getArray();
            }
            
            if (count <= 0)
            {
                return getArray();
            }
            var array = new int[count];
            for (int i = 0; i < Convert.ToInt32(count); i++)
            {
                Console.Write($"Заполните число {i+1}: ");
                array[i] = Convert.ToInt32(Console.ReadLine());
            }
            return array;
        }

    }
}