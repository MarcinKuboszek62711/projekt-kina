# Etap 3 - testy płatności i repertuaru

## Uruchomienie

Z katalogu głównego projektu wykonaj poniższą komendę. Projekt wymaga .NET 10 SDK. Przy pierwszym uruchomieniu .NET pobiera pakiety testowe z NuGet.

```sh
dotnet test Kino.slnx
```

Zestaw obejmuje 21 przypadków jednostkowych i jeden funkcjonalny. W każdym teście najpierw przygotowane są dane, potem wykonywana jest sprawdzana operacja, a na końcu wynik jest porównywany z oczekiwanym.

| Co sprawdzamy | Przykłady | Liczba przypadków |
| --- | --- | ---: |
| Płatności | Karta na granicy limitu i grosz ponad limit, BLIK przed potwierdzeniem i po nim, przelew zgodny z ceną oraz niedopłata i nadpłata. Osobne próby sprawdzają zero, ujemną kwotę i brak metody płatności. | 10 |
| Repertuar | Zapis seansu, pięć układów nakładających się terminów, seanse stykające się końcami, ten sam termin w dwóch salach i błędny czas trwania. | 11 |
| Utworzenie seansu przez pracownika | Zapis w wolnej sali, odmowa przy konflikcie, zmiana sali i sprawdzenie opublikowanego repertuaru. | 1 |

## TDD - kiedy sala jest wolna?

Seans od 18:00 do 19:00 zajmuje salę o 18:59. Następny pokaz może zacząć się dokładnie o 19:00. Dwa pokazy w różnych salach mogą zacząć się równocześnie.

| Krok | Co zmieniło się w kodzie | Wynik testów |
| --- | --- | --- |
| Red | Testy wywołują metodę dodawania seansu. Na tym etapie metoda zgłasza `NotImplementedException`. | 9 nieudanych, 12 zaliczonych |
| Green | Repertuar zapisuje seans tylko wtedy, gdy jego czas nie pokrywa się z innym pokazem w tej samej sali. | 21 zaliczonych |
| Refactor | Porównanie sal i godzin znalazło się w `Seans.KolidujeZ`. Repertuar odpowiada za zapis. | Te same 21 zaliczonych |

Kolejne zmiany można obejrzeć w historii gałęzi `etap-3`. Test funkcjonalny dołączył do zestawu po refaktoryzacji.

## Scenariusz funkcjonalny

Test odtwarza przypadek „Utworzenie seansu” i wariant A1 „Sala jest zajęta” z [opisu etapu 1](../Etap%201/Opis%20przypadk%C3%B3w). Uruchamia ten sam panel co aplikacja konsolowa, podaje mu polecenia pracownika i odczytuje odpowiedzi. Warunki wstępne scenariusza są przyjęte: pracownik jest uprawniony do dodawania seansów, a filmy i sale istnieją. Repertuar jest przechowywany w pamięci na czas sesji.

Aby powtórzyć test ręcznie, uruchom panel:

```sh
dotnet run --project Repertuar
```

Następnie wpisz:

```text
dodaj 1 1 2027-01-15 18:00
dodaj 2 1 2027-01-15 19:00
dodaj 2 2 2027-01-15 19:00
lista
koniec
```

„Ostatni tramwaj” trwa 90 minut, więc o 19:00 sala 1 jest jeszcze zajęta. Druga próba zostaje odrzucona. Po zmianie na salę 2 można zapisać „Za rzeką”. Lista na końcu zawiera dokładnie dwa seanse.

Sam test funkcjonalny można uruchomić poleceniem:

```sh
dotnet test Kino.slnx --filter TestCategory=Functional
```

## Dokumentacja publicznych klas i metod

[Opis API](API.md) powstaje z komentarzy XML w plikach C#. Aby odświeżyć go po zmianie komentarzy, uruchom z katalogu projektu:

```sh
dotnet build Kino.slnx
python3 narzedzia/dokumentacja.py
```
