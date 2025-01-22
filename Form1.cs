using System;
using System.Collections.Generic;
using System.Windows.Forms;
using System.Text.Json;

public partial class Form1 : Form
{
    private List<object> items = new List<object>();
    public delegate void IplayAction();
    public delegate void ImediaAction();
    public delegate void IplayImedia(IPlayble playble, IMedia media);
    private Dictionary<Type, IplayAction> IplayActions = new Dictionary<Type, IplayAction>();
    private Dictionary<Type, ImediaAction> ImediaActions = new Dictionary<Type, ImediaAction>();
    private Dictionary<Type, IplayImedia> IplayImediactions = new Dictionary<Type, IplayImedia>();

    public Form1()
    {
        InitializeComponent();
 
        IplayActions[typeof(Constructor)] = () => ((IPlayble)items[listBoxObjects.SelectedIndex]).className();
        IplayActions[typeof(RailwayToy)] = () => ((IPlayble)items[listBoxObjects.SelectedIndex]).className();
        IplayActions[typeof(Doll)] = () => ((IPlayble)items[listBoxObjects.SelectedIndex]).className();
        IplayActions[typeof(BoardGame)] = () => ((IPlayble)items[listBoxObjects.SelectedIndex]).className();
        ImediaActions[typeof(MediaFile)] = () => ((IMedia)items[listBoxObjects.SelectedIndex]).LoadMedia();

        IplayImediactions[typeof(VideoGame)] = (playble, media) =>
        {
            playble.className();
            playble.unboxing();
            media.LoadMedia();
            playble.play(); 
            media.Pause();
            media.Stop();
            playble.hide();
        };
    }

    // Обработчик события для кнопки "Добавить".
    private void AddObject(object sender, EventArgs e)
    {
        var selectedType = this.typeComboBox.SelectedItem;
        string selectedTypeString = selectedType != null ? selectedType.ToString() : string.Empty;

        Console.WriteLine(selectedType);
        if (selectedType != null)
        {
            string[] inputValues = ShowInput("Введите данные",selectedTypeString);
            if (inputValues != null && inputValues.Length == 4)
            {
                // Обработка введенных данныхs
                string Name = inputValues[0];
                int Price = int.Parse(inputValues[1]);
                string ageLimits = inputValues[3];
            
                switch (selectedTypeString)
                {
                    case "Конструктор":
                        int CountDetails = int.Parse(inputValues[2]);
                        items.Add(new Constructor(Name,selectedTypeString, Price,CountDetails,ageLimits));
                        listBoxObjects.Items.Add($"{selectedTypeString}:{Name}");
                    break;

                    case "Железная дорога":
                        CountDetails = int.Parse(inputValues[2]);
                        items.Add(new RailwayToy(Name,selectedTypeString, Price,CountDetails,ageLimits));
                        listBoxObjects.Items.Add($"{selectedTypeString}:{Name}");
                    break;

                    case "Кукла":
                        CountDetails = int.Parse(inputValues[2]);
                        items.Add(new Doll(Name,selectedTypeString, Price,CountDetails,ageLimits));
                        listBoxObjects.Items.Add($"{selectedTypeString}:{Name}");
                    break;

                    case "Настольная игра":
                        CountDetails = int.Parse(inputValues[2]);
                        items.Add(new BoardGame(Name,selectedTypeString, Price,CountDetails,ageLimits));
                        listBoxObjects.Items.Add($"{selectedTypeString}:{Name}");
                    break;

                    case "Медиафайл":
                        string Duaration = inputValues[2];
                        string Format  = ageLimits;
                        items.Add(new MediaFile(Price, selectedTypeString, Name, Duaration, Format));
                        listBoxObjects.Items.Add($"{selectedTypeString}: {Name}");
                    break;

                    case "Видеоигра":
                        string Wieght = inputValues[2];
                        string Developer  = ageLimits;
                        items.Add(new VideoGame(Name, selectedTypeString, Price, Wieght, Developer));
                        listBoxObjects.Items.Add($"{selectedTypeString}: {Name}");
                    break;
                }
            }     
        }
        else{MessageBox.Show("Пожалуйста, выберите тип перед добавлением.");}
    }

    // Обработчик события для кнопки "Свойства объекта".
    private void ShowProperties(object sender, EventArgs e)
    {
        if (listBoxObjects.SelectedIndex >= 0){outputTextBox.Text = items[listBoxObjects.SelectedIndex].ToString();}
        else{MessageBox.Show("Пожалуйста, выберите объект перед просмотром.");}
    }

    // Обработчик события для кнопки "Свойства всех объектов".
    private void AllItems(object sender, EventArgs e)
    {
        if (items.Count() > 0)
        {
            outputTextBox.Clear();
            int i =0;
            foreach (var toyObject in items)
            {
                if (i > 0){outputTextBox.Text += "\r\n-------------------\r\n";}
                outputTextBox.Text += toyObject.ToString();       
                i++;
            }
        }
        else{MessageBox.Show("У вас нет ни одного объекта, добавьте или загрузите объект.");}
    }

    // Обработчик события для кнопки "Удалить объект".
    private void DeleteObject(object sender, EventArgs e)
    {
        if (listBoxObjects.SelectedIndex >= 0)
        {
            items.RemoveAt(listBoxObjects.SelectedIndex); 
            outputTextBox.Clear();
            listBoxObjects.Items.RemoveAt(listBoxObjects.SelectedIndex);
            MessageBox.Show($"Элемент удален.");

        }
        else{MessageBox.Show("Пожалуйста, выберите объект перед удалением.");}
    }

    // Обработчик события для кнопки "Действия объекта".
    private void PerformActions(object sender, EventArgs e)
    {
        if (listBoxObjects.SelectedIndex >= 0)
        {
            object selectedItem = items[listBoxObjects.SelectedIndex];
            outputTextBox.Clear();

            Type itemType = selectedItem.GetType();

            // Выполнение действий Iplayble.
            if (IplayActions.ContainsKey(itemType))
            {
                IplayActions[itemType].Invoke();
                outputTextBox.AppendText("Выполняются действия IPlayble:\n");
                if (selectedItem is IPlayble Playble)
                {
                    Playble.unboxing();
                    Playble.play();
                    Playble.hide();
                }
            }

            // Выполнение действий Imediable.
            if (ImediaActions.ContainsKey(itemType))
            {
                outputTextBox.AppendText("\nВыполняются действия IMedia:\n");
                ImediaActions[itemType].Invoke();
                if (selectedItem is IMedia IMediable)
                {
                    IMediable.play();
                    IMediable.Pause();
                    IMediable.Stop();

                }
            }

            if (selectedItem is IPlayble playble && selectedItem is IMedia media){
                outputTextBox.AppendText("\nВыполняются действия IMedia и IPlayble:\n");
                IplayImediactions[typeof(VideoGame)](playble, media);}
        }
        else{MessageBox.Show("Пожалуйста, выберите объект перед использованием.");}
    }

    // Функция для заполения данных объекта.
    private string[] ShowInput(string title,string typeToy)
    {
        string[] result = null; 
        using (Form form = new Form())
        {
            form.Text = title;
            form.Width = 400;
            form.Height = 250;
            Label label1; 
            Label label2;
            Label label3;
            Label label4;

            if (typeToy == "Медиафайл")
            {
                label1 = new Label { Text = "Название:", Left = 10, Top = 20, Width = 100 };
                label2 = new Label { Text = "Цена:", Left = 10, Top = 60, Width = 100 };
                label3 = new Label { Text = "длительность:", Left = 10, Top = 100, Width = 100 };
                label4 = new Label { Text = "Формат", Left = 10, Top = 140, Width = 100,Height = 30 };
            }
            else if (typeToy == "Видеоигра")
            {
                label1 = new Label { Text = "Название:", Left = 10, Top = 20, Width = 100 };
                label2 = new Label { Text = "Цена:", Left = 10, Top = 60, Width = 100 };
                label3 = new Label { Text = "вес:", Left = 10, Top = 100, Width = 100 };
                label4 = new Label { Text = "Разработчик", Left = 10, Top = 140, Width = 100,Height = 30 };
            }
            else
            {
                label1 = new Label { Text = "Название:", Left = 10, Top = 20, Width = 100 };
                label2 = new Label { Text = "Цена:", Left = 10, Top = 60, Width = 100 };
                label3 = new Label { Text = "Кол-во деталей:", Left = 10, Top = 100, Width = 100 };
                label4 = new Label { Text = "Возрастные\nограничения", Left = 10, Top = 140, Width = 100,Height = 30 };
            }

            TextBox textBox1 = new TextBox { Left = 120, Top = 20, Width = 240 };
            TextBox textBox2 = new TextBox { Left = 120, Top = 60, Width = 240 };
            TextBox textBox3 = new TextBox { Left = 120, Top = 100, Width = 240 };
            TextBox textBox4 = new TextBox { Left = 120, Top = 140, Width = 240 };
            Button okButton = new Button { Text = "OK", Left = 280, Width = 80, Top = 170, DialogResult = DialogResult.OK };

            form.Controls.Add(label1);
            form.Controls.Add(label2);
            form.Controls.Add(label3);
            form.Controls.Add(label4);
            form.Controls.Add(textBox1);
            form.Controls.Add(textBox2);
            form.Controls.Add(textBox3);
            form.Controls.Add(textBox4);
            form.Controls.Add(okButton);
            form.AcceptButton = okButton;

            while (result == null)
            {
                if (form.ShowDialog() == DialogResult.OK)
                {
                    // Проверка на пустые поля
                    if (string.IsNullOrWhiteSpace(textBox1.Text) || 
                        string.IsNullOrWhiteSpace(textBox2.Text) || 
                        string.IsNullOrWhiteSpace(textBox3.Text) ||
                        string.IsNullOrWhiteSpace(textBox4.Text))
                    {MessageBox.Show("Пожалуйста, заполните все поля.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);}
                    else{ result = new string[] { textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text};}
                }
                else{return null;}
            }
            return result; 
        }
    }

    // Обработчик события для кнопки "Сохранить".
    private void SaveDataToFile(object sender, EventArgs e)
    {
        if (items.Count() > 0)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    var jsonString = JsonSerializer.Serialize(items);
                    File.WriteAllText(sfd.FileName, jsonString);
                    MessageBox.Show("Данные успешно сохранены.", "Успех", MessageBoxButtons.OK);
                }
            }
        }
        else{MessageBox.Show("Нет объектов для сохранения.");}
    }

    // Обработчик события для кнопки "Загрузить".
    private void LoadDataFromFile(object sender, EventArgs e)
    {
        using (OpenFileDialog ofd = new OpenFileDialog())
        {
            ofd.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                listBoxObjects.Items.Clear();
                items.Clear();
                outputTextBox.Clear();
                var jsonString = File.ReadAllText(ofd.FileName);
                
                // Печать содержимого файла JSON
                Console.WriteLine("Содержимое JSON файла:");
                Console.WriteLine(jsonString);
                
                try
                {
                    using (JsonDocument doc = JsonDocument.Parse(jsonString))
                    {
                        foreach (var element in doc.RootElement.EnumerateArray())
                        {
                            if (element.TryGetProperty("topic", out JsonElement mainCharacter))
                            {
                                if (mainCharacter.GetString() == "Конструктор")
                                {
                                    
                                    string Topic = element.GetProperty("topic").GetString();
                                    string Name = element.GetProperty("name").GetString();
                                    int Price = element.GetProperty("price").GetInt32();
                                    int Details = element.GetProperty("countDetails").GetInt32();
                                    string Age = element.GetProperty("ageLimits").GetString();
                                    items.Add(new Constructor(Name, Topic, Price, Details, Age));
                                    listBoxObjects.Items.Add($"{Topic}: {Name}");
                                }
                                if (mainCharacter.GetString() == "Железная дорога")
                                {
                                    
                                    string Topic = element.GetProperty("topic").GetString();
                                    string Name = element.GetProperty("name").GetString();
                                    int Price = element.GetProperty("price").GetInt32();
                                    int Details = element.GetProperty("countDetails").GetInt32();
                                    string Age = element.GetProperty("ageLimits").GetString();
                                    items.Add(new RailwayToy(Name, Topic, Price, Details, Age));
                                    listBoxObjects.Items.Add($"{Topic}: {Name}");
                                }
                                if (mainCharacter.GetString() == "Кукла")
                                {
                                    
                                    string Topic = element.GetProperty("topic").GetString();
                                    string Name = element.GetProperty("name").GetString();
                                    int Price = element.GetProperty("price").GetInt32();
                                    int Details = element.GetProperty("countDetails").GetInt32();
                                    string Age = element.GetProperty("ageLimits").GetString();
                                    items.Add(new Doll(Name, Topic, Price, Details, Age));
                                    listBoxObjects.Items.Add($"{Topic}: {Name}");
                                }
                                if (mainCharacter.GetString() == "Настольная игра")
                                {
                                    
                                    string Topic = element.GetProperty("topic").GetString();
                                    string Name = element.GetProperty("name").GetString();
                                    int Price = element.GetProperty("price").GetInt32();
                                    int Details = element.GetProperty("countDetails").GetInt32();
                                    string Age = element.GetProperty("ageLimits").GetString();
                                    items.Add(new BoardGame(Name, Topic, Price, Details, Age));
                                    listBoxObjects.Items.Add($"{Topic}: {Name}");
                                }
                                if (mainCharacter.GetString() == "Медиафайл")
                                {
                                    string Topic = element.GetProperty("topic").GetString();
                                    string Name = element.GetProperty("name").GetString();
                                    string Format = element.GetProperty("Format").GetString();
                                    int Price = element.GetProperty("price").GetInt32();
                                    string Duration = element.GetProperty("Duration").GetString();
                                    items.Add(new MediaFile(Price, Topic, Name, Duration, Format));
                                    listBoxObjects.Items.Add($"{Topic}: {Name}");
                                }
                                if (mainCharacter.GetString() == "Видеоигра")
                                {
                                    string Topic = element.GetProperty("topic").GetString();
                                    string Name = element.GetProperty("name").GetString();
                                    string Developer = element.GetProperty("Developer").GetString();
                                    int Price = element.GetProperty("price").GetInt32();
                                    string Weight = element.GetProperty("Weight").GetString();
                                    items.Add(new VideoGame(Name, Topic, Price,Weight, Developer));
                                    listBoxObjects.Items.Add($"{Topic}: {Name}");
                                }
                                else{Console.WriteLine($"Ключ 'MainCharacter' найден, но его значение '{mainCharacter.GetString()}'. Мультик не добавлен.");}
                            }
                            else{Console.WriteLine("Ключ 'MainCharacter' не найден в текущем элементе.");}
                        }
                    }
                }
                catch (JsonException ex){Console.WriteLine($"Ошибка при десериализации JSON: {ex.Message}"); }
                MessageBox.Show("Данные успешно загружены.", "Успех", MessageBoxButtons.OK);
            }
        }
    }

}
