namespace BenchmarkOrdenamiento;

public static class MergeSort //ordenamiento por mezcla (divide y vencerás)
{
    public static void Ordenar(int[] arreglo) //punto de entrada: prepara el auxiliar y ordena todo
    {
        int[] auxiliar = new int[arreglo.Length]; //espacio extra para mezclar
        OrdenarRango(arreglo, auxiliar, 0, arreglo.Length - 1);
    }

    private static void OrdenarRango(int[] arreglo, int[] auxiliar, int inicio, int fin) //ordena arreglo[inicio..fin]
    {
        if (inicio >= fin) //0 o 1 elemento: ya está ordenado
        {
            return;
        }

        int medio = inicio + (fin - inicio) / 2; //punto de división
        OrdenarRango(arreglo, auxiliar, inicio, medio); //ordena la mitad izquierda
        OrdenarRango(arreglo, auxiliar, medio + 1, fin); //ordena la mitad derecha
        Mezclar(arreglo, auxiliar, inicio, medio, fin); //une las dos mitades ordenadas
    }

    private static void Mezclar(int[] arreglo, int[] auxiliar, int inicio, int medio, int fin) //mezcla dos mitades ordenadas
    {
        for (int k = inicio; k <= fin; k++) //copia el rango al auxiliar
        {
            auxiliar[k] = arreglo[k];
        }

        int i = inicio; //recorre la mitad izquierda
        int j = medio + 1; //recorre la mitad derecha

        for (int k = inicio; k <= fin; k++) //va escogiendo el menor de las dos mitades
        {
            if (i > medio) //la izquierda se acabó: se toma de la derecha
            {
                arreglo[k] = auxiliar[j];
                j++;
            }
            else if (j > fin) //la derecha se acabó: se toma de la izquierda
            {
                arreglo[k] = auxiliar[i];
                i++;
            }
            else if (auxiliar[j] < auxiliar[i]) //el de la derecha es menor
            {
                arreglo[k] = auxiliar[j];
                j++;
            }
            else //el de la izquierda es menor o igual (mantiene la estabilidad)
            {
                arreglo[k] = auxiliar[i];
                i++;
            }
        }
    }
}