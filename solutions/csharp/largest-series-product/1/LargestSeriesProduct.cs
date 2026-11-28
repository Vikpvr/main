using System;
using System.Linq;

public static class LargestSeriesProduct
{
    public static long GetLargestProduct(string digits, int span)
    {
        if (span < 0)
            throw new ArgumentException("Span cannot be negative.");

        if (span > digits.Length)
            throw new ArgumentException("Span cannot be larger than digits length.");

        if (digits.Any(c => !char.IsDigit(c)))
            throw new ArgumentException("Digits string can only contain digits.");

        if (span == 0)
            return 1;

        long maxProduct = 0;

        for (int i = 0; i <= digits.Length - span; i++)
        {
            long currentProduct = 1;

            for (int j = 0; j < span; j++)
            {
                currentProduct *= (digits[i + j] - '0');
            }

            if (currentProduct > maxProduct)
            {
                maxProduct = currentProduct;
            }
        }

        return maxProduct;
    }
}