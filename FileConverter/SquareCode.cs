using System;
using System.Security.Cryptography;

namespace FileConverter
{
    public class SquareCode
    {
        /// <summary>
        /// First, two separate strings are built: One string containing all characters
        /// from the message without any blanks, one string containing a '$' followed
        /// by the position of a specific blank in the original message.
        /// Finally, both strings are appended and returned as a single condensed string.
        /// </summary>
        /// <param name="message">Original message perhaps containing blanks</param>
        /// <returns>condensed string</returns>
        public static string Condense(string message)
        {
            string whiteSpaces = "";
            string condensedMessage = "";

            for(int i = 0; i < message.Length; i++)
            {
                if(char.IsWhiteSpace(message[i]))
                {
                    whiteSpaces += $"${i}";
                }
                else
                {
                    condensedMessage += message[i];
                }
            }
            return condensedMessage + whiteSpaces;
        }

        /// <summary>
        /// A condensed string, where all the blanks are listed
        /// at the end of the string as a sequence of '$' followed
        /// by the blank position in the original string, must be 
        /// converted back into the original message.
        /// </summary>
        /// <param name="condensedMessage"></param>
        /// <returns></returns>
        public static string Expand(string condensedMessage)
        {
            
            string[] tempWhiteSpacePositions = condensedMessage.Split('$');
            if(tempWhiteSpacePositions.Length == 1) return condensedMessage;

            int[] whiteSpacePositions = new int[tempWhiteSpacePositions.Length - 1];
            string originalMessage = "";

            for(int i = 0; i < whiteSpacePositions.Length; i++)
            {
                whiteSpacePositions[i] = int.Parse(tempWhiteSpacePositions[i + 1]);
            }

            
            for(int i = 0, count = 0, textIndex = 0; i < tempWhiteSpacePositions[0].Length + whiteSpacePositions.Length; i++)
            {
                if(count < whiteSpacePositions.Length && i == whiteSpacePositions[count])
                {
                    originalMessage += " "; 
                    count ++;
                }
                else
                {
                    originalMessage += tempWhiteSpacePositions[0][textIndex];
                    textIndex++;
                }    
            }
            
            return originalMessage;
        }

        /// <summary>
        /// This method creates an empty two-dimensional array of
        /// characters, which is big enough for the given amount
        /// of characters (messageLength).
        /// Take the square root of the size and set the resulting
        /// integer value as width and height of the matrix.
        /// If the square root is a floating point value with digits after
        /// the comma, the width and height is too small. In this
        /// case, the height of the array must be increased by one.
        /// </summary>
        /// <param name="messageLength"></param>
        /// <returns></returns>
        public static char[,] CreateCypherBoard(int messageLength)
        {
            int root = (int)Math.Sqrt(messageLength);
            if(root * root < messageLength)
            {
                return new char[root + 1, root];
            }
            else
            {
                return new char[root, root];
            }
        }

        /// <summary>
        /// A message is filled into the given 2-dimensional
        /// character array. Starting from left top, each line
        /// is filled one after each other.
        /// </summary>
        /// <param name="message"></param>
        /// <param name="cipherBoard"></param>
        public static void FillMessageIntoBoard(string message, char[,] cipherBoard)
        {
            int count = 0;
            for(int y = 0; y < cipherBoard.GetLength(0); y++)
            {
                for(int x = 0; x < cipherBoard.GetLength(1) && count < message.Length; x++)
                {
                    cipherBoard[y, x] = message[count++];
                }
            }
        }

        /// <summary>
        /// Reads the cipher board column by column, skipping empty
        /// ('\0') cells, and appends a blank after each column to
        /// produce the encrypted string.
        /// </summary>
        /// <param name="cypherBoard">Board filled with the condensed message</param>
        /// <returns>Encrypted, space-separated text</returns>
        public static string EncryptFromBoard(char[,] cypherBoard)
        {
            string encryptredMessage = "";
            for(int i = 0; i < cypherBoard.GetLength(1); i++)
            {
                for(int j = 0; j < cypherBoard.GetLength(0); j++)
                {
                    if(cypherBoard[j, i] != '\0')
                        encryptredMessage += cypherBoard[j, i];
                }
                encryptredMessage += ' ';
            }
            return encryptredMessage;
        }

        /// <summary>
        /// Encrypts the given text using the SquareCode cipher: the text
        /// is condensed, filled into a cipher board and read out column
        /// by column.
        /// </summary>
        /// <param name="text">Plain text to encrypt</param>
        /// <returns>Encrypted text</returns>
        public static string Encrypt(string text)
        {
            text = Condense(text);  
            char[,] board = CreateCypherBoard(text.Length);
            FillMessageIntoBoard(text, board);
            return EncryptFromBoard(board);
        }

        /// <summary>
        /// Decrypts a text previously encrypted with <see cref="Encrypt(string)"/>.
        /// </summary>
        /// <param name="text">Encrypted text</param>
        /// <returns>Original plain text</returns>
        public static string Decrypt(string text)
        {
            return Expand(DecryptCondensed(text));
        }

        /// <summary>
        /// Reads an encrypted message line by line and reconstructs the
        /// condensed message by reading the characters column by column,
        /// the reverse of <see cref="EncryptFromBoard(char[,])"/>.
        /// </summary>
        /// <param name="encryptedMessage">Encrypted, space-separated message</param>
        /// <returns>Condensed message</returns>
        public static string DecryptCondensed(string encryptedMessage)
        {
            string[] parts = encryptedMessage.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            string returnValue = "";
            for(int i = 0; i < parts[0].Length; i++)
            {
                for(int j = 0; j < parts.Length; j++)
                {
                    if(i < parts[j].Length)
                    {
                        returnValue += parts[j][i];
                    }
                }
            }
            return returnValue;
        }

 
    }

}
