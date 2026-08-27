using ClasesTP.Repositories;
using ClasesTP.Models;

static void Main(string[] args)
{
    int opcion;

    do
    {
        Console.Clear();
        Console.WriteLine("===== SISTEMA BIBLIOTECA =====");
        Console.WriteLine("1.Alta Autores");
        Console.WriteLine("2.Alta Libros");
        Console.WriteLine("3.Ver Libros");
        Console.WriteLine("4.Salir");
        int.TryParse(Console.ReadLine(), out opcion);

        switch (opcion)
        {
            case 1:

                {
                    GenericRepository<Autores> autorRepository = new GenericRepository<Autores>();
                    Console.WriteLine("Ingrese el nombre del autor:");
                    string nombreAutor = Console.ReadLine();
                    autorRepository.Agregar(new Autores { Nombre = nombreAutor });

                }
                break;
            case 2:
                {
                    GenericRepository<Libros> LibroRepository = new GenericRepository<Libros>();
                    GenericRepository<Autores> autorRepository = new GenericRepository<Autores>();

                    Console.WriteLine("Ingrese el título del libro:");
                    string tituloLibro = Console.ReadLine();
                    Console.WriteLine("Ingrese el año de lanzamiento del libro:");
                    int anioLanzamiento = int.Parse(Console.ReadLine());
                    foreach (var autor in autorRepository.ObtenerTodos())
                    {
                        Console.WriteLine($"ID: {autor.Id}, Nombre: {autor.Nombre}");
                    }
                    Console.WriteLine("Ingrese el ID del autor del libro:");
                    int idAutor = int.Parse(Console.ReadLine());
                    LibroRepository.Agregar(new Libros { Titulo = tituloLibro, AnioLanzamiento = anioLanzamiento, AutorId = idAutor });

                }
                break;
            case 3:
                {
                    GenericRepository<Libros> LibroRepository = new GenericRepository<Libros>();
                    foreach (var libro in LibroRepository.ObtenerTodos())
                    {
                        Console.WriteLine($"ID: {libro.Id}, Título: {libro.Titulo}, Año de Lanzamiento: {libro.AnioLanzamiento}, Autor ID: {libro.AutorId}");
                    }
                }
                break;
            case 4:
                {
                    Console.WriteLine("Saliendo del programa...");
                }
                break;
        }
    } while (opcion != 4);
}







    