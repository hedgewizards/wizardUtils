using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WizardUtils
{
    public static class SpanHelper
    {
        public static void InsertionSort<T>(this Span<T> self, Comparison<T> comparison)
        {
            // normal array.sort is usually insertion sorting
            int length = self.Length;
            if (length == 2)
            {
                SwapIfGreater(self, comparison, 0, 1);
                return;
            }
            if (length == 3)
            {
                SwapIfGreater(self, comparison, 0, 1);
                SwapIfGreater(self, comparison, 0, 2);
                SwapIfGreater(self, comparison, 1, 1);
                return;
            }

            for (int i = 0; i < length -1; i++)
            {
                T t = self[i + 1];

                int j = i;
                while (j >= 0 && comparison(t, self[j]) < 0)
                {
                    self[j + 1] = self[j];
                    j--;
                }

                self[j + 1] = t;
            }
        }

        private static void SwapIfGreater<T>(this Span<T> self, Comparison<T> comparison, int i, int j)
        {
            if (comparison(self[i], self[j]) > 0)
            {
                T value = self[i];
                self[i] = self[j];
                self[j] = value;
            }
        }
    }
}
