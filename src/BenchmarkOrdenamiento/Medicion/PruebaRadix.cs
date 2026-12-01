namespace BenchmarkOrdenamiento;

public static class PruebaRadix //prueba especial: Radix con n fijo variando la cantidad de dígitos
{
    public static void Ejecutar(string carpeta) //mide Radix con 3, 6 y 9 dígitos
    {
        const int n = 100000; //tamaño fijo
        int[] digitos = { 3, 6, 9 }; //cantidades de dígitos a probar

        string rutaMediciones = Path.Combine(carpeta, "radix_digitos.csv");
        string rutaResumen = Path.Combine(carpeta, "radix_digitos_resumen.csv");
        EscritorCsv.Reiniciar(rutaMediciones, "digitos,n,repeticion,tiempo_ms"); //empieza desde cero
        EscritorCsv.Reiniciar(rutaResumen, "digitos,n,mediana_ms");

        foreach (int d in digitos) //cada cantidad de dígitos
        {
            Console.Write($"Radix | {d} dígitos | n = {n} ... ");

            int[] original = GeneradorEntradas.GenerarConDigitos(n, d); //la generación no se mide
            double[] tiempos = Benchmark.MedirTiempos(RadixSort.Ordenar, original);

            for (int r = 0; r < tiempos.Length; r++) //guarda las 5 mediciones individuales
            {
                EscritorCsv.AgregarLinea(rutaMediciones, $"{d},{n},{r + 1},{EscritorCsv.Numero(tiempos[r])}");
            }

            double mediana = Estadistica.Mediana(tiempos);
            EscritorCsv.AgregarLinea(rutaResumen, $"{d},{n},{EscritorCsv.Numero(mediana)}");
            Console.WriteLine($"mediana = {EscritorCsv.Numero(mediana)} ms");
        }

        Console.WriteLine("Prueba de Radix terminada.");
    }
}