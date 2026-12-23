using System.Runtime.CompilerServices;

public abstract class Toy:IPlayble
{
    //Поля базового класса.
    private protected string toyAgeLimits,toyName,toyTopic;
    private protected int toyCountDetails,toyPrice,toyComplexity,count=0;
    private protected static bool toyIsOpen = false;
    private protected const int CountToys = 10;

    //Конструктор по умлочанию.
    public Toy(){ 
        toyAgeLimits = "";
        toyName = "";
        toyTopic = "";
        toyCountDetails =0;
        toyPrice = 0;
        toyComplexity =0;
        toyIsOpen = false;
    }
    
    //Перегруженный конструктор с 6 параметрами.
    public Toy(string ageLimits, string Name, string Topic, int CountDetails, int Price, int Complexity){ 
        toyAgeLimits = ageLimits;
        toyName = Name;
        toyTopic = Topic; 
        toyCountDetails = CountDetails;
        toyPrice = Price;
        toyComplexity = Complexity;
        toyIsOpen = false;
    }

    //Перегруженный конструктор с 7 параметрами
    public Toy(string ageLimits, string Name, string Topic, int CountDetails, int Price, int Complexity,bool isopen): this( ageLimits,  Name,  Topic,  CountDetails,  Price,  Complexity){
        if (!isopen){
            isopen = true;
        }
    }

    //Свойства базового класса
    public virtual string ageLimits{get;set;}
    public virtual string topic{get;set;}
    public virtual string name{get;set;}
    public virtual int price{get;set;}
    public virtual int countDetails{get;set;}
    public virtual int complexity{get;set;}
    public virtual bool isopen{get;set;}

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


    //Методы базового класса
    public virtual void className(){}
    public virtual void play(){}
    public virtual void unboxing(){}
    public virtual void hide(){}
    public virtual void addDetails(){}

    static public void refund(){
      if(!toyIsOpen){
        Console.WriteLine("Вы модете сделать возврат!");
      }
      else{
        Console.WriteLine("отказано в возврате!");
      }
    }




    public override string ToString(){
        return @$"Возрастные ограничения: {toyAgeLimits}
Стоимость: {toyPrice}
Название: {toyName}
Категория: {toyTopic}
Кол-во деталей: {toyCountDetails}
Сложность: {toyComplexity}";

    }
}

//Класс для первой части
public class Constructor : Toy
{
    //Уникальное поле.
    protected private bool isOriginalLego = false; 
    //Конструктор по умолчанию.
    public Constructor():base(){}
    //Конструктор с параметрами.
    public Constructor(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity){}
    public Constructor(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity, bool isopen):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity, isopen){
        toyIsOpen = isopen;
        isOriginalLego = true;
    }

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
    public override int complexity{
        get{return toyComplexity;}
        set{toyComplexity = value;}
    }
    public override bool isopen{
        get{return toyIsOpen;}
        set{toyIsOpen = value;}
    }


    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Конструктор");
    }  
    public override void play(){
        if (toyIsOpen == true){Console.WriteLine($"Вы поиграли с игрушкой '{toyName}'");}
        else Console.WriteLine($"игрушка {toyName} закрыта, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (toyIsOpen == true){ Console.WriteLine($"Вы уже распаковали игрушку: '{toyName}'");}
        else{ toyIsOpen = true; Console.WriteLine($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (toyIsOpen == false){ Console.WriteLine($"Игрушка: '{toyName}' уже упакована");}
        else{ toyIsOpen = false; Console.WriteLine($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void LegitCheck(){
        if (toyIsOpen && isOriginalLego){Console.WriteLine($"Это оригинальный набор Lego: '{toyName}'");}
        else {Console.WriteLine($"Игрушка '{toyName}' не оригинальная");}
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
      return $"{base.ToString()}\nИгрушка Оригинальная: {isOriginalLego}";
    }

    public override int GetHashCode() {
      return HashCode.Combine(toyAgeLimits, toyName, toyTopic, toyPrice, toyCountDetails,toyComplexity,toyIsOpen);
    }

}


public class RailwayToy : Toy
{
    //Уникальное поле.
    protected private bool toyRadioСontrol = false; 
    //Конструктор по умолчанию.
    public RailwayToy():base(){}
    //Конструктор с параметрами.
    public RailwayToy(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity){}
    public RailwayToy(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity, bool isopen):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity, isopen){
        if(!toyIsOpen){
            toyIsOpen = isopen;
            toyRadioСontrol = true;
        }
    }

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
    public override int complexity{
        get{return toyComplexity;}
        set{toyComplexity = value;}
    }
    public override bool isopen{
        get{return toyIsOpen;}
        set{toyIsOpen = value;}
    }


    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Железная дорога");
    }  
    public override void play(){
        if (toyIsOpen == true){Console.WriteLine($"Вы поиграли с игрушкой '{toyName}'");}
        else Console.WriteLine($"игрушка {toyName} закрыта, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (toyIsOpen == true){ Console.WriteLine($"Вы уже распаковали: '{toyName}'");}
        else{ toyIsOpen = true; Console.WriteLine($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (toyIsOpen == false){ Console.WriteLine($"Игрушка: '{toyName}' уже упакована");}
        else{ toyIsOpen = false; Console.WriteLine($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void insertBatteries(){
        if (toyIsOpen && toyRadioСontrol){Console.WriteLine($"Вы вставили батарейки в: '{toyName}'");}
        else {Console.WriteLine($"в игрушке '{toyName}' не нужны батарейки или она закрыта");}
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
      return $"{base.ToString()}\nИгрушка на радиуправлении: {toyRadioСontrol}";
    }
}



    
public class Doll : Toy
{
    //Уникальное поле.
    protected private bool toyMovable = false; 


    //Конструктор по умолчанию.
    public Doll():base(){}
    //Конструктор с параметрами.
    public Doll(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity){}
    public Doll(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity, bool isopen):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity, isopen){
        if(!toyIsOpen){
            toyIsOpen = isopen;
            toyMovable = true;
        }
    }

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
    public override int complexity{
        get{return toyComplexity;}
        set{toyComplexity = value;}
    }
    public override bool isopen{
        get{return toyIsOpen;}
        set{toyIsOpen = value;}
    }


    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Кукла");
    }  
    public override void play(){
        if (toyIsOpen == true){Console.WriteLine($"Вы поиграли с игрушкой '{toyName}'");}
        else Console.WriteLine($"игрушка {toyName} закрыта, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (toyIsOpen == true){ Console.WriteLine($"Вы уже распаковали: '{toyName}'");}
        else{ toyIsOpen = true; Console.WriteLine($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (toyIsOpen == false){ Console.WriteLine($"Игрушка: '{toyName}' уже упакована");}
        else{ toyIsOpen = false; Console.WriteLine($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void MoveIt(){
        if (toyIsOpen && toyMovable){Console.WriteLine($"Вы пошевелили ногами и руками: '{toyName}'");}
        else {Console.WriteLine($"у игрушки '{toyName}' нет подвижных частей.");}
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
      return $"{base.ToString()}\nИгрушка подвжиная: {toyMovable}";
    }

}


public class BoardGame: Toy
{
    //Уникальное поле.
    protected private bool dice = false; 

    //Конструктор по умолчанию.
    public BoardGame():base(){}
    //Конструктор с параметрами.
    public BoardGame(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity){}
    public BoardGame(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity, bool isopen):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity, isopen){if(!toyIsOpen){
            toyIsOpen = isopen;
            dice = true;
        }
    }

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
    public override int complexity{
        get{return toyComplexity;}
        set{toyComplexity = value;}
    }
    public override bool isopen{
        get{return toyIsOpen;}
        set{toyIsOpen = value;}
    }


    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Настольная игра");
    }  
    public override void play(){
        if (toyIsOpen == true){Console.WriteLine($"Вы поиграли с друзьями в: '{toyName}'");}
        else Console.WriteLine($"Игра {toyName} упакована, вам необходимо ее распаковать, чтобы поиграть");
    }   
    public override void unboxing(){
        if (toyIsOpen == true){ Console.WriteLine($"Вы уже распаковали: '{toyName}'");}
        else{ toyIsOpen = true; Console.WriteLine($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (toyIsOpen == false){ Console.WriteLine($"Игрушка: '{toyName}' уже упакована");}
        else{ toyIsOpen = false; Console.WriteLine($"Вы упаковали: '{toyName}'");}
    }

    public override void addDetails(){
        Console.WriteLine($"Текущее кол-во деталей '{toyCountDetails}'");
    }
    
    //Уникальный метод класса
    public void throwDice (){
        if (toyIsOpen && dice){Console.WriteLine($"Вы бросили кубик, вам выпало число 20");}
        else {Console.WriteLine($"У игры нет кубика");}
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
      return $"{base.ToString()}\nУ игры есть кубик: {dice}";
    }

}


public class VideoGame: Toy
{
    //Уникальное поле.
    protected private bool playstationOnly = false; 

    //Конструктор по умолчанию.
    public VideoGame():base(){}
    //Конструктор с параметрами.
    public VideoGame(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity){}
    public VideoGame(string ageLimits,string Name, string Topic, int CountDetails, int Price, int Complexity, bool isopen):base(ageLimits, Name,Topic,  CountDetails, Price,Complexity, isopen){if(!toyIsOpen){
            toyIsOpen = isopen;
            playstationOnly = true;
        }
    }

    //Свойства класса.
    public bool PlaystationOnly{
        get{return playstationOnly;}
        set{playstationOnly = value;}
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
    public override int complexity{
        get{return toyComplexity;}
        set{toyComplexity = value;}
    }
    public override bool isopen{
        get{return toyIsOpen;}
        set{toyIsOpen = value;}
    }


    //Методы класса
    public override void className(){
        Console.WriteLine("Имя класса - Компьютерная игра");
    }  
    public override void play(){
        if (toyIsOpen == true){Console.WriteLine($"Вы поиграли в игру: '{toyName}'");}
        else Console.WriteLine($"Игра {toyName} упакована, откройте ее и вставьте диск.");
    }   
    public override void unboxing(){
        if (toyIsOpen == true){ Console.WriteLine($"Вы уже распаковали: '{toyName}'");}
        else{ toyIsOpen = true; Console.WriteLine($"Вы распаковали: '{toyName}'");}
    }

    public override void hide(){
        if (toyIsOpen == false){ Console.WriteLine($"Игра: '{toyName}' уже упакована");}
        else{ toyIsOpen = false; Console.WriteLine($"Вы упаковали: '{toyName}'");}
    }

    
    //Уникальный метод класса
    public void PcAway (){
        if (toyIsOpen && playstationOnly){Console.WriteLine($"Игра доступна только на playstation, вы не можете поиграть в нее на PC.");}
        else {Console.WriteLine($"Игра доступна на всех платформах.");}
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
    public override string ToString(){
      return $"{base.ToString()}\nЭксклюзивна: {playstationOnly}";
    }


}
