using System.Diagnostics;

namespace BenchmarkOrdenamiento;

public static class Benchmark //ejecuta y registra las mediciones de tiempo
{
    public static readonly string[] Algoritmos = { "Selection", "Bubble", "Insertion", "Shell", "Merge", "Quicksort", "Radix" }; //los 7 algoritmos

    public const int Repeticiones = 5; //mediciones válidas por tamaño
    private const double LimiteMs = 10000; //si la mediana pasa de esto, no se prueban tamaños mayores

    private const string EncabezadoMediciones = "algoritmo,entrada,n,repeticion,tiempo_ms";
    private const string EncabezadoResumen = "algoritmo,entrada,n,mediana_ms,razon";
    private const string EncabezadoEventos = "algoritmo,entrada,n,evento";

    public static Action<int[]> ObtenerAlgoritmo(string nombre) //devuelve el método de ordenamiento según el nombre
    {
        switch (nombre)
        {
            case "Selection": return SelectionSort.Ordenar;
            case "Bubble": return BubbleSort.Ordenar;
            case "Insertion": return InsertionSort.Ordenar;
            case "Shell": return ShellSort.Ordenar;
            case "Merge": return MergeSort.Ordenar;
            case "Quicksort": return QuickSort.Ordenar;
            case "Radix": return RadixSort.Ordenar;
            default: throw new ArgumentException($"Algoritmo desconocido: {nombre}");
        }
    }

    public static int[] ObtenerTamanos(string algoritmo) //tamaños duplicando n: 1000, 2000, 4000, ...
    {
        bool cuadratico = algoritmo == "Selection" || algoritmo == "Bubble" || algoritmo == "Insertion";
        int maximo = cuadratico ? 16000 : 1024000; //límite superior según el tipo de algoritmo

        int cantidad = 0; //primero cuenta cuántos tamaños hay
        for (int n = 1000; n <= maximo; n *= 2)
        {
            cantidad++;
        }

        int[] tamanos = new int[cantidad]; //luego los guarda
        int indice = 0;
        for (int n = 1000; n <= maximo; n *= 2)
        {
            tamanos[indice] = n;
            indice++;
        }
        return tamanos;
    }

    public static double[] MedirTiempos(Action<int[]> ordenar, int[] original) //1 calentamiento + 5 mediciones, en ms
    {
        int n = original.Length;
        int[] trabajo = new int[n]; //arreglo que se ordena en cada corrida
        double[] tiempos = new double[Repeticiones];

        for (int r = 0; r <= Repeticiones; r++) //r = 0 es el calentamiento del JIT
        {
            Array.Copy(original, trabajo, n); //restaura la entrada original (no se mide)
            GC.Collect(); //limpia memoria antes de medir (no se mide)
            GC.WaitForPendingFinalizers();

            Stopwatch reloj = Stopwatch.StartNew(); //solo se mide el ordenamiento
            ordenar(trabajo);
            reloj.Stop();

            if (!Verificador.EstaOrdenado(trabajo)) //seguridad: el resultado debe estar ordenado
            {
                throw new InvalidOperationException("El arreglo no quedó ordenado.");
            }

            if (r > 0) //se descarta el calentamiento
            {
                tiempos[r - 1] = reloj.Elapsed.TotalMilliseconds;
            }
        }
        return tiempos;
    }

    public static void MedirCombinacion(string algoritmo, string tipo, string carpeta) //proceso hijo: mide una combinación en todos sus tamaños
    {
        string rutaMediciones = Path.Combine(carpeta, "mediciones.csv");
        string rutaResumen = Path.Combine(carpeta, "resumen.csv");
        string rutaEventos = Path.Combine(carpeta, "eventos.csv");
        string rutaProgreso = Path.Combine(carpeta, "progreso.txt");

        EscritorCsv.AsegurarEncabezado(rutaMediciones, EncabezadoMediciones); //por si se corre de forma individual
        EscritorCsv.AsegurarEncabezado(rutaResumen, EncabezadoResumen);
        EscritorCsv.AsegurarEncabezado(rutaEventos, EncabezadoEventos);

        Action<int[]> ordenar = ObtenerAlgoritmo(algoritmo);
        double medianaAnterior = 0; //para calcular la razón t(2n)/t(n)

        foreach (int n in ObtenerTamanos(algoritmo)) //cada tamaño de la serie
        {
            File.WriteAllText(rutaProgreso, n.ToString()); //anota el n en curso por si el proceso se cae
            Console.Write($"{algoritmo} | {tipo} | n = {n} ... ");

            int[] original = GeneradorEntradas.Generar(tipo, n); //la generación no se mide
            double[] tiempos = MedirTiempos(ordenar, original);

            for (int r = 0; r < tiempos.Length; r++) //guarda las 5 mediciones individuales
            {
                EscritorCsv.AgregarLinea(rutaMediciones, $"{algoritmo},{tipo},{n},{r + 1},{EscritorCsv.Numero(tiempos[r])}");
            }

            double mediana = Estadistica.Mediana(tiempos);
            string razon = medianaAnterior > 0 ? EscritorCsv.Numero(mediana / medianaAnterior) : ""; //el primer tamaño no tiene razón
            EscritorCsv.AgregarLinea(rutaResumen, $"{algoritmo},{tipo},{n},{EscritorCsv.Numero(mediana)},{razon}");
            Console.WriteLine($"mediana = {EscritorCsv.Numero(mediana)} ms");
            medianaAnterior = mediana;

            if (mediana > LimiteMs) //demasiado lento: se detiene esta combinación
            {
                EscritorCsv.AgregarLinea(rutaEventos, $"{algoritmo},{tipo},{n},Limite de tiempo superado: no se midieron tamanos mayores");
                Console.WriteLine("Límite de tiempo superado.");
                break;
            }
        }

        if (File.Exists(rutaProgreso)) //terminó bien: ya no se necesita el progreso
        {
            File.Delete(rutaProgreso);
        }
    }

    public static void EjecutarTodo(string carpeta) //proceso padre: lanza un hijo por cada combinación
    {
        string rutaEventos = Path.Combine(carpeta, "eventos.csv");
        string rutaProgreso = Path.Combine(carpeta, "progreso.txt");

        EscritorCsv.Reiniciar(Path.Combine(carpeta, "mediciones.csv"), EncabezadoMediciones); //empieza desde cero
        EscritorCsv.Reiniciar(Path.Combine(carpeta, "resumen.csv"), EncabezadoResumen);
        EscritorCsv.Reiniciar(rutaEventos, EncabezadoEventos);

        string ejecutable = Environment.ProcessPath!; //ruta de este mismo programa

        foreach (string algoritmo in Algoritmos) //cada algoritmo
        {
            foreach (string tipo in GeneradorEntradas.Tipos) //cada tipo de entrada
            {
                ProcessStartInfo info = new ProcessStartInfo(ejecutable, $"medir {algoritmo} {tipo}");
                info.UseShellExecute = false; //el hijo escribe en la misma consola

                Process proceso = Process.Start(info)!;
                proceso.WaitForExit(); //espera a que termine la combinación

                if (proceso.ExitCode != 0) //el hijo se cayó (normalmente por desbordamiento de pila)
                {
                    string n = File.Exists(rutaProgreso) ? File.ReadAllText(rutaProgreso) : "?";
                    EscritorCsv.AgregarLinea(rutaEventos, $"{algoritmo},{tipo},{n},Proceso terminado con error (codigo {proceso.ExitCode}): posible desbordamiento de pila");
                    Console.WriteLine($">>> {algoritmo} | {tipo}: se cayó en n = {n} (posible desbordamiento de pila)");

                    if (File.Exists(rutaProgreso))
                    {
                        File.Delete(rutaProgreso);
                    }
                }
            }
        }

        Console.WriteLine("Benchmark terminado.");
    }
}