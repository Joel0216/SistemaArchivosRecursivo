using System;
using System.Collections.Generic;

class Nodo
{
    public string Nombre { get; set; }
    public bool EsCarpeta { get; set; }
    public List<Nodo> Hijos { get; set; }
    public string Contenido { get; set; }

    public Nodo(string nombre, bool esCarpeta)
    {
        Nombre = nombre;
        EsCarpeta = esCarpeta;
        Hijos = new List<Nodo>();
        Contenido = "";
    }
}

class Program
{
    static Nodo raiz;
    static Nodo carpetaActual;

    static void Main(string[] args)
    {
        InicializarSistema();
        
        while (true)
        {
            Console.Clear();
            MostrarUbicacionActual();
            Console.WriteLine("\nComandos disponibles:");
            Console.WriteLine("1. ls          - Listar contenido");
            Console.WriteLine("2. cd <nombre> - Cambiar directorio");
            Console.WriteLine("3. mkdir       - Crear carpeta");
            Console.WriteLine("4. touch       - Crear archivo");
            Console.WriteLine("5. edit        - Editar archivo");
            Console.WriteLine("6. cat         - Ver contenido de archivo");
            Console.WriteLine("7. tree        - Ver árbol completo");
            Console.WriteLine("8. exit        - Salir");

            Console.Write("\n> ");
            string[] comando = Console.ReadLine().Split(' ');

            switch (comando[0].ToLower())
            {
                case "ls":
                    ListarContenido();
                    break;
                case "cd":
                    if (comando.Length > 1)
                        CambiarDirectorio(comando[1]);
                    break;
                case "mkdir":
                    CrearCarpeta();
                    break;
                case "touch":
                    CrearArchivo();
                    break;
                case "edit":
                    EditarArchivo();
                    break;
                case "cat":
                    VerArchivo();
                    break;
                case "tree":
                    MostrarArbol(raiz, 0);
                    break;
                case "exit":
                    return;
            }

            Console.WriteLine("\nPresione cualquier tecla para continuar...");
            Console.ReadKey();
        }
    }

    static void InicializarSistema()
    {
        raiz = new Nodo("/", true);
        carpetaActual = raiz;
    }

    static void MostrarUbicacionActual()
    {
        Console.WriteLine($"Ubicación actual: {ObtenerRuta(carpetaActual)}");
    }

    static string ObtenerRuta(Nodo nodo)
    {
        if (nodo == raiz) return "/";
        
        Stack<string> ruta = new Stack<string>();
        Nodo actual = nodo;
        
        while (actual != raiz)
        {
            ruta.Push(actual.Nombre);
            actual = EncontrarPadre(actual);
        }

        return "/" + string.Join("/", ruta);
    }

    static void ListarContenido()
    {
        Console.WriteLine("\nContenido del directorio actual:");
        foreach (var nodo in carpetaActual.Hijos)
        {
            Console.WriteLine($"{(nodo.EsCarpeta ? "[DIR] " : "[FILE]")} {nodo.Nombre}");
        }
    }

    static void CambiarDirectorio(string nombre)
    {
        if (nombre == "..")
        {
            if (carpetaActual != raiz)
                carpetaActual = EncontrarPadre(carpetaActual);
            return;
        }

        var nuevaCarpeta = carpetaActual.Hijos.Find(n => n.Nombre == nombre && n.EsCarpeta);
        if (nuevaCarpeta != null)
            carpetaActual = nuevaCarpeta;
        else
            Console.WriteLine("Carpeta no encontrada.");
    }

    static void CrearCarpeta()
    {
        Console.Write("Nombre de la nueva carpeta: ");
        string nombre = Console.ReadLine();
        
        if (!carpetaActual.Hijos.Exists(n => n.Nombre == nombre))
            carpetaActual.Hijos.Add(new Nodo(nombre, true));
        else
            Console.WriteLine("Ya existe un elemento con ese nombre.");
    }

    static void CrearArchivo()
    {
        Console.Write("Nombre del nuevo archivo: ");
        string nombre = Console.ReadLine();
        
        if (!carpetaActual.Hijos.Exists(n => n.Nombre == nombre))
            carpetaActual.Hijos.Add(new Nodo(nombre, false));
        else
            Console.WriteLine("Ya existe un elemento con ese nombre.");
    }

    static void EditarArchivo()
    {
        Console.Write("Nombre del archivo a editar: ");
        string nombre = Console.ReadLine();
        
        var archivo = carpetaActual.Hijos.Find(n => n.Nombre == nombre && !n.EsCarpeta);
        if (archivo != null)
        {
            Console.WriteLine("Escriba el contenido (línea vacía para terminar):");
            string contenido = "";
            string linea;
            while (!string.IsNullOrEmpty(linea = Console.ReadLine()))
            {
                contenido += linea + "\n";
            }
            archivo.Contenido = contenido;
        }
        else
            Console.WriteLine("Archivo no encontrado.");
    }

    static void VerArchivo()
    {
        Console.Write("Nombre del archivo a ver: ");
        string nombre = Console.ReadLine();
        
        var archivo = carpetaActual.Hijos.Find(n => n.Nombre == nombre && !n.EsCarpeta);
        if (archivo != null)
            Console.WriteLine($"\nContenido de {archivo.Nombre}:\n{archivo.Contenido}");
        else
            Console.WriteLine("Archivo no encontrado.");
    }

    static void MostrarArbol(Nodo nodo, int nivel)
    {
        string indentacion = new string(' ', nivel * 2);
        Console.WriteLine($"{indentacion}{(nodo.EsCarpeta ? "[DIR] " : "[FILE]")}{nodo.Nombre}");
        
        foreach (var hijo in nodo.Hijos)
        {
            MostrarArbol(hijo, nivel + 1);
        }
    }

    static Nodo EncontrarPadre(Nodo hijo)
    {
        return EncontrarPadreRecursivo(raiz, hijo);
    }

    static Nodo EncontrarPadreRecursivo(Nodo actual, Nodo hijo)
    {
        if (actual.Hijos.Contains(hijo))
            return actual;
            
        foreach (var nodoHijo in actual.Hijos)
        {
            if (nodoHijo.EsCarpeta)
            {
                var resultado = EncontrarPadreRecursivo(nodoHijo, hijo);
                if (resultado != null)
                    return resultado;
            }
        }
        
        return null;
    }
}