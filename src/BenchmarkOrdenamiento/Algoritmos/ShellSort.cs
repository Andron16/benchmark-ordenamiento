namespace BenchmarkOrdenamiento;

public static class ShellSort //ordenamiento Shell con la secuencia original n/2, n/4, ..., 1
{
    public static void Ordenar(int[] arreglo) //ordena el arreglo en el mismo lugar
    {
        int n = arreglo.Length;

        for (int salto = n / 2; salto > 0; salto /= 2) //el salto se reduce a la mitad en cada ronda
        {
            for (int i = salto; i < n; i++) //inserción entre elementos separados por "salto"
            {
                int actual = arreglo[i]; //elemento que se va a insertar
                int j = i;

                while (j >= salto && arreglo[j - salto] > actual) //corre los mayores "salto" posiciones adelante
                {
                    arreglo[j] = arreglo[j - salto];
                    j -= salto;
                }

                arreglo[j] = actual; //coloca actual en su posición dentro de su subgrupo
            }
        }
    }
}