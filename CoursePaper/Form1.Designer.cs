partial class Form1
{
    private System.Windows.Forms.ListBox listBoxObjects;
    private System.Windows.Forms.ComboBox typeComboBox; 
    private System.Windows.Forms.TextBox outputTextBox;
    private System.Windows.Forms.Button PropertiesButton;
    private System.Windows.Forms.Button ActionsButton;
    private System.Windows.Forms.Button AddObjectButton;
    private System.Windows.Forms.Button loadButton;
    private System.Windows.Forms.Button saveButton;
    private System.Windows.Forms.TextBox inputTextBox; 
    private System.Windows.Forms.Button deleteButton;
    private System.Windows.Forms.Button AllitemsCheck;
    
    private void InitializeComponent()
    {
        this.listBoxObjects = new System.Windows.Forms.ListBox();
        this.typeComboBox = new System.Windows.Forms.ComboBox(); 
        this.outputTextBox = new System.Windows.Forms.TextBox();

        this.PropertiesButton = new System.Windows.Forms.Button();
        this.ActionsButton = new System.Windows.Forms.Button();
        this.AddObjectButton = new System.Windows.Forms.Button();
        this.saveButton = new System.Windows.Forms.Button();
        this.loadButton = new System.Windows.Forms.Button();
        this.inputTextBox = new System.Windows.Forms.TextBox();
        this.deleteButton = new System.Windows.Forms.Button();
        this.AllitemsCheck = new System.Windows.Forms.Button();
        
        // Установка свойств формы.
        this.SuspendLayout();
        this.ClientSize = new System.Drawing.Size(600, 400);
        this.Name = "Form1";
        this.Text = "Курсовая Работа";
        this.BackColor = System.Drawing.Color.DarkGray; 


        this.typeComboBox.Location = new System.Drawing.Point(380, 20);
        this.typeComboBox.Name = "typeComboBox";
        this.typeComboBox.Size = new System.Drawing.Size(130, 30);
        this.typeComboBox.TabIndex = 1;
        this.typeComboBox.Font = new System.Drawing.Font("Segoe UI", 10); 
        this.typeComboBox.Items.AddRange(new object[] { "Конструктор", "Железная дорога","Кукла","Настольная игра","Медиафайл","Видеоигра"}); 
        this.typeComboBox.SelectedIndexChanged += new System.EventHandler(this.TypeComboBox_SelectedIndexChanged); 

        // 
        // listBoxObjects
        // 
        this.listBoxObjects.ItemHeight = 10;
        this.listBoxObjects.Location = new System.Drawing.Point(380, 58);
        this.listBoxObjects.Name = "listBoxObjects";
        this.listBoxObjects.Size = new System.Drawing.Size(200, 255);
        this.listBoxObjects.TabIndex = 0;
        this.listBoxObjects.Font = new System.Drawing.Font("Segoe UI", 10); 

        // 
        // outputTextBox
        // 
        this.outputTextBox.Location = new System.Drawing.Point(20, 20);
        this.outputTextBox.Multiline = true;
        this.outputTextBox.Name = "outputTextBox";
        this.outputTextBox.ReadOnly = true;
        this.outputTextBox.Size = new System.Drawing.Size(350, 280);
        this.outputTextBox.TabIndex = 2;
        this.outputTextBox.BackColor = System.Drawing.Color.White;
        this.outputTextBox.Font = new System.Drawing.Font("Segoe UI", 10); 
        this.outputTextBox.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;

        // 
        // showPropertiesButton
        //
        this.PropertiesButton.Location = new System.Drawing.Point(20, 320);
        this.PropertiesButton.Name = "showPropertiesButton";
        this.PropertiesButton.Size = new System.Drawing.Size(170, 25);
        this.PropertiesButton.TabIndex = 4;
        this.PropertiesButton.Text = "Свойства объекта";
        this.PropertiesButton.Font = new System.Drawing.Font("Segoe UI", 9); 
        this.PropertiesButton.BackColor = System.Drawing.Color.DimGray; 
        this.PropertiesButton.FlatStyle = FlatStyle.Flat; 
        this.PropertiesButton.Click += new System.EventHandler(this.ShowProperties);

        // 
        // performActionsButton
        //
        this.ActionsButton.Location = new System.Drawing.Point(200, 320);
        this.ActionsButton.Name = "performActionsButton";
        this.ActionsButton.Size = new System.Drawing.Size(170, 25);
        this.ActionsButton.TabIndex = 5;
        this.ActionsButton.Text = "Действия объекта";
        this.ActionsButton.Font = new System.Drawing.Font("Segoe UI", 9); 
        this.ActionsButton.BackColor = System.Drawing.Color.DimGray; 
        this.ActionsButton.FlatStyle = FlatStyle.Flat; 
        this.ActionsButton.Click += new System.EventHandler(this.PerformActions);

        this.AllitemsCheck.Location = new System.Drawing.Point(20, 360);
        this.AllitemsCheck.Name = "performActionsButton";
        this.AllitemsCheck.Size = new System.Drawing.Size(350, 25);
        this.AllitemsCheck.TabIndex = 5;
        this.AllitemsCheck.Text = "Свойства всех объектов";
        this.AllitemsCheck.Font = new System.Drawing.Font("Segoe UI", 9);
        this.AllitemsCheck.BackColor = System.Drawing.Color.DimGray; 
        this.AllitemsCheck.FlatStyle = FlatStyle.Flat; 
        this.AllitemsCheck.Click += new System.EventHandler(this.AllItems);

        this.AddObjectButton.Location = new System.Drawing.Point(520, 20);
        this.AddObjectButton.Name = "AddObjectButtonBox";
        this.AddObjectButton.Size = new System.Drawing.Size(60, 25);
        this.AddObjectButton.TabIndex = 5;
        this.AddObjectButton.Text = "Добавить";
        this.AddObjectButton.Font = new System.Drawing.Font("Segoe UI", 7); 
        this.AddObjectButton.BackColor = System.Drawing.Color.LightBlue; 
        this.AddObjectButton.FlatStyle = FlatStyle.Flat; 
        this.AddObjectButton.Click += new System.EventHandler(this.AddObject);

        this.saveButton.Location = new System.Drawing.Point(380, 360);
        this.saveButton.Name = "saveButton";
        this.saveButton.Size = new System.Drawing.Size(95, 25);
        this.saveButton.TabIndex = 7;
        this.saveButton.Text = "Сохранить";
        this.saveButton.Font = new System.Drawing.Font("Segoe UI", 9); 
        this.saveButton.BackColor = System.Drawing.Color.LightBlue; 
        this.saveButton.FlatStyle = FlatStyle.Flat; 
        this.saveButton.Click += new System.EventHandler(this.SaveDataToFile);

        // 
        // loadButton
        //
        this.loadButton.Location = new System.Drawing.Point(485, 360);
        this.loadButton.Name = "loadButton";
        this.loadButton.Size = new System.Drawing.Size(95, 25);
        this.loadButton.TabIndex = 8;
        this.loadButton.Text = "Загрузить";
        this.loadButton.Font = new System.Drawing.Font("Segoe UI", 9); 
        this.loadButton.BackColor = System.Drawing.Color.LightBlue; 
        this.loadButton.FlatStyle = FlatStyle.Flat; 
        this.loadButton.Click += new System.EventHandler(this.LoadDataFromFile);

        this.deleteButton.Location = new System.Drawing.Point(380, 320);
        this.deleteButton.Name = "loadButton";
        this.deleteButton.Size = new System.Drawing.Size(200, 25);
        this.deleteButton.TabIndex = 8;
        this.deleteButton.Text = "Удалить Объект";
        this.deleteButton.Font = new System.Drawing.Font("Segoe UI", 7); 
        this.deleteButton.BackColor = System.Drawing.Color.LightBlue;
        this.deleteButton.FlatStyle = FlatStyle.Flat; 
        this.deleteButton.Click += new System.EventHandler(this.DeleteObject);

        // Добавление элементов управления на форму.
        this.Controls.Add(this.listBoxObjects);
        this.Controls.Add(this.AddObjectButton);
        this.Controls.Add(this.typeComboBox); 
        this.Controls.Add(this.outputTextBox);
        this.Controls.Add(this.PropertiesButton);
        this.Controls.Add(this.ActionsButton);
        this.Controls.Add(this.saveButton); 
        this.Controls.Add(this.loadButton);
        this.Controls.Add(this.AllitemsCheck);
        this.Controls.Add(this.deleteButton);
        

        this.ResumeLayout(false);
    }

    // Изменение текста в outputTextBox в зависимости от выбранного типа.
    private void TypeComboBox_SelectedIndexChanged(object sender, EventArgs e){ outputTextBox.Text = $"Выбранный тип: {typeComboBox.SelectedItem.ToString()}";}
    
}
