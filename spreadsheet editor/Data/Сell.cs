using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Numerics;

namespace spreadsheet_editor.Data
{
    public enum CellStatus
    {
        Dirty,
        ParsingError,
        CalculationError,
        Calculating,
        Ready
    }
    class Cell
    {
        public string Name { get; set; }
        public string Expression { get; set; }
        public object Value { get; private set; }
        public List<CellError> Errors { get; set; } = new List<CellError>();
        public List<string> Dependencies { get; set; } = new List<string>();
        public CellStatus Status { get; set; } = CellStatus.Dirty;

        public void SetValue(object value)
        {
            this.Value = value;
            this.Errors.Clear();
        }
    }
}
