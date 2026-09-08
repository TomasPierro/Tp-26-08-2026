using ClasesTP.Repositories;
using ClasesTP.Models;
using Microsoft.EntityFrameworkCore;



int opcion;

    do
    {
       
        Console.WriteLine("===== SISTEMA BIBLIOTECA =====");
        Console.WriteLine("1.Alta Autores");
        Console.WriteLine("2.Alta Categoria");
        Console.WriteLine("3.Alta Libros");
        Console.WriteLine("4.Ver Autores");
        Console.WriteLine("5.Modificar Autores"); 
        Console.WriteLine("6.Ver Categorias");
        Console.WriteLine("7.Ver Libros");
        Console.WriteLine("8.Modificar Libros");
        Console.WriteLine("9.Eliminar Libros");  
        Console.WriteLine("10.Salir");
    
        int.TryParse(Console.ReadLine(), out opcion);
        Console.Clear();
        switch (opcion)
        {
            case 1:

                {
                    GenericRepository<Autor> autorRepository = new GenericRepository<Autor>();
                    Console.WriteLine("Ingrese el nombre del autor:");
                    string nombreAutor = Console.ReadLine();
                    autorRepository.Agregar(new Autor { Nombre = nombreAutor });
                    Console.WriteLine("Autor agregado exitosamente.");
            }
                break;
            case 2:
                {
                    GenericRepository<Categoria> categoriaRepository = new GenericRepository<Categoria>();
                    Console.WriteLine("Ingrese el nombre de la categoría:");
                    string nombreCategoria = Console.ReadLine();
                    categoriaRepository.Agregar(new Categoria { Nombre = nombreCategoria });
                }
                break;

            case 3:
                {
                    GenericRepository<Libro> LibroRepository = new GenericRepository<Libro>();
                    GenericRepository<Autor> autorRepository = new GenericRepository<Autor>();
                    GenericRepository<Categoria> categoriaRepository = new GenericRepository<Categoria>();

                    Console.WriteLine("Ingrese el título del libro:");
                    string tituloLibro = Console.ReadLine();

                    Console.WriteLine("Ingrese el año de lanzamiento del libro:");
                    int anioLanzamiento = int.Parse(Console.ReadLine());

                    foreach (var categoria in categoriaRepository.ObtenerTodos())
                    {
                      Console.WriteLine($"ID: {categoria.Id}, Nombre: {categoria.Nombre}");
                    }
                    Console.WriteLine("Ingrese el ID de la categoría a la que pertenecera el libro:");
                    int idCategoria = int.Parse(Console.ReadLine());

                    Console.WriteLine("Ingrese el estado del libro (0 Activo, 1 Inactivo):");
                    bool Estado = Console.ReadLine() == "0";

                    foreach (var autor in autorRepository.ObtenerTodos())
                    {
                        Console.WriteLine($"ID: {autor.Id}, Nombre: {autor.Nombre}");
                    }
                    Console.WriteLine("Ingrese el ID del autor del libro:");
                    int idAutor = int.Parse(Console.ReadLine());
                    bool encontrado= false;
                    foreach (var autor in autorRepository.ObtenerTodos())
                    {
                       if (autor.Id == idAutor)
                       {
                         encontrado = true;
                         Console.WriteLine("Autor encontrado");
                         LibroRepository.Agregar(new Libro { Titulo = tituloLibro, FechaLanzamiento = anioLanzamiento, CategoriaId = idCategoria, Disponible = Estado, AutorId = idAutor });
                         Console.WriteLine("Libro agregado exitosamente.");
                       }  
                    }
                    if (encontrado==false)
                    {
                        Console.WriteLine("El ID del autor no existe. ingrese un ID válido.");
                    }
                }
                break;
            case 4:
                { 
                    GenericRepository<Autor> autorRepository = new GenericRepository<Autor>();
                    foreach (var autor in autorRepository.ObtenerTodos())
                    {
                      Console.WriteLine($"ID: {autor.Id}, Nombre: {autor.Nombre}");
                    }
                }
                break;
            case 5:
                {
                  GenericRepository<Autor> autorRepository = new GenericRepository<Autor>();
                  foreach (var autor in autorRepository.ObtenerTodos())
                  {
                    Console.WriteLine($"ID: {autor.Id}, Nombre: {autor.Nombre}");
                  }
                  Console.WriteLine("Ingrese el ID del autor que desea modificar:");
                  int IDautor = int.Parse(Console.ReadLine());
                  bool encontrado2 = false;
                  foreach (var autor in autorRepository.ObtenerTodos())
                  { 
                    if (autor.Id == IDautor)
                    {
                        encontrado2 = true;
                        Console.WriteLine("Ingrese el nuevo nombre del autor:");
                        string NuevoNombre = Console.ReadLine();
                        autor.Nombre = NuevoNombre;
                        autorRepository.Modificar(autor);
                        Console.WriteLine("Autor modificado exitosamente.");
                    }
                    
                  }
                    if (encontrado2 == false)
                    {
                       Console.WriteLine("El ID del autor no existe. ingrese un ID válido.");
                    }
                   
                }
                break;
            case 6:
                  {
                   GenericRepository<Categoria> categoriaRepository = new GenericRepository<Categoria>();
                   foreach (var categoria in categoriaRepository.ObtenerTodos())
                   {
                     Console.WriteLine($"Nombre: {categoria.Nombre}");
                   } 
                  } 
                break;
            case 7:
                  {
                   GenericRepository<Libro> LibroRepository = new GenericRepository<Libro>();
                   
                    foreach (var libro in LibroRepository.ObtenerTodosCon("Autor"))
                    {
                      //Si se quiere ver todos los libros ya sean activos o inactivos , solo ahi que sacar el if y dejar el console.writeline 
                      if (libro.Disponible == true)
                      {
                        Console.WriteLine($"ID: {libro.Id}, Título: {libro.Titulo}, Año de Lanzamiento: {libro.FechaLanzamiento}");
                        Console.WriteLine($"Autor: {libro.Autor.Nombre} ");
                      }
                    }
                  }
                break;
            case 8:
                  {
                   GenericRepository<Libro> LibroRepository = new GenericRepository<Libro>();
                   foreach (var libro in LibroRepository.ObtenerTodos())
                   {
                      if (libro.Disponible == true)
                      {
                        Console.WriteLine($"ID: {libro.Id}, Título: {libro.Titulo}, Autor ID: {libro.AutorId}");
                      }
                   }
                   Console.WriteLine("Ingrese el ID del libro que desea modificar:");
                   int idlibro = int.Parse(Console.ReadLine());
                   bool encontrado3 = false;
                   foreach (var libro in LibroRepository.ObtenerTodos())
                   {
                     if (libro.Id == idlibro)
                     {
                        encontrado3 = true;
                        Console.WriteLine("Ingrese el nuevo Titulo del libro:"); 
                        string nuevoTitulo = Console.ReadLine(); 
                        libro.Titulo = nuevoTitulo;
                        LibroRepository.Modificar(libro);
                        Console.WriteLine("Libro modificado exitosamente.");
                     } 
                   }
                     if (encontrado3 == false)
                     {
                       Console.WriteLine("El ID del libro no existe. ingrese un ID válido.");
                     }
                  }  
                break;
            case 9: 
                { 
                    GenericRepository<Libro> LibroRepository = new GenericRepository<Libro>();
                    foreach (var libro in LibroRepository.ObtenerTodos())
                    {
                      if (libro.Disponible == true)
                      {
                        Console.WriteLine($"ID: {libro.Id}, Título: {libro.Titulo}, Autor ID: {libro.AutorId}");
                      }
                    }
                    Console.WriteLine("ingrese el ID del libro que desea poner en estado inactivo:");
                    int idbok = int.Parse(Console.ReadLine());
                    foreach (var libro in LibroRepository.ObtenerTodos())
                    { 
                      if (idbok == libro.Id)
                      {
                        libro.Disponible = false;
                        LibroRepository.Modificar(libro);
                        Console.WriteLine("Libro Eliminado exitosamente.");
                      }
                    }
                }    
                break;
            case 10:
                {
                    Console.WriteLine("Saliendo del programa...");
                }
                break;
            }
    } while (opcion != 10);








    