using System.Data.Common;
using System.Text;

string nombre_archivo;
Console.WriteLine("Ingrese el nombre del MP3 a leer:");
nombre_archivo = Console.ReadLine();

if(File.Exists(nombre_archivo))
{
    FileStream archivo = new FileStream(nombre_archivo, FileMode.Open);

    //Me muevo hasta donde empieza el tag y leo
    byte[] buffer = new byte[128];
    archivo.Seek(-128, SeekOrigin.End);
    int lectura = archivo.Read(buffer, 0, 128);

    //Convierto en string y mando cada parte a una instancia de Id3v1Tag 
    string titulo = Encoding.Default.GetString(buffer, 3, 30);
    string artista = Encoding.Default.GetString(buffer, 33, 30); //el segundo parametro es la cant de bytes a leer, no la posicion final
    string album = Encoding.Default.GetString(buffer, 63, 30);
    string anio = Encoding.Default.GetString(buffer, 93, 4);
    Id3v1Tag infoMP3 = new Id3v1Tag(titulo, artista, album, anio);
    infoMP3.EscribirTag();

} else
{
    Console.WriteLine("No existe el archivo.");
}

public class Id3v1Tag
{
    public string titulo{ get; set; }
    public string artista{ get; set; }
    public string album{ get; set; }
    public string anio{ get; set; }

    //Constructora
    public Id3v1Tag(string Titulo, string Artista, string Album, string Anio)
    {
        titulo = Titulo;
        artista = Artista;
        album = Album;
        anio = Anio;
    }

    public void EscribirTag()
    {
        Console.WriteLine($"Titulo: {titulo}");
        Console.WriteLine($"Artista: {artista}");
        Console.WriteLine($"Album: {album}");
        Console.WriteLine($"Año: {anio}");
    }
}