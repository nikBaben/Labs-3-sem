using System.Dynamic;
using System.Runtime.CompilerServices;

interface IPlayble
{
    int price{get;set;}
    string name{get;set;}
    void SetData();
    void className();
    string ToString();
    void play();
    void hide();
}