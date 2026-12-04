public class Solution {
    public int LongestConsecutive(int[] nums) {
        HashSet<int> set = new HashSet<int>(nums);  // svi brojevi, O(1) je provera
        int longest = 0;

        foreach(int n in set){
            if(!set.Contains(n - 1)){ // n je pocetak lanca
                int length = 1; 
                int current = n;
                while (set.Contains(current + 1)){ // produzavaj lanac
                    current++;
                    length++;
                }
                longest = Math.Max(longest, length);
            }
        }
        return longest;
    }
}

/*
n=2:  je li 1 u setu? NE → početak!
      broji: 2→ima 3 →ima 4 →ima 5 →nema 6. dužina = 4
      longest = 4

n=20: je li 19 u setu? NE → početak
      broji: 20→nema 21. dužina = 1
      longest ostaje 4

n=4:  je li 3 u setu? DA → nije početak → preskoči

n=10: je li 9 u setu? NE → početak
      broji: 10→nema 11. dužina = 1

n=3:  je li 2 u setu? DA → preskoči

n=5:  je li 4 u setu? DA → preskoči

rezultat: 4   ✓  (lanac [2,3,4,5])
*/