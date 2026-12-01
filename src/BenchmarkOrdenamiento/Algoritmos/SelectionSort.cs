namespace BenchmarkOrdenamiento;

public static class SelectionSort //ordenamiento por selección
{
    public static void Ordenar(int[] arreglo) //ordena el arreglo en el mismo lugar
    {
        int n = arreglo.Length;

        for (int i = 0; i < n - 1; i++) //i marca el inicio de la parte sin ordenar
        {
            int indiceMinimo = i; //se asume que el mínimo está en i

            for (int j = i + 1; j < n; j++) //busca el mínimo real en el resto
            {
                if (arreglo[j] < arreglo[indiceMinimo])
                {
                    indiceMinimo = j;
                }
            }

            int temporal = arreglo[i]; //intercambia el mínimo con la posición i
            arreglo[i] = arreglo[indiceMinimo];
            arreglo[indiceMinimo] = temporal;
        }
    }
}