namespace BenchmarkOrdenamiento;

public static class InsertionSort //ordenamiento por inserción
{
    public static void Ordenar(int[] arreglo) //ordena el arreglo en el mismo lugar
    {
        int n = arreglo.Length;

        for (int i = 1; i < n; i++) //todo lo que está antes de i ya está ordenado
        {
            int actual = arreglo[i]; //elemento que se va a insertar
            int j = i - 1;

            while (j >= 0 && arreglo[j] > actual) //corre a la derecha los mayores que actual
            {
                arreglo[j + 1] = arreglo[j];
                j--;
            }

            arreglo[j + 1] = actual; //coloca actual en su posición correcta
        }
    }
}