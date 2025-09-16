namespace todolist
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            ToDoList = new Label();
            ToDoListView = new DataGridView();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)ToDoListView).BeginInit();
            SuspendLayout();
            // 
            // ToDoList
            // 
            ToDoList.Font = new Font("Franklin Gothic Medium", 24F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            ToDoList.Location = new Point(12, -1);
            ToDoList.Name = "ToDoList";
            ToDoList.Size = new Size(296, 97);
            ToDoList.TabIndex = 0;
            ToDoList.Text = "To Do List";
            ToDoList.TextAlign = ContentAlignment.TopCenter;
            ToDoList.Click += label1_Click;
            // 
            // ToDoListView
            // 
            ToDoListView.AllowDrop = true;
            ToDoListView.AllowUserToAddRows = false;
            ToDoListView.AllowUserToDeleteRows = false;
            ToDoListView.AllowUserToResizeColumns = false;
            ToDoListView.AllowUserToResizeRows = false;
            ToDoListView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            ToDoListView.EditMode = DataGridViewEditMode.EditOnKeystroke;
            ToDoListView.Location = new Point(12, 36);
            ToDoListView.Name = "ToDoListView";
            ToDoListView.Size = new Size(296, 388);
            ToDoListView.TabIndex = 1;
            ToDoListView.CellContentClick += ToDoListView_CellContentClick;
            // 
            // label1
            // 
            label1.Font = new Font("Franklin Gothic Medium", 8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label1.Location = new Point(202, 426);
            label1.Name = "label1";
            label1.Size = new Size(126, 29);
            label1.TabIndex = 2;
            label1.Text = "By Janusz Lorek";
            label1.TextAlign = ContentAlignment.TopCenter;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GrayText;
            ClientSize = new Size(320, 443);
            Controls.Add(label1);
            Controls.Add(ToDoListView);
            Controls.Add(ToDoList);
            Name = "Form1";
            Text = "ToDoList";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)ToDoListView).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label ToDoList;
        private DataGridView ToDoListView;
        private Label label1;
    }
}
