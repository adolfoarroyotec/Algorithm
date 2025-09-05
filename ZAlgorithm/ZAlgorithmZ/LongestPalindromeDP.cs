using System;

/// <summary>
/// Clase para encontrar el palíndromo más largo en una cadena usando programación dinámica.
/// </summary>
public class LongestPalindromeDP
{
    /// <summary>
    /// Encuentra el palíndromo más largo en la cadena dada usando programación dinámica.
    /// </summary>
    /// <param name="s">Cadena de entrada</param>
    /// <returns>Palíndromo más largo</returns>
    public static string FindLongestPalindrome(string s)
    {
        int n = s.Length;
        if (n == 0) return "";

        // dp[i, j] será true si la subcadena s[i..j] es un palíndromo
        bool[,] dp = new bool[n, n];
        int start = 0; // posición inicial del palíndromo más largo
        int maxLen = 1; // longitud máxima encontrada

        // Todas las subcadenas de longitud 1 son palíndromos
        for (int i = 0; i < n; i++)
        {
            dp[i, i] = true;
        }

        // Verificamos subcadenas de longitud 2
        for (int i = 0; i < n - 1; i++)
        {
            if (s[i] == s[i + 1])
            {
                dp[i, i + 1] = true;
                start = i;
                maxLen = 2;
            }
        }

        // Verificamos subcadenas de longitud mayor a 2
        for (int len = 3; len <= n; len++)
        {
            for (int i = 0; i <= n - len; i++)
            {
                int j = i + len - 1; // posición final
                // Si los extremos coinciden y la subcadena interna es palíndromo
                if (s[i] == s[j] && dp[i + 1, j - 1])
                {
                    dp[i, j] = true;
                    start = i;
                    maxLen = len;
                }
            }
        }

        // Mostramos la matriz DP (opcional, para depuración)
        Console.WriteLine("\nMatriz DP de palíndromos:");
        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
            {
                Console.Write(dp[i, j] ? "1 " : "0 ");
            }
            Console.WriteLine();
        }

        string palindrome = s.Substring(start, maxLen);
        Console.WriteLine($"\nPalíndromo más largo encontrado (DP): {palindrome}");
        return palindrome;
    }
}
