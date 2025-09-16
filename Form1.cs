using System.Data;
using System.IO;

namespace todolist
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.FormClosing += Form1_FormClosing;
            ToDoListView.CellValueChanged += ToDoListView_CellValueChanged;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        DataTable toDoList = new DataTable();
        private readonly string filePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "todo.txt"
        );
        private readonly string txtFilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
            "todo.txt"
        );

        private void Form1_Load(object sender, EventArgs e)
        {
            toDoList.Columns.Add(".");
            ToDoListView.DataSource = toDoList;
            ToDoListView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.None;
            ToDoListView.Columns[0].Width = 800;
            ToDoListView.RowHeadersVisible = false;
            ToDoListView.Columns[0].HeaderText = "";
            ToDoListView.ColumnHeadersVisible = false;

            if (File.Exists(filePath))
            {
                foreach (var line in File.ReadAllLines(filePath))
                {
                    if (!string.IsNullOrWhiteSpace(line))
                        toDoList.Rows.Add(line);
                }
            }

           
            EnsureSingleEmptyRow();
        }

        private void SaveToDoListToTxt()
        {
            using (StreamWriter writer = new StreamWriter(txtFilePath, false))
            {
                foreach (DataRow row in toDoList.Rows)
                {
                    string value = row[0]?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                        writer.WriteLine(value);
                }
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            using (StreamWriter sw = new StreamWriter(filePath))
            {
                foreach (DataRow row in toDoList.Rows)
                {
                    string value = row[0]?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                        sw.WriteLine(value);
                }
            }
        }

        private void EnsureSingleEmptyRow()
        {
           
            for (int i = toDoList.Rows.Count - 1; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(toDoList.Rows[i][0]?.ToString()))
                {
                    toDoList.Rows.RemoveAt(i);
                }
            }

            
            toDoList.Rows.Add("");
        }

        private void ToDoListView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void RemoveEmptyColumn()
        {
            if (toDoList.Columns.Count <= 1)
                return;

            int colIndex = 0;
            bool isEmpty = true;

            foreach (DataRow row in toDoList.Rows)
            {
                if (!string.IsNullOrWhiteSpace(row[colIndex]?.ToString()))
                {
                    isEmpty = false;
                    break;
                }
            }

            
        }

        private void ToDoListView_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            EnsureSingleEmptyRow();
        }

        private void RemoveEmptyRows()
        {
           
            for (int i = toDoList.Rows.Count - 2; i >= 0; i--)
            {
                if (string.IsNullOrWhiteSpace(toDoList.Rows[i][0]?.ToString()))
                {
                    toDoList.Rows.RemoveAt(i);
                }
            }

            
            if (toDoList.Rows.Count == 0 || !string.IsNullOrWhiteSpace(toDoList.Rows[toDoList.Rows.Count - 1][0]?.ToString()))
            {
                toDoList.Rows.Add("");
            }
        }

        private void ToDoListView_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox textBox)
            {
                textBox.TextChanged -= TextBox_TextChanged;
                textBox.TextChanged += TextBox_TextChanged;
            }
        }

        private void TextBox_TextChanged(object sender, EventArgs e)
        {
            if (ToDoListView.CurrentCell == null)
                return;

            int rowIndex = ToDoListView.CurrentCell.RowIndex;
            
            if (rowIndex == toDoList.Rows.Count - 1)
            {
                var cellValue = ToDoListView.CurrentCell.Value?.ToString();
                if (!string.IsNullOrWhiteSpace(cellValue))
                {
                    
                    if (toDoList.Rows[toDoList.Rows.Count - 1][0].ToString() != "")
                    {
                        toDoList.Rows.Add("");
                    }
                }
            }
        }
    }
}


