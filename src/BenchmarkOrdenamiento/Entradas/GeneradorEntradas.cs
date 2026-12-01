namespace BenchmarkOrdenamiento;

public static class GeneradorEntradas //genera los arreglos de prueba de forma reproducible
{
    public static readonly string[] Tipos = { "Aleatorio", "Ascendente", "Descendente", "Duplicados" }; //los 4 tipos de entrada

    public static int[] Generar(string tipo, int n) //arreglo de n enteros del tipo indicado
    {
        Random azar = new Random(12345 + n); //semilla fija: misma entrada en cada ejecución
        int[] arreglo = new int[n];

        if (tipo == "Duplicados") //solo valores entre 0 y 10
        {
            for (int i = 0; i < n; i++)
            {
                arreglo[i] = azar.Next(0, 11);
            }
            return arreglo;
        }

        for (int i = 0; i < n; i++) //valores entre 0 y 999 999
        {
            arreglo[i] = azar.Next(0, 1000000);
        }

        if (tipo == "Ascendente") //se ordena de menor a mayor
        {
            Array.Sort(arreglo);
        }
        else if (tipo == "Descendente") //se ordena y luego se invierte
        {
            Array.Sort(arreglo);
            Array.Reverse(arreglo);
        }

        return arreglo; //"Aleatorio" se devuelve tal cual
    }

    public static int[] GenerarConDigitos(int n, int digitos) //n enteros con exactamente "digitos" dígitos (prueba de Radix)
    {
        Random azar = new Random(777 + digitos); //semilla fija por cantidad de dígitos

        int minimo = 1; //minimo = 10^(digitos-1)
        for (int i = 1; i < digitos; i++)
        {
            minimo *= 10;
        }
        int maximo = minimo * 10 - 1; //maximo = 10^digitos - 1

        int[] arreglo = new int[n];
        for (int i = 0; i < n; i++)
        {
            arreglo[i] = azar.Next(minimo, maximo + 1);
        }
        return arreglo;
    }
}