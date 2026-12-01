using System.Globalization;

namespace BenchmarkOrdenamiento;

public static class EscritorCsv //manejo de los archivos CSV de resultados
{
    public static void Reiniciar(string ruta, string encabezado) //borra el archivo y escribe solo el encabezado
    {
        File.WriteAllText(ruta, encabezado + Environment.NewLine);
    }

    public static void AsegurarEncabezado(string ruta, string encabezado) //crea el archivo con encabezado si no existe
    {
        if (!File.Exists(ruta))
        {
            File.WriteAllText(ruta, encabezado + Environment.NewLine);
        }
    }

    public static void AgregarLinea(string ruta, string linea) //agrega una línea al final y cierra el archivo
    {
        File.AppendAllText(ruta, linea + Environment.NewLine);
    }

    public static string Numero(double valor) //formato con punto decimal y 4 decimales
    {
        return valor.ToString("0.0000", CultureInfo.InvariantCulture);
    }
}