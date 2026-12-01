# Płatność za bilet – wzorzec Strategy

## Dlaczego Strategy

Podczas zakupu biletu klient wybiera kartę, BLIK albo przelew. Każda metoda ma inne warunki potwierdzenia płatności, ale w każdym przypadku system potrzebuje tej samej informacji – czy bilet został opłacony.

Klasa `Platnosc` dostaje wybraną metodę w konstruktorze. Gdy wywołujemy `WykonajPlatnosc`, przekazuje kwotę do `Zaplac` przez wspólny interfejs `IMetodaPlatnosci`. Dzięki temu dodanie kolejnej metody wymaga napisania nowej strategii. Kod wykonujący płatność może dalej korzystać z tego samego interfejsu. Każdą strategię można też sprawdzić osobno.

![Diagram klas płatności](platnosci.png)

[Plik źródłowy diagramu UML](platnosci.puml)

## Demo w C#

Demo symuluje odpowiedź banku przy pojedynczym zakupie. Dane przykładowej transakcji są ustawione w `Program.cs`. Wszystkie strategie wymagają dodatniej kwoty.

- `PlatnoscKarta` sprawdza, czy cena biletu mieści się w limicie pojedynczej transakcji.
- `PlatnoscBlik` sprawdza, czy klient zatwierdził płatność w aplikacji.
- `PlatnoscPrzelewem` porównuje zaksięgowaną wpłatę z ceną biletu.

Z katalogu głównego repozytorium uruchom demo za pomocą .NET 10 SDK.

```sh
dotnet run --project Platnosci
```

W przykładzie bilet kosztuje 28,50 zł. Karta z limitem 50 zł przechodzi. Pierwsza próba BLIK pozostawia bilet nieopłacony, a po potwierdzeniu płatność się udaje. W ostatnim przykładzie przelew pokrywa dokładnie cenę biletu.
