using System.Runtime.CompilerServices;

public abstract class Toy:IPlayble
{
    //Поля базового класса.
    private protected string toyAgeLimits,toyName,toyTopic;
    private protected int toyCountDetails,toyPrice,count=0;
    private protected const int CountToys = 10;
    private protected bool isOpen = false;

    //Конструктор по умлочанию.
    public Toy(){ 
        toyAgeLimits = "";
        toyName = "";
        toyTopic = "";
        toyCountDetails =0;
        toyPrice = 0;
    }
    
    //Перегруженный конструктор с 6 параметрами.
    public Toy(string Name, string Topic, int Price, int CountDetails, string AgeLimits){ 
        toyAgeLimits = AgeLimits;
        toyName = Name;
        toyTopic = Topic; 
        toyCountDetails = CountDetails;
        toyPrice = Price;
    }


    //Свойства базового класса
    public virtual string ageLimits{get;set;}
    public virtual string topic{get;set;}
    public virtual string name{get;set;}
    public virtual int price{get;set;}
    public virtual int countDetails{get;set;}
    public virtual bool IsOpen{ get;}


    public virtual void SetData(){
        Console.Write("Введите название игрушки: ");
        toyName = Console.ReadLine(); 
        name = toyName;

        Console.Write("Введите категорию игрушки: ");
        toyTopic = Console.ReadLine(); 
        topic = toyTopic;

        Console.Write("Введите цену игрушки: ");
        while(!int.TryParse(Console.ReadLine(), out toyPrice)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");} price = toyPrice;

        Console.Write("Введите количество деталей в игрушки: ");
        while(!int.TryParse(Console.ReadLine(), out toyCountDetails)){Console.WriteLine("Ошибка! Пожалуйста, введите целое число.");} countDetails = toyCountDetails;

        Console.Write("Введите возрастные ограничения: ");
        toyAgeLimits = Console.ReadLine(); 
        ageLimits = toyAgeLimits;

        
    }

    public virtual void getData(){}
    public virtual void className(){}
    public virtual void play(){}
    public virtual void unboxing(){}
    public virtual void hide(){}
    public virtual void addDetails(){}

    public override string ToString(){
        return @$"Возрастные ограничения: {toyAgeLimits}
Стоимость: {toyPrice}
Название: {toyName}
Категория: {toyTopic}
Кол-во деталей: {toyCountDetails}";

    }


    
}

//Класс для первой части
public class Constructor : Toy
{
    //Уникальное поле.
    protected private bool isOriginalLego = true; 
    //Конструктор по умолчанию.
    public Constructor():base(){}
    //Конструктор с параметрами.
    public Constructor(string Name, string Topic, int Price, int CountDetails, string AgeLimits):base( Name,  Topic,  Price,  CountDetails,  AgeLimits){}
   

    //Свойства класса.
    public bool original{
        get{return isOriginalLego;}
        set{isOriginalLego = value;}
    }
    public override string ageLimits{
        get{return toyAgeLimits;}
        set{toyAgeLimits = value;}
    }
    public override string name{
        get{return toyName;}
        set{toyName = value;}
    }
    public override string topic{
        get{return toyTopic;}
        set{toyTopic = value;}
    }
    public override int price{
        get{return toyPrice;}
        set{toyPrice = value;}
    }
    public override int countDetails{
        get{return toyCountDetails;}
        set{toyCountDetails = value;}
    }
    public override bool IsOpen => base.IsOpen;




