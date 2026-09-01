using ClasesTP.Repositories;
using ClasesTP.Models;



    int opcion;

    do
    {
       
        Console.WriteLine("===== SISTEMA BIBLIOTECA =====");
        Console.WriteLine("1.Alta Autores");
        Console.WriteLine("2.Alta Categoria");
        Console.WriteLine("3.Alta Libros");
        Console.WriteLine("4.Ver Autores");
        Console.WriteLine("5.Ver Categorias");
        Console.WriteLine("6.Ver Libros");
        Console.WriteLine("7.Modificar Libros");
        Console.WriteLine("8.Eliminar Libros");  
        Console.WriteLine("9.Salir");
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
                    GenericRepository<Categorias> categoriaRepository = new GenericRepository<Categorias>();
                    Console.WriteLine("Ingrese el nombre de la categoría:");
                    string nombreCategoria = Console.ReadLine();
                    categoriaRepository.Agregar(new Categorias { Nombre = nombreCategoria });
                }
                break;

            case 3:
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

                foreach (var autor in autorRepository.ObtenerTodos())
                {
                    if (autor.Id == idAutor)
                    {
                        LibroRepository.Agregar(new Libros { Titulo = tituloLibro, AnioLanzamiento = anioLanzamiento, AutorId = idAutor });
                        Console.WriteLine("Libro agregado exitosamente.");
                    }
                    else
                    {
                        Console.WriteLine("El ID del autor ingresado no existe. Por favor, ingrese un ID válido.");
                    }
                }
                     
                }
                break;
            case 4:
                { 
                    GenericRepository<Autores> autorRepository = new GenericRepository<Autores>();
                    foreach (var autor in autorRepository.ObtenerTodos())
                    {
                        Console.WriteLine($"ID: {autor.Id}, Nombre: {autor.Nombre}");
                    }
                }
                break;
            case 6:
               { 
                GenericRepository<Libros> LibroRepository = new GenericRepository<Libros>();
                LibroRepository.ObtenerTodosCon(string PropiedadRelacionada);
               {

                }
                
                       
                    
                }
                break;
            case 7:
                { 
                 Console.WriteLine("Ingrese el ID del libro que desea modificar:");





            } break;
            case 9:
                {
                    Console.WriteLine("Saliendo del programa...");
                }
                break;
        }
    } while (opcion != 4);








    