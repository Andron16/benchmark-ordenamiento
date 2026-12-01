namespace BenchmarkOrdenamiento;

public static class RadixSort //radix sort LSD en base 10
{
    public static void Ordenar(int[] arreglo) //ordena el arreglo dígito por dígito
    {
        if (arreglo.Length == 0) //arreglo vacío: no hay nada que hacer
        {
            return;
        }

        int maximo = arreglo[0]; //el máximo define cuántos dígitos hay que procesar
        for (int i = 1; i < arreglo.Length; i++)
        {
            if (arreglo[i] > maximo)
            {
                maximo = arreglo[i];
            }
        }

        int[] salida = new int[arreglo.Length]; //arreglo temporal para cada pasada

        for (int exponente = 1; maximo / exponente > 0; exponente *= 10) //1 = unidades, 10 = decenas, ...
        {
            OrdenarPorDigito(arreglo, salida, exponente);
        }
    }

    private static void OrdenarPorDigito(int[] arreglo, int[] salida, int exponente) //counting sort estable sobre un dígito
    {
        int n = arreglo.Length;
        int[] conteo = new int[10]; //cuántos números tienen cada dígito 0-9

        for (int i = 0; i < n; i++) //cuenta las apariciones de cada dígito
        {
            int digito = (arreglo[i] / exponente) % 10;
            conteo[digito]++;
        }

        for (int d = 1; d < 10; d++) //acumula: conteo[d] = posición donde termina el grupo d
        {
            conteo[d] += conteo[d - 1];
        }

        for (int i = n - 1; i >= 0; i--) //recorre de atrás hacia adelante para que sea estable
        {
            int digito = (arreglo[i] / exponente) % 10;
            conteo[digito]--;
            salida[conteo[digito]] = arreglo[i];
        }

        for (int i = 0; i < n; i++) //copia el resultado de vuelta al arreglo original
        {
            arreglo[i] = salida[i];
        }
    }
}