public class Solution {
    public bool IsValidSudoku(char[][] board) {
        HashSet<string> seen = new HashSet<string>();
        for(int r = 0; r < 9; r++)
        {
            for(int c = 0; c < 9; c++)
            {
                char val = board[r][c];
                if (val == '.')continue; // empty,skip;

                string rowKey = val + "red" + r;
                string colKey = val + "kol" + c;
                string boxKey = val + "kut" + (r/3) + "," + (c/3);

                if(!seen.Add(rowKey) || !seen.Add(colKey) || !seen.Add(boxKey))
                return false;
            }
        }
        return true;
    }
}
