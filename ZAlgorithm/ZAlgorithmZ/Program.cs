
using System;

/// <summary>
/// Programa principal para probar los algoritmos.
/// </summary>
class Program
{
    // Constantes de ejemplo
    public const string Example1 = "abra$abracadabra";
    public const string Example2 = "racecar";
    public const string Example3 = "banana";
    public const string Example4 = "abacdfgdcaba";

    static void Main(string[] args)
    {
        // Ejemplo 1: Algoritmo Z
        Console.WriteLine("\n--- Ejemplo Algoritmo Z ---");
        ZAlgorithm.CalculateZ(Example1);

        // Ejemplo 2: Palíndromo más largo
        Console.WriteLine("\n--- Ejemplo Palíndromo más largo ---");
        Console.WriteLine($"Cadena: {Example2}");
        LongestPalindromeSolver.FindLongestPalindrome(Example2);

        // Ejemplo 3: Otro palíndromo
        Console.WriteLine("\n--- Otro ejemplo de palíndromo ---");
        Console.WriteLine($"Cadena: {Example3}");
        LongestPalindromeSolver.FindLongestPalindrome(Example3);

        // Ejemplo 4: Cadena sin palíndromo completo
        Console.WriteLine("\n--- Ejemplo sin palíndromo completo ---");
        Console.WriteLine($"Cadena: {Example4}");
        LongestPalindromeSolver.FindLongestPalindrome(Example4);

    // Ejemplo 5: Palíndromo más largo usando programación dinámica
    Console.WriteLine("\n--- Ejemplo Palíndromo más largo (DP) ---");
    Console.WriteLine($"Cadena: {Example3}");
    // Llamada al algoritmo de programación dinámica para encontrar el palíndromo más largo
    LongestPalindromeDP.FindLongestPalindrome(Example3);
    }
}
