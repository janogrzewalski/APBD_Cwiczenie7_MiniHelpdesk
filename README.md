# APBD_Cwiczenie7_MiniHelpdesk

Mini Helpdesk to prosta aplikacja ASP.NET Core MVC do obsługi zgłoszeń.  
Aplikacja pozwala wyświetlać listę zgłoszeń, dodawać nowe zgłoszenia z pierwszym komentarzem, wyświetlać szczegóły zgłoszenia oraz zamykać zgłoszenia.

## Jak uruchomić aplikację

W katalogu projektu należy wykonać:

```bash
dotnet restore
dotnet ef database update
dotnet run
```
Aplikacja uruchamia się domyślnie pod adresem podanym w konsoli.
Lista zgłoszeń znajduje się pod adresem: /Tickets

## Jak uruchomić testy

W katalogu rozwiązania należy wykonać: 
```bash
dotnet test
```

## Jakiej bazy danych użyto

W projekcie użyto SQLite przez EF Core.
Connection string znajduje się w pliku appsettings.json: "DefaultConnection": "Data Source=helpdesk.db"

## Gdzie jest middleware

Własny middleware znajduje się w pliku: Middleware/RequestTimingMiddleware.cs
Middleware loguje metodę HTTP, ścieżkę oraz czas wykonania żądania. Rejestracja middleware znajduje się w Program.cs:
```c#
app.UseMiddleware<RequestTimingMiddleware>();
```

## Gdzie jest Transakcja
Transakcja znajduje się w serwisie: Services/TicketService.cs
Metoda:
```c# 
CreateTicketWithFirstCommentAsync
```
tworzy zgłoszenie i pierwszy komentarz w jednej transakcji. Jeżeli zapis komentarza się nie powiedzie, zapis zgłoszenia zostanie cofnięty.

## Gdzie są testy
Testy znajdują się w projekcie: MiniHelpdesk.Tests
Najważniejszy plik: TicketServiceTests.cs
Testy sprawdzają między innymi: utworzenie poprawnego zgłoszenia, błąd przy pustym tytule, zmianę statusu zgłoszenia na Closed.

# Pytania

## Dlaczego kolejność middleware w Program.cs ma znaczenie?

Kolejność middleware ma znaczenie, ponieważ każde żądanie przechodzi przez middleware w takiej kolejności, w jakiej zostały dodane w Program.cs. Jeżeli middleware zostanie dodany w złym miejscu, może nie wykonać się w odpowiednim momencie albo może nie mieć dostępu do potrzebnych informacji.

## Czym różni się app.Use od app.Run?

app.Use dodaje middleware, który może wykonać swoją logikę i przekazać żądanie dalej do następnego middleware.
app.Run kończy potok obsługi żądania i nie przekazuje go dalej.

## Dlaczego kontroler nie powinien zawierać całej logiki aplikacji?

Kontroler powinien odpowiadać głównie za obsługę żądań HTTP i wybór odpowiedzi. Jeżeli cała logika znajduje się w kontrolerze, kod staje się trudny do testowania, rozwijania i utrzymania. Dlatego logika biznesowa została przeniesiona do warstwy Service, a zapis i odczyt danych do Repository.

## Co daje test jednostkowy warstwy Service?

Test jednostkowy warstwy Service pozwala sprawdzić logikę aplikacji bez uruchamiania całej aplikacji i bez używania prawdziwej bazy danych. Dzięki temu można szybko sprawdzić, czy na przykład puste dane powodują błąd albo czy zamknięcie zgłoszenia zmienia status.

## Co powinno się stać, jeśli zapis zgłoszenia się uda, ale zapis komentarza zakończy się błędem?

W takiej sytuacji transakcja powinna zostać wycofana. W bazie nie powinno zostać ani zgłoszenie, ani komentarz. Dzięki temu dane nie będą zapisane częściowo.