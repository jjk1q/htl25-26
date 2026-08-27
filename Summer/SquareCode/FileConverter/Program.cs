// Kleines interaktives Programm, um die Ver- und Entschlüsselung
// von Textdateien mit dem SquareCode zu überprüfen.
using FileConverter;

Console.WriteLine("=========================");
Console.WriteLine("* Square Code Encryption *");
Console.WriteLine("=========================");





bool finished = false;
do
{
    finished = PerformOperation();
} while (!finished);

Console.WriteLine("Vielen Dank, dass ich Dir helfen durfte!");


/// <summary>
/// Präsentiert ein Menü, um eine Datei zu ver- oder entschlüsseln,
/// und führt die vom Benutzer gewählte Operation aus.
/// Wenn "Ende" ausgewählt wurde, wird true zurückgegeben.
/// </summary>
/// <returns>finished</returns>
bool PerformOperation()
{
    int input;
    do
    {
        Console.WriteLine("1.Eine Klartextdatei lesen und verschlüsseln");
        Console.WriteLine("2.Eine verschlüsselte Textdatei lesen und entschlüsseln");
        Console.WriteLine("3.Ende");
        Console.Write(": ");
    }while(!int.TryParse(Console.ReadLine(), out input)
    || input < 1 || input > 3);

    if(input == 3) return true;
    Console.WriteLine("File muss in dem selbem Explorer sein");

    string fileName = GetFileName();

    if(input == 1)
    {
        string[] fileInput = File.ReadAllLines(fileName);
        string[] encrypted = new string[fileInput.Length];
        for(int i = 0; i < encrypted.Length; i++)
        {
            encrypted[i] = SquareCode.Encrypt(fileInput[i]);
        }
        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        string ext = Path.GetExtension(fileName);
        string newName = fileNameWithoutExt + "_Encrypted" + ext;
        File.WriteAllLines(newName, encrypted);
    }
    else
    {
        string[] fileInput = File.ReadAllLines(fileName);
        string[] decrypted = new string[fileInput.Length];
        for(int i = 0; i < decrypted.Length; i++)
        {
            decrypted[i] = SquareCode.Decrypt(fileInput[i]);
        }
        string fileNameWithoutExt = Path.GetFileNameWithoutExtension(fileName);
        string ext = Path.GetExtension(fileName);
        string newName = fileNameWithoutExt.Replace("_Encrypted", "_Decrypted") + ext;
        File.WriteAllLines(newName, decrypted);
    }
    
    return false;
}

/// <summary>
/// Erfragen eines Dateinamen vom Benutzer.
/// Gibt dieser einen ungültigen Dateinamen ein
/// (Datei existiert nicht), wird das Einlesen
/// solange wiederholt, bis ein gültiger Dateiname
/// eingelesen wurde.
/// Verwende File.Exists
/// </summary>
/// <returns>Gültiger Dateiname (Datei existiert)</returns>
string GetFileName()
{
    bool running = false;
    string fileName = "";
    do
    {
        Console.Write("Dateiname: ");
        fileName = Console.ReadLine();
        if(File.Exists(fileName))
        {
            running = true;
        }
    }while(!running);
    return fileName;
}
