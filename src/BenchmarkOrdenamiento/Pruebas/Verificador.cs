namespace BenchmarkOrdenamiento;

public static class Verificador //valida los algoritmos contra Array.Sort
{
    public static bool EstaOrdenado(int[] arreglo) //true si cada elemento es <= que el siguiente
    {
        for (int i = 1; i < arreglo.Length; i++)
        {
            if (arreglo[i - 1] > arreglo[i])
            {
                return false;
            }
        }
        return true;
    }

    public static bool SonIguales(int[] a, int[] b) //true si ambos arreglos tienen lo mismo en el mismo orden
    {
        if (a.Length != b.Length)
        {
            return false;
        }
        for (int i = 0; i < a.Length; i++)
        {
            if (a[i] != b[i])
            {
                return false;
            }
        }
        return true;
    }

    private static bool Probar(Action<int[]> ordenar, int[] original) //ordena con el algoritmo y con la referencia, y compara
    {
        int[] referencia = (int[])original.Clone(); //copia para la biblioteca estándar
        Array.Sort(referencia);

        int[] prueba = (int[])original.Clone(); //copia para el algoritmo propio
        ordenar(prueba);

        return SonIguales(prueba, referencia);
    }

    public static void VerificarTodos() //corre todas las pruebas y muestra el resultado en consola
    {
        int[] tamanos = { 0, 1, 2, 10, 1000 }; //incluye casos borde
        int pruebas = 0;
        int fallos = 0;

        foreach (string algoritmo in Benchmark.Algoritmos) //cada algoritmo
        {
            Action<int[]> ordenar = Benchmark.ObtenerAlgoritmo(algoritmo);
            int fallosAlgoritmo = 0;

            foreach (string tipo in GeneradorEntradas.Tipos) //cada tipo de entrada
            {
                foreach (int n in tamanos) //cada tamaño
                {
                    int[] original = GeneradorEntradas.Generar(tipo, n);
                    pruebas++;

                    if (!Probar(ordenar, original)) //reporta la combinación que falló
                    {
                        fallos++;
                        fallosAlgoritmo++;
                        Console.WriteLine($"FALLA: {algoritmo} | {tipo} | n = {n}");
                    }
                }
            }

            Console.WriteLine($"{algoritmo}: {(fallosAlgoritmo == 0 ? "OK" : "CON FALLOS")}");
        }

        int[] digitos = { 3, 6, 9 }; //prueba extra de Radix con números grandes
        foreach (int d in digitos)
        {
            int[] original = GeneradorEntradas.GenerarConDigitos(1000, d);
            pruebas++;

            if (!Probar(RadixSort.Ordenar, original))
            {
                fallos++;
                Console.WriteLine($"FALLA: Radix con {d} dígitos");
            }
        }

        Console.WriteLine($"Pruebas: {pruebas} | Fallos: {fallos}"); //resumen final
    }
}