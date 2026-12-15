using System;
using System.Collections.Generic;
using System.Text;

namespace ConsoleApp1.Generics.Service
{
    class CalculationService
    {
        public T Max<T>(List<T> list) where T : IComparable
        {
            if (list.Count == 0)
            {
                throw new ArgumentException("The list cannot be emoty.");
            }

            // primeiro elemento da lista
            T max = list[0];
            // procura elementos maiores que o salvo em max
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].CompareTo(max) > 0) max = list[i];
            }

            return max;
        }
    }
}
