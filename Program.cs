var solution = new Solution();
var input = 0xF0F0F0F0; // 1111 0000 1111 0000 1111 0000 1111 0000
var output = solution.ReverseBits(input);

Console.WriteLine($"Input:  {Convert.ToString(input, 2).PadLeft(32, '0')}");
Console.WriteLine($"Output: {Convert.ToString(output, 2).PadLeft(32, '0')}");

public class Solution
{
    public uint ReverseBits(uint n)
    {
        // Swap 16-bit halves
        n = (n >> 16) | (n << 16);
        // Swap 8-bit groups
        n = ((n & 0xFF00FF00) >> 8) | ((n & 0x00FF00FF) << 8);
        // Swap 4-bit groups
        n = ((n & 0xF0F0F0F0) >> 4) | ((n & 0x0F0F0F0F) << 4);
        // Swap 2-bit groups
        n = ((n & 0xCCCCCCCC) >> 2) | ((n & 0x33333333) << 2);
        // Swap adjacent bits
        n = ((n & 0xAAAAAAAA) >> 1) | ((n & 0x55555555) << 1);
        return n;
    }
}