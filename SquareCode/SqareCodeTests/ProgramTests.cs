using FileConverter;

namespace SqareCode.Tests
{
    public class ProgramTests
    {
        [Fact]
        public void T01_Condense_NoBlank()
        {
            Assert.Equal("abc", SquareCode.Condense("abc"));
        }

        [Fact]
        public void T02_Condense_OneBlank()
        {
            Assert.Equal("abcde$3", SquareCode.Condense("abc de"));
            Assert.Equal("abcde$5", SquareCode.Condense("abcde "));
            Assert.Equal("abcde$0", SquareCode.Condense(" abcde"));
        }

        [Fact]
        public void T03_Condense_MoorBlanks()
        {
            Assert.Equal("abcde$0$4$7", SquareCode.Condense(" abc de "));
            Assert.Equal("123$1$3", SquareCode.Condense("1 2 3"));
            Assert.Equal("$0$1$2$3", SquareCode.Condense("    "));
        }

        [Fact]
        public void T04_Expand_NoBlank()
        {
            Assert.Equal("abc", SquareCode.Expand("abc"));
            Assert.Equal("abc de", SquareCode.Expand("abcde$3"));
            Assert.Equal("abcde ", SquareCode.Expand("abcde$5"));
            Assert.Equal(" abc de ", SquareCode.Expand("abcde$0$4$7"));
            Assert.Equal("1 2 3", SquareCode.Expand("123$1$3"));
        }

        [Fact]
        public void T05_Expand_MoreBlanks()
        {
            Assert.Equal("abc de", SquareCode.Expand("abcde$3"));
            Assert.Equal("abcde ", SquareCode.Expand("abcde$5"));
            Assert.Equal(" abc de ", SquareCode.Expand("abcde$0$4$7"));
            Assert.Equal("1 2 3", SquareCode.Expand("123$1$3"));
            Assert.Equal("    ", SquareCode.Expand("$0$1$2$3"));
        }


        [Fact]
        public void T06_CreateCypherBoard()
        {
            char[,] board = SquareCode.CreateCypherBoard(4);
            Assert.Equal(2, board.GetLength(0));
            Assert.Equal(2, board.GetLength(1));
            board = SquareCode.CreateCypherBoard(5);
            Assert.Equal(3, board.GetLength(0));
            Assert.Equal(2, board.GetLength(1));
            board = SquareCode.CreateCypherBoard(87);
            Assert.Equal(10, board.GetLength(0));
            Assert.Equal(9, board.GetLength(1));
        }

        [Fact]
        public void T07_FillMessageIntoBoard_NoBlanks()
        {
            string message = "abcde";
            char[,] board = SquareCode.CreateCypherBoard(message.Length);
            SquareCode.FillMessageIntoBoard(message, board);
            char[,] expectedBoard = {
                                    {'a', 'b'},
                                    {'c', 'd'},
                                    {'e', '\0'}};
            Assert.True(CompareBoards(board, expectedBoard), "FillMessageIntoBoard: abcde");
            Assert.Equal("ace bd ", SquareCode.EncryptFromBoard(board));
            Assert.Equal("abcde", SquareCode.DecryptCondensed("ace bd "));
        }

        [Fact]
        public void T08_FillMessageIntoBoard_TextWithBlanks()
        {
            string message = "It is easier for a rich man";
            string condensed = SquareCode.Condense(message);
            string expectedCondensed = "Itiseasierforarichman$2$5$12$16$18$23";
            Assert.Equal(expectedCondensed, condensed);
            char[,] board = SquareCode.CreateCypherBoard(condensed.Length);
            SquareCode.FillMessageIntoBoard(condensed, board);
            char[,] expectedBoard = {
                                    {'I', 't', 'i', 's', 'e', 'a'},
                                    {'s', 'i', 'e', 'r', 'f', 'o'},
                                    {'r', 'a', 'r', 'i', 'c', 'h'},
                                    {'m', 'a', 'n', '$', '2', '$'},
                                    {'5', '$', '1', '2', '$', '1'},
                                    {'6', '$', '1', '8', '$', '2'},
                                    {'3', '\0', '\0', '\0', '\0', '\0'}
            };
            Assert.True(CompareBoards(board, expectedBoard), "Cypherboards stimmen nicht überein");
            string expectedEncrypted = "Isrm563 tiaa$$ iern11 sri$28 efc2$$ aoh$12 ";
            string encrypted = SquareCode.EncryptFromBoard(board);
            Assert.Equal(expectedEncrypted, encrypted);
            Assert.Equal(expectedCondensed, SquareCode.DecryptCondensed(encrypted));
        }

        [Fact]
        public void T09_Decrypt_From_Condensed()
        {
            Assert.Equal("abcde", SquareCode.DecryptCondensed("ace bd "));
            string expectedCondensed = "Itiseasierforarichman$2$5$12$16$18$23";
            string encrypted = "Isrm563 tiaa$$ iern11 sri$28 efc2$$ aoh$12 ";
            Assert.Equal(expectedCondensed, SquareCode.DecryptCondensed(encrypted));
        }

        [Fact]
        public void T10_Encrypt_Decrypt_ShortText()
        {
            string message = "abcde";
            string encrypted = SquareCode.Encrypt(message);
            Assert.Equal("ace bd ", encrypted);
            string decrypted = SquareCode.Decrypt(encrypted);
            Assert.Equal(message, decrypted);
            message =
                "It is easier for a rich man to pass through the eye of a needle " +
                " than it is for a camel to";
            encrypted = SquareCode.Encrypt(message);
            string expected = "Iooheit63$37 trpteso$05$5 iaahdf$1$16$ srselo283$47 eiseer$$55$9 actyta52$46$ shhehc$34$98 imroaa1$35$1 eaofnm22$67$ rnuaie$74$28 ftgntl1$76$7 ";
            Assert.Equal(expected, encrypted);
            decrypted = SquareCode.Decrypt(encrypted);
            Assert.Equal(message, decrypted);

        }

        [Fact]
        public void T11_Encrypt_Decrypt_LongerText()
        {
            string message =
                "It is easier for a rich man to pass through the eye of a needle " +
                " than it is for a camel to";
            string encrypted = SquareCode.Encrypt(message);
            string expected = "Iooheit63$37 trpteso$05$5 iaahdf$1$16$ srselo283$47 eiseer$$55$9 actyta52$46$ shhehc$34$98 imroaa1$35$1 eaofnm22$67$ rnuaie$74$28 ftgntl1$76$7 ";
            Assert.Equal(expected, encrypted);
            string decrypted = SquareCode.Decrypt(encrypted);
            Assert.Equal(message, decrypted);

        }
        bool CompareBoards(char[,] boardA, char[,] boardB)
        {
            if (boardA.GetLength(0) != boardB.GetLength(0)
                || boardA.GetLength(1) != boardB.GetLength(1))
            {
                return false;
            }
            for (int row = 0; row < boardA.GetLength(0); row++)
            {
                for (int col = 0; col < boardB.GetLength(1); col++)
                {
                    if (boardA[row, col] != boardB[row, col])
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}
