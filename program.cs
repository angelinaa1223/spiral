using System;

public class SpiralMatrix
{
    public static int[,] GetMatrix(int size)
    {
        int[,] matrix = new int[size, size];
        if (size <= 0)
        {
            return matrix;
        }

        int top = 0;
        int bottom = size - 1;
        int left = 0;
        int right = size - 1;
        int num = 1;

        while (top <= bottom && left <= right)
        {
            for (int col = left; col <= right; col++)
            {
                matrix[top, col] = num++;
            }
            top++;

            for (int row = top; row <= bottom; row++)
            {
                matrix[row, right] = num++;
            }
            right--;

            if (top <= bottom)
            {
                for (int col = right; col >= left; col--)
                {
                    matrix[bottom, col] = num++;
                }
                bottom--;
            }

            if (left <= right)
            {
                for (int row = bottom; row >= top; row--)
                {
                    matrix[row, left] = num++;
                }
                left++;
            }
        }

        return matrix;
    }
}﻿
