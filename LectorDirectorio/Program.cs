string path;
Console.WriteLine("Ingrese el path del directorio a analizar: ");
path = Console.ReadLine();

if(!Directory.Exists(path))
{
    Console.WriteLine($"No existe el path {path}");
    Directory.CreateDirectory(path);
    Console.WriteLine("Directorio creado, inserte archivos.");
}

//Recorro la lista de directorios dentro del path
foreach(var file in Directory.GetDirectories(path).ToList())
{
    Console.WriteLine($"Carpeta: {file}");
}

//Creo una lista de una clase que contiene la info solicitada de cada archivo
List<ArchivoInfo> archivosInfo = new List<ArchivoInfo>();

//Recorro la lista de archivos directamente dentro del path
foreach(var file in Directory.GetFiles(path).ToList())
{
    FileInfo info = new FileInfo(file); //Creo una variable con la info del file
    Console.WriteLine($"- Archivo: {info.Name}" + " - " + $"Tamaño: {info.Length} bytes");

    ArchivoInfo _archivoInfo = new ArchivoInfo(info.Name, info.Length, info.LastWriteTime); //nueva instancia donde tendré los 3 datos solicitados
    archivosInfo.Add(_archivoInfo); //añado la instancia a la lista
}

//Creo una lista de linas que van al archivo CSV
List<string> csvLines = new List<string>();
foreach(var archivo in archivosInfo)
{
    csvLines.Add(archivo.ToCsv());
}

File.WriteAllLines("reporte_archivos.csv", csvLines);

public class ArchivoInfo
{
    public string Nombre{ get; set; }
    public long Tamanio{ get; set; }
    public DateTime UltimaFechaModificacion{ get; set; }

    //Constructor
    public ArchivoInfo(string name, long length, DateTime lastWriteTime)
    {
        Nombre = name;
        Tamanio = length;
        UltimaFechaModificacion = lastWriteTime;
    }

    //Metodo
    public string ToCsv() //retorna una linea del CSV
    {
        return $"{Nombre}, {Tamanio}, {UltimaFechaModificacion}";
    }
}