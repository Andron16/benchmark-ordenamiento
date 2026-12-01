namespace BenchmarkOrdenamiento;

public static class Estadistica //cálculos sobre las mediciones
{
    public static double Mediana(double[] valores) //valor central de los tiempos
    {
        double[] copia = (double[])valores.Clone(); //copia para no alterar el orden original
        Array.Sort(copia);

        int medio = copia.Length / 2;
        if (copia.Length % 2 == 1) //cantidad impar: el del centro
        {
            return copia[medio];
        }
        return (copia[medio - 1] + copia[medio]) / 2.0; //cantidad par: promedio de los dos centrales
    }
}