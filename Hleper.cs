using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Generic_Rev
{
    public class Hleper
    {
        // public static int seaercharr<T>(T[] arr, T value)
        //     {
        //        if (arr == null)
        //            return -1;

        //        for (int i = 0; i < arr.Length; i++)
        //        {
        //            if (value.Equals(arr[i]))

        //                return i;

        //        }
        //       return -1;




        //}
        public static void BubbleSort(int[] arr)
        {
            for (int i = 0; i < arr.Length - 1; i++)
            {
                for (int j = 0; j < arr.Length - 1 - i; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;
                    }
                }
            }
        }

    }
}
