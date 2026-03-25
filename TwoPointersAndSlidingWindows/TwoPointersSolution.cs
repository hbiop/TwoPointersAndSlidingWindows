using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace TwoPointersAndSlidingWindows
{
    public static class TwoPointersSolution
    {
        public static bool CanConstruct(string ransomNote, string magazine)
        {
            char[] ransomNoteChars = ransomNote.ToCharArray();
            char[] magazineChars = magazine.ToCharArray();
            Array.Sort(ransomNoteChars);
            Array.Sort(magazineChars);
            int i = 0; 
            int j = 0;

            while (i < ransomNoteChars.Length && j < magazineChars.Length)
            {
                if (ransomNoteChars[i] == magazineChars[j])
                {
                    i++;
                    j++;
                }
                else if (ransomNoteChars[i] < magazineChars[j])
                {
                    return false;
                }
                else
                {
                    j++;
                }
            }

            return i == ransomNoteChars.Length;
        }

        public static int FindLucky(int[] arr)
        {
            if (arr == null || arr.Length == 0)
            {
                return -1; 
            }
            arr.Sort();
            int slow = 0;
            int fast = 1;
            for(;fast < arr.Length; fast++)
            {
                if (arr[fast] != arr[slow])
                {
                    if(fast - slow == arr[slow])
                    {
                        return arr[slow];
                    }
                    slow = fast;
                }
            }
            if (fast - slow == arr[slow])
            {
                return arr[slow];
            }
            return -1;
        }
    }
}
