using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace spreadsheet_editor.Data
{
    public enum ErrorType
    {
        SyntaxError,
        MissingBraces,
        InvalidCharacter,
        CyclicReference,
        UnknownCell,
        DivisionByZero,
        InvalidType
    }
    public class CellError
    {
        public ErrorType Type { get; }
        public string Message { get; }

        public int Position { get; }

        public CellError(ErrorType type, string message, int position = -1)
        {
            this.Type = type;
            this.Message = message ?? "Невідома помилка";
            this.Position = position;
        }

        public override string ToString()
        {
            if (Position >= 0)
            {
                return $"[{Type} у позиції {Position}]: {Message}";
            }
            return $"[{Type}]: {Message}";
        }

    }
}
