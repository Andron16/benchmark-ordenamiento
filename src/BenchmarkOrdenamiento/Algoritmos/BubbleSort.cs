namespace BenchmarkOrdenamiento;

public static class BubbleSort //ordenamiento burbuja, versión básica sin bandera
{
    public static void Ordenar(int[] arreglo) //ordena el arreglo en el mismo lugar
    {
        int n = arreglo.Length;

        for (int i = 0; i < n - 1; i++) //cada pasada deja el mayor restante al final
        {
            for (int j = 0; j < n - 1 - i; j++) //compara vecinos en la parte sin ordenar
            {
                if (arreglo[j] > arreglo[j + 1]) //si están al revés, se intercambian
                {
                    int temporal = arreglo[j];
                    arreglo[j] = arreglo[j + 1];
                    arreglo[j + 1] = temporal;
                }
            }
        }
    }
}