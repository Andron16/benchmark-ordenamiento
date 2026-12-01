using BenchmarkOrdenamiento;

string carpeta = Path.Combine(Directory.GetCurrentDirectory(), "resultados"); //carpeta resultados en la raíz del repo
Directory.CreateDirectory(carpeta); //la crea si no existe

string modo = args.Length > 0 ? args[0] : ""; //primer argumento: qué hacer

switch (modo)
{
    case "verificar": //prueba de correctitud contra Array.Sort
        Verificador.VerificarTodos();
        break;

    case "benchmark": //todas las combinaciones (lanza un proceso hijo por cada una)
        Benchmark.EjecutarTodo(carpeta);
        break;

    case "medir": //uso interno del benchmark; también sirve para correr una combinación suelta
        if (args.Length < 3)
        {
            Console.WriteLine("Uso: medir <algoritmo> <entrada>");
            break;
        }
        Benchmark.MedirCombinacion(args[1], args[2], carpeta);
        break;

    case "radix": //prueba especial de Radix variando los dígitos
        PruebaRadix.Ejecutar(carpeta);
        break;

    default: //sin argumento o argumento inválido
        Console.WriteLine("Modos: verificar | benchmark | medir <algoritmo> <entrada> | radix");
        break;
}