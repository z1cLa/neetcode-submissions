public class Solution {
    public int[] TwoSum(int[] numbers, int target) {
        int left = 0;
        int right = numbers.Length - 1;

        while (left < right){
            int sum = numbers[left] + numbers[right];
            if (sum == target)
                return new int[] {left+1, right+1}; // +1 jer je 1-indeksirano

            else if(sum < target)
                left ++; // treba veci zbir
            else if(sum > target)
                right --; // treba manji zbir
        }    
        return new int[] {}; // nikad se ne desi (garantovano rešenje)
    }
}
