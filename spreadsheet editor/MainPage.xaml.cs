using System.Collections.ObjectModel;
using spreadsheet_editor.Data;
using System.Numerics;
using Microsoft.Maui.Controls.Shapes;

namespace spreadsheet_editor
{
    public partial class MainPage : ContentPage
    {
        private Table table;
        public MainPage()
        {
            InitializeComponent();

            table = new Table(10, 10);

            DisplayTable();
        }

        private void DisplayTable()
        {
            TableGrid.RowDefinitions.Clear();
            TableGrid.ColumnDefinitions.Clear();
            TableGrid.Children.Clear();

            int rows = table.RowCount;
            int cols = table.ColCount;

            TableGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            for (int c = 0; c < cols; c++)
                TableGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

            TableGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            for (int r = 0; r < rows; r++)
                TableGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

            for (int c = 0; c < cols; c++)
            {
                var label = new Label
                {
                    Text = ((char)('A' + c)).ToString(),
                    FontAttributes = FontAttributes.Bold,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    BackgroundColor = Color.FromArgb("#2A3756"),
                    TextColor = Colors.White,
                    Padding = 4
                };
                var border = new Border
                {
                    Content = label,
                    Stroke = Colors.Black,
                    StrokeThickness = 0.2,
                    Padding = 0,
                    Margin = 0
                };
                TableGrid.Add(border, c + 1, 0);
            }

            for (int r = 0; r < rows; r++)
            {
                var label = new Label
                {
                    Text = (r + 1).ToString(),
                    FontAttributes = FontAttributes.Bold,
                    HorizontalTextAlignment = TextAlignment.Center,
                    VerticalTextAlignment = TextAlignment.Center,
                    BackgroundColor = Color.FromArgb("#2A3756"),
                    TextColor = Colors.White,
                    Padding = 4
                };
                var border = new Border
                {
                    Content = label,
                    Stroke = Colors.Black,
                    StrokeThickness = 0.1,
                };
                TableGrid.Add(border, 0, r + 1);
            }

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    var cell = table.Rows[r].Cells[c];

                    var entry = new Entry
                    {
                        Text = cell.Expression,
                        BackgroundColor = Colors.White,
                        HorizontalTextAlignment = TextAlignment.Center,
                        WidthRequest = 70,
                        TextColor = Color.FromArgb("#2A3756")
                    };

                    var border = new Border
                    {
                        Content = entry,
                        Stroke = Colors.Black,
                        StrokeThickness = 0.1,
                    };

                    entry.TextChanged += (s, e) => cell.Expression = entry.Text;
                    
                    entry.Focused += (s, e) => entry.BackgroundColor = Color.FromArgb("#402A3756"); 
                    entry.Unfocused += (s, e) => entry.BackgroundColor = Colors.White;

                    TableGrid.Add(border, c + 1, r + 1);
                }
            }
        }

        private void AddRowButton_Clicked(object sender, EventArgs e)
        {
            table.AddRow();
            DisplayTable();
        }
        private void DeleteRowButton_Clicked(object sender, EventArgs e)
        {
            table.DeleteRow();
            DisplayTable();
        }
        private void AddColumnButton_Clicked(object sender, EventArgs e)
        {
            table.AddColumn();
            DisplayTable();
        }
        private void DeleteColumnButton_Clicked(object sender, EventArgs e)
        {
            table.DeleteColumn();
            DisplayTable();
        }

        private async void AboutButton_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Довідка", "Вітаємо в табличному редакторі! \n \nДоступні операції та функції: \n1) +, -, *, / (бінарні операції) \n2) +, - (унарні операції) \n3) ^ (піднесення у степінь) \n4) =, <, > \n5) <=, >=, <> \n \nПриємного вам користування:)", "OK");
        }
        private async void ExitButton_Clicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Підтвердження", "Ви дійсно бажаєте вийти?", "Так", "Ні");
            if (answer)
            {
                //await AskToSave();
                System.Environment.Exit(0);
            }
        }
    }
}
