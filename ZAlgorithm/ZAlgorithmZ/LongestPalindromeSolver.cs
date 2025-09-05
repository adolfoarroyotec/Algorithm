using System;

/// <summary>
/// Clase para encontrar el palíndromo más largo en una cadena usando el algoritmo Z.
/// </summary>
public class LongestPalindromeSolver
{
    /// <summary>
    /// Encuentra el palíndromo más largo en la cadena dada y muestra resultados intermedios.
    /// </summary>
    /// <param name="s">Cadena de entrada</param>
    /// <returns>Palíndromo más largo</returns>
    public static string FindLongestPalindrome(string s)
    {
        // Construimos una nueva cadena: original + '$' + reversa
        string rev = Reverse(s);
        string combined = s + "$" + rev;
        Console.WriteLine($"\nCadena combinada para palíndromo: {combined}");
        int[] Z = ZAlgorithm.CalculateZ(combined);
        int maxLen = 0;
        int pos = 0;
        // Buscamos el valor máximo de Z en la segunda parte (reversa)
        for (int i = s.Length + 1; i < combined.Length; i++)
        {
            if (Z[i] > maxLen)
            {
                maxLen = Z[i];
                pos = i;
                Console.WriteLine($"  Nuevo máximo Z[{i}] = {Z[i]}");
            }
        }
        // El palíndromo más largo está al inicio de la cadena original
        string palindrome = s.Substring(0, maxLen);
        Console.WriteLine($"\nPalíndromo más largo encontrado: {palindrome}");
        return palindrome;
    }

    /// <summary>
    /// Invierte una cadena.
    /// </summary>
    /// <param name="s">Cadena de entrada</param>
    /// <returns>Cadena invertida</returns>
    private static string Reverse(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }
}
