using System;

/// <summary>
/// Clase que implementa el algoritmo Z para cadenas.
/// </summary>
public class ZAlgorithm
{
    /// <summary>
    /// Calcula el arreglo Z para la cadena dada y muestra resultados intermedios.
    /// </summary>
    /// <param name="s">Cadena de entrada</param>
    /// <returns>Arreglo Z</returns>
    public static int[] CalculateZ(string s)
    {
        int n = s.Length;
        int[] Z = new int[n];
        int l = 0, r = 0;
        Console.WriteLine($"Cadena: {s}");
        for (int i = 1; i < n; i++)
        {
            Console.WriteLine($"\nIteración i={i}:");
            if (i <= r)
            {
                Z[i] = Math.Min(r - i + 1, Z[i - l]);
                Console.WriteLine($"  i <= r: Z[{i}] = {Z[i]}");
            }
            while (i + Z[i] < n && s[Z[i]] == s[i + Z[i]])
            {
                Z[i]++;
                Console.WriteLine($"  While: Z[{i}] incrementado a {Z[i]}");
            }
            if (i + Z[i] - 1 > r)
            {
                l = i;
                r = i + Z[i] - 1;
                Console.WriteLine($"  Actualiza l={l}, r={r}");
            }
        }
        Console.WriteLine("\nResultado final Z: " + string.Join(", ", Z));
        return Z;
    }
}
