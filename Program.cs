// verificamos que se ingrese una ruta valida //
bool rutaDirectorioValida = false;
while (!rutaDirectorioValida)
{
    Console.WriteLine("ingrese una ruta:");
    string rutaDirectorio = Console.ReadLine();
    rutaDirectorioValida = Directory.Exists(rutaDirectorio);
    if (!rutaDirectorioValida)
    {
        Console.WriteLine("no se encontro el directorio, porfavor ingrese un directorio existente");
    }
    else
    {
        Console.WriteLine("directorio encontrado");
    }
}