    //Методы класса
    public override void className(){
        MessageBox.Show("Имя класса - Конструктор");
    }  
    public override void play(){
        if (isOpen == true){MessageBox.Show($"Вы поиграли с игрушкой '{toyName}'");}
        else MessageBox.Show($"игрушка {toyName} закрыта, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (isOpen == true){ MessageBox.Show($"Вы уже распаковали игрушку: '{toyName}'");}
        else{ isOpen = true; MessageBox.Show($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (isOpen == false){ MessageBox.Show($"Игрушка: '{toyName}' уже упакована");}
        else{ isOpen = false; MessageBox.Show($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        MessageBox.Show($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void LegitCheck(){
        if (isOpen && isOriginalLego){MessageBox.Show($"Это оригинальный набор Lego: '{toyName}'");}
        else {MessageBox.Show($"Игрушка '{toyName}' не оригинальная");}
    }


    public override void SetData(){
        int variant;
        base.SetData();
        Console.WriteLine("Данная игрушка оригинальное Lego?: 1-да, 2-нет");
        while((!int.TryParse(Console.ReadLine(), out variant)) ||  (variant < 1 || variant > 2 )){Console.WriteLine("Ошибка! Ведите 1 или 2");}
        switch (variant){
            case 1: isOriginalLego = true;break;
            case 2: isOriginalLego = false;break;
        }

    }

    public static bool operator ==(Constructor left, Constructor right) {
        if (ReferenceEquals(left, right)) return true;
        if (ReferenceEquals(left, null) || ReferenceEquals(right, null)) return false;
        
        return left.toyName == right.toyName &&
               left.toyPrice == right.toyPrice &&
               left.isOriginalLego == right.isOriginalLego;
    }

    // Перегрузка оператора !=
    public static bool operator !=(Constructor left, Constructor right) {
        return !(left == right);
    }

    public static Constructor operator +(Constructor toy, int val){
      toy.toyPrice += val;
      return toy;
    }



    // Переопределение метода Equals
    public override bool Equals(object obj) {
        if (obj is Constructor other) {
            return this == other;
        }
        return false;
    }

    public override string ToString(){
      return $"{base.ToString()}\r\nИгрушка Оригинальная: {isOriginalLego}";
    }

    public override int GetHashCode() {
      return HashCode.Combine(toyAgeLimits, toyName, toyTopic, toyPrice, toyCountDetails);
    }

}


public class RailwayToy : Toy
{
    //Уникальное поле.
    protected private bool toyRadioСontrol = true; 
    //Конструктор по умолчанию.
    public RailwayToy():base(){}
    //Конструктор с параметрами.
    public RailwayToy(string Name, string Topic, int Price, int CountDetails, string AgeLimits):base( Name,  Topic,  Price,  CountDetails,  AgeLimits){}
   

    //Свойства класса.
    public bool radioСontrol{
        get{return toyRadioСontrol;}
        set{toyRadioСontrol = value;}
    }
    public override string ageLimits{
        get{return toyAgeLimits;}
        set{toyAgeLimits = value;}
    }
    public override string name{
        get{return toyName;}
        set{toyName = value;}
    }
    public override string topic{
        get{return toyTopic;}
        set{toyTopic = value;}
    }
    public override int price{
        get{return toyPrice;}
        set{toyPrice = value;}
    }
    public override int countDetails{
        get{return toyCountDetails;}
        set{toyCountDetails = value;}
    }
    public override bool IsOpen => base.IsOpen;



    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Железная дорога");
    }  
    public override void play(){
        if (isOpen == true){MessageBox.Show($"Вы поиграли с игрушкой '{toyName}'");}
        else MessageBox.Show($"игрушка {toyName} закрыта, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (isOpen == true){ MessageBox.Show($"Вы уже распаковали: '{toyName}'");}
        else{ isOpen = true; MessageBox.Show($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (isOpen == false){ MessageBox.Show($"Игрушка: '{toyName}' уже упакована");}
        else{ isOpen = false; MessageBox.Show($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void insertBatteries(){
        if (isOpen && toyRadioСontrol){MessageBox.Show($"Вы вставили батарейки в: '{toyName}'");}
        else {MessageBox.Show($"в игрушке '{toyName}' не нужны батарейки или она закрыта");}
    }


    public override void SetData(){
        int variant;
        base.SetData();
        Console.WriteLine("Данная игрушка на радио-уапрвлении?: 1-да, 2-нет");
        while((!int.TryParse(Console.ReadLine(), out variant)) ||  (variant < 1 || variant > 2 )){Console.WriteLine("Ошибка! Ведите 1 или 2");}
        switch (variant){
            case 1: toyRadioСontrol = true;break;
            case 2: toyRadioСontrol = false;break;
        }

    }

    public override string ToString(){
      return $"{base.ToString()}\r\nИгрушка на радиуправлении: {toyRadioСontrol}";
    }
}



    
public class Doll : Toy
{
    //Уникальное поле.
    protected private bool toyMovable = false; 


    //Конструктор по умолчанию.
    public Doll():base(){}
    //Конструктор с параметрами.
    public Doll(string Name, string Topic, int Price, int CountDetails, string AgeLimits):base( Name,  Topic,  Price,  CountDetails,  AgeLimits){}
   
    //Свойства класса.
    public bool movable{
        get{return toyMovable;}
        set{toyMovable = value;}
    }
    public override string ageLimits{
        get{return toyAgeLimits;}
        set{toyAgeLimits = value;}
    }
    public override string name{
        get{return toyName;}
        set{toyName = value;}
    }
    public override string topic{
        get{return toyTopic;}
        set{toyTopic = value;}
    }
    public override int price{
        get{return toyPrice;}
        set{toyPrice = value;}
    }
    public override int countDetails{
        get{return toyCountDetails;}
        set{toyCountDetails = value;}
    }
    public override bool IsOpen => base.IsOpen;
   


    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Кукла");
    }  
    public override void play(){
        if (isOpen == true){MessageBox.Show($"Вы поиграли с игрушкой '{toyName}'");}
        else MessageBox.Show($"игрушка {toyName} закрыта, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (isOpen == true){ MessageBox.Show($"Вы уже распаковали: '{toyName}'");}
        else{ isOpen = true; MessageBox.Show($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (isOpen == false){ MessageBox.Show($"Игрушка: '{toyName}' уже упакована");}
        else{ isOpen = false; MessageBox.Show($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void MoveIt(){
        if (isOpen && toyMovable){MessageBox.Show($"Вы пошевелили ногами и руками: '{toyName}'");}
        else {MessageBox.Show($"у игрушки '{toyName}' нет подвижных частей.");}
    }


    public override void SetData(){
        int variant;
        base.SetData();
        Console.WriteLine("Данная игрушка подвижная?: 1-да, 2-нет");
        while((!int.TryParse(Console.ReadLine(), out variant)) ||  (variant < 1 || variant > 2 )){Console.WriteLine("Ошибка! Ведите 1 или 2");}
        switch (variant){
            case 1: toyMovable = true;break;
            case 2: toyMovable = false;break;
        }

    }

    public override string ToString(){
      return $"{base.ToString()}\r\nИгрушка подвжиная: {toyMovable}";
    }

}


public class BoardGame: Toy
{
    //Уникальное поле.
    protected private bool dice = false; 

    //Конструктор по умолчанию.
    public BoardGame():base(){}
    //Конструктор с параметрами.
    public BoardGame(string Name, string Topic, int Price, int CountDetails, string AgeLimits):base( Name,  Topic,  Price,  CountDetails,  AgeLimits){}
    

    //Свойства класса.
    public bool Dice{
        get{return dice;}
        set{dice = value;}
    }
    public override string ageLimits{
        get{return toyAgeLimits;}
        set{toyAgeLimits = value;}
    }
    public override string name{
        get{return toyName;}
        set{toyName = value;}
    }
    public override string topic{
        get{return toyTopic;}
        set{toyTopic = value;}
    }
    public override int price{
        get{return toyPrice;}
        set{toyPrice = value;}
    }
    public override int countDetails{
        get{return toyCountDetails;}
        set{toyCountDetails = value;}
    }
    public override bool IsOpen => base.IsOpen;
    


    //Методы класса
    public override void className(){
        MessageBox.Show("Имя класса - Настольная игра");
    }  
    public override void play(){
        if (isOpen == true){MessageBox.Show($"Вы поиграли с друзьями в: '{toyName}'");}
        else MessageBox.Show($"Игра {toyName} упакована, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (isOpen == true){ MessageBox.Show($"Вы уже распаковали: '{toyName}'");}
        else{ isOpen = true; MessageBox.Show($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (isOpen == false){ MessageBox.Show($"Игрушка: '{toyName}' уже упакована");}
        else{ isOpen = false; MessageBox.Show($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void throwDice (){
        if (isOpen && dice){MessageBox.Show($"Вы бросили кубик, вам выпало число 20");}
        else {MessageBox.Show($"У игры нет кубика");}
    }

    public override void SetData(){
        int variant;
        base.SetData();
        Console.WriteLine("Есть кубик?: 1-да, 2-нет");
        while((!int.TryParse(Console.ReadLine(), out variant)) ||  (variant < 1 || variant > 2 )){Console.WriteLine("Ошибка! Ведите 1 или 2");}
        switch (variant){
            case 1: dice = true;break;
            case 2: dice = false;break;
        }

    }
    public override string ToString(){
      return $"{base.ToString()}\r\nУ игры есть кубик: {dice}";
    }

}

public class VideoGame: Toy, IMedia
{
    //Уникальное поле.
    protected private bool playstationOnly = false; 
    protected private string weight,developer;

    //Конструктор по умолчанию.
    public VideoGame(){}
    //Конструктор с параметрами.
    public VideoGame(string Name, string Topic, int Price, string Weight, string Developer){
        toyName = Name;
        toyTopic = Topic; 
        weight = Weight;
        toyPrice = Price;
        developer = Developer;
    }
    

    //Свойства класса.
    public bool PlaystationOnly{
        get{return playstationOnly;}
        set{playstationOnly = value;}
    }
    public override string name{
        get{return toyName;}
        set{toyName = value;}
    }
    public override string topic{
        get{return toyTopic;}
        set{toyTopic = value;}
    }
    public override int price{
        get{return toyPrice;}
        set{toyPrice = value;}
    }
    public string Weight{
        get{return weight;}
        set{weight = value;}
    }
    public string Developer{
        get{return developer;}
        set{developer = value;}
    }
    public override bool IsOpen => base.IsOpen;
   

    //Методы класса
    public override void className(){
        MessageBox.Show("Имя класса - Компьютерная игра");
    }  
    public override void play(){
        if (isOpen == true){MessageBox.Show($"Вы поиграли в игру: '{toyName}'");}
        else MessageBox.Show($"Игра {toyName} упакована, откройте ее и вставьте диск.");
    }   
    public override void unboxing(){
        if (isOpen == true){ MessageBox.Show($"Вы уже распаковали: '{toyName}'");}
        else{ isOpen = true; MessageBox.Show($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (isOpen == false){ MessageBox.Show($"Игра: '{toyName}' уже упакована");}
        else{ isOpen = false; MessageBox.Show($"Вы упаковали: '{toyName}'");}
    }

    
    //Уникальный метод класса
    public void PcAway (){
        if (isOpen && playstationOnly){MessageBox.Show($"Игра доступна только на playstation, вы не можете поиграть в нее на PC.");}
        else {MessageBox.Show($"Игра доступна на всех платформах.");}
    }

    public override void SetData(){
        int variant;
        base.SetData();
        Console.WriteLine("Игра эксклюзивна для playstation?: 1-да, 2-нет");
        while((!int.TryParse(Console.ReadLine(), out variant)) ||  (variant < 1 || variant > 2 )){Console.WriteLine("Ошибка! Ведите 1 или 2");}
        switch (variant){
            case 1: playstationOnly = true;break;
            case 2: playstationOnly = false;break;
        }

    }

    public void LoadMedia(){
        MessageBox.Show($"Производится загрузка игры");
    }

    public void Pause(){
        MessageBox.Show($"Игра поставлена на паузу");
    }
    public void Stop(){
        MessageBox.Show($"Вы завершили игру");
    }

    public override string ToString(){
      return @$"Название: {toyName}
Категория: {toyTopic}
Цена: {toyPrice}
вес: {weight}
Разработчик: {developer}
Эксклюзивна: {playstationOnly}";
    }


}





public class MediaFile : IMedia
{
    public int price { get; set; }
    public string name { get; set; }
    public string Duration { get; set; }
    public string Format { get; set; }
    public virtual string topic{get;set;}


    public MediaFile(){
        price = 0;
        name = "";
        topic = "";
        Duration = "";
        Format = "";

    }

    public MediaFile(int Price, string Topic,string Name, string duration, string format){ 
        price = Price;
        topic = Topic;
        name = Name;
        Duration = duration; 
        Format = format;
    }

    public void SetData()
    {
        // Пример установки данных
        Console.WriteLine("Введите название медиафайла:");
        name = Console.ReadLine();
        Console.WriteLine("Введите цену медиафайла:");
        price = int.Parse(Console.ReadLine());
        Console.WriteLine("Введите длительность медиафайла (чч:мм:сс):");
        Duration = Console.ReadLine();
        Console.WriteLine("Введите формат медиафайла:");
        Format = Console.ReadLine();
    }

    public void className()
    {
        MessageBox.Show("Имя класса - Медиафайл.");
    }

   public override string ToString(){
        return @$"Название: {name}
Категория: {topic}
Стоимость: {price}
Длительность: {Duration}
Формат: {Format}";

    }

    public void unboxing()
    {
        MessageBox.Show("Разблокировка медиафайла...");
    }

    public void play()
    {
       MessageBox.Show($"Воспроизведение '{name}'...");
    }

    public void hide()
    {
       MessageBox.Show($"Скрытие '{name}'...");
    }

    public void LoadMedia()
    {
        MessageBox.Show($"Загрузка медиафайла '{name}'...");
    }

    public void Pause()
    {
        MessageBox.Show($"Приостановка воспроизведения '{name}'...");
    }

    public void Stop()
    {
        MessageBox.Show($"Закрытие '{name}'...");
    }
}



