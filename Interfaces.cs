using System.Dynamic;
using System.Runtime.CompilerServices;

public interface IPlayble
{
    int price{get;set;}
    string name{get;set;}
    void SetData();
    void className();
    string ToString();
    void unboxing();
    void play();
    void hide();
}

public interface IMedia
{
    string topic{get;set;}
    string name{get;set;}

    void play();
    void SetData();
    void className();
    string ToString();
    void LoadMedia(); // Метод для загрузки медиафайла
    void Pause(); // Метод для приостановки воспроизведения
    void Stop(); // Метод для остановки воспроизведения
}
