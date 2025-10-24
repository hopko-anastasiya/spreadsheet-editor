using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spreadsheet_editor.Data
{
    public static class CellName
    {
        public static string GetName(int colIndex, int rowIndex)
        {
            string rowNumber = (rowIndex + 1).ToString();
            string columnLetters = string.Empty;
            int current = colIndex;

            while (current >= 0)
            {
                int remainder = current % 26;
                char letter = (char)('A' + remainder);
                columnLetters = letter + columnLetters;
                current = (current / 26) - 1;
            }

            return columnLetters + rowNumber;
        }

        public static (int RowIndex, int ColIndex) GetCoordinates(string cellName)
        {
            string columnPart = "";
            string rowPart = "";

            foreach (char c in cellName.ToUpper())
            {
                if (char.IsLetter(c))
                {
                    columnPart += c;
                }
                else if (char.IsDigit(c))
                {
                    rowPart += c;
                }
            }

            int colIndex = 0;
            for (int i = 0; i < columnPart.Length; i++)
            {
                colIndex *= 26;
                colIndex += columnPart[i] - 'A' + 1;
            }
            colIndex--;

            if (!int.TryParse(rowPart, out int rowIndexOneBased) || rowIndexOneBased < 1)
            {
                throw new FormatException($"Некоректний формат імені рядка: {cellName}");
            }
            int rowIndex = rowIndexOneBased - 1;

            return (rowIndex, colIndex);
        }
    }
}
