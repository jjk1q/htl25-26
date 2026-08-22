namespace FileConverter
{
    /// <summary>
    /// Datei-Operationen zum Ver- und Entschlüsseln von Textdateien
    /// mit dem SquareCode.
    /// </summary>
    public static class TextFileOperations
    {
        /// <summary>
        /// Liest den Inhalt einer Klartextdatei ein, verschlüsselt ihn mit
        /// <see cref="SquareCode.Encrypt(string)"/> und schreibt das Ergebnis
        /// in eine neue Datei mit dem Suffix "_Encrypted", z.B. wird aus
        /// "MyText.txt" die Datei "MyText_Encrypted.txt".
        /// </summary>
        /// <param name="fileName">Zu verschlüsselnde Klartextdatei</param>
        public static void EncryptFile(string fileName)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Liest den Inhalt einer verschlüsselten Datei ein, entschlüsselt ihn mit
        /// <see cref="SquareCode.Decrypt(string)"/> und schreibt das Ergebnis
        /// in eine neue Datei mit dem Suffix "_Decrypted", z.B. wird aus
        /// "MyText_Encrypted.txt" die Datei "MyText_Decrypted.txt".
        /// </summary>
        /// <param name="fileName">Zu entschlüsselnde Datei</param>
        public static void DecryptFile(string fileName)
        {
            throw new NotImplementedException();
        }
    }
}
