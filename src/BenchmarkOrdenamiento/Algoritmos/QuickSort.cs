namespace BenchmarkOrdenamiento;

public static class QuickSort //quicksort con pivote fijo (último elemento) y partición de Lomuto
{
    public static void Ordenar(int[] arreglo) //punto de entrada: ordena todo el arreglo
    {
        OrdenarRango(arreglo, 0, arreglo.Length - 1);
    }

    private static void OrdenarRango(int[] arreglo, int inicio, int fin) //ordena arreglo[inicio..fin]
    {
        if (inicio >= fin) //0 o 1 elemento: ya está ordenado
        {
            return;
        }

        int posicionPivote = Particionar(arreglo, inicio, fin); //el pivote queda en su lugar final
        OrdenarRango(arreglo, inicio, posicionPivote - 1); //ordena los menores o iguales
        OrdenarRango(arreglo, posicionPivote + 1, fin); //ordena los mayores
    }

    private static int Particionar(int[] arreglo, int inicio, int fin) //acomoda alrededor del pivote y devuelve su posición
    {
        int pivote = arreglo[fin]; //pivote fijo: último elemento
        int i = inicio - 1; //límite de la zona de "menores o iguales"

        for (int j = inicio; j < fin; j++) //recorre todo menos el pivote
        {
            if (arreglo[j] <= pivote) //si va a la izquierda, se agranda la zona y se intercambia
            {
                i++;
                Intercambiar(arreglo, i, j);
            }
        }

        Intercambiar(arreglo, i + 1, fin); //pone el pivote justo después de los menores
        return i + 1;
    }

    private static void Intercambiar(int[] arreglo, int a, int b) //intercambia dos posiciones
    {
        int temporal = arreglo[a];
        arreglo[a] = arreglo[b];
        arreglo[b] = temporal;
    }
}