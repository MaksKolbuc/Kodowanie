/*
Drukarka wybrana do wydruku

Napisz program obsługujący wydruk na wybranej drukarce.
- Utwórz klasę Printer z automatyczną właściwością Name oraz prywatnym polem przechowującym liczbę arkuszy. Udostępnij właściwość PaperCount z odczytem i zapisem.
Próba ustawienia ujemnej liczby arkuszy ma pozostawić poprzednią wartość.

- Dodaj narzędzie otrzymujący nazwę drukarki i początkową liczbę arkuszy. Przyjmij poprawne argumenty konstruktora.

- Dodaj metodę Print(int pageCount). Jeśli liczba stron jest dodatnia i papieru wystarcza, metoda zmniejsza zapas i zwraca true. W przeciwnym razie zwraca false
bez zmiany zapasu. Jedna strona zużywa jeden arkusz.

- Utwórz drukarkę z 10 arkuszami. Do zmiennej selectedPrinter przypisz referencję do tej drukarki. Do osobnej zmiennej typu int skopiuj jej początkową liczbę
arkuszy.

- Wczytaj liczbę stron za pomocą Console.ReadLine i int.TryParse. Jeśli konwersja się powiedzie, spróbuj wykonać wydruk przez selectedPrinter i wyświetl
wynik operacji. Przy błędnym tekście wyświetl komunikat.

- Wyświetl liczbę arkuszy przez obie zmienne wskazujące drukarkę oraz wcześniej zapisaną liczbę typu int. Wyjaśnij otrzymane wyniki.

*/
using PrinterTask;

int startPaperAmount;
int paperAmount = 0;

Printer printerObject1 = new Printer("DzikaDrukarka67", 10);
startPaperAmount = printerObject1.PaperCount;

Printer selectedPrinter = printerObject1;

Console.WriteLine("Podaj ilość papieru do wydrukowania: ");

if (int.TryParse(Console.ReadLine(), out paperAmount))
{
    if (selectedPrinter.Print(paperAmount))
    {
        Console.WriteLine("Udało sie (:");
    }
    else
    {
        Console.WriteLine("Nie udało się ):");
    }
}
else
{
    Console.WriteLine("MASZ BŁĄD!!! Co ty wpisujesz Chłopie/Babo?");
}

Console.WriteLine(printerObject1.PaperCount); //Wynik pierwszej zmiennej typu referencyjnego
Console.WriteLine(selectedPrinter.PaperCount); //Wynik drugiej zmiennej typu referencyjnego
//Powyższe dwie właściwości dają taki wynik a nie inny bo jest metoda print która odejmuje ilośc papieru
//Obydwie właściwości dają ten sam wynik ponieważ wskazują na ten sam obiekt (przechowują adres, są wskaźnikiem)
Console.WriteLine(startPaperAmount); //StartPaperAmount przechowuje wartośc początkową przypisaną na początku
