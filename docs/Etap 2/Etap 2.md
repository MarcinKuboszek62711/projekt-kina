# Wzorzec projektowy Strategy

## 1. Wybrany wzorzec

W projekcie zastosowano wzorzec projektowy Strategy.

Wzorzec Strategy pozwala zdefiniować rodzinę algorytmów lub sposobów realizacji określonej operacji, umieścić je w osobnych klasach oraz umożliwić ich wymienne stosowanie.

## 2. Problem w systemie kina

W systemie obsługi kina klient może kupić bilet i dokonać płatności za pomocą różnych metod płatności.

Przykładowe metody płatności to:

- karta płatnicza,
- BLIK,
- przelew.

Każda z tych metod może wymagać innego sposobu realizacji płatności. Problemem byłoby umieszczenie obsługi wszystkich metod w jednej klasie, np. za pomocą wielu instrukcji if lub switch.

Takie rozwiązanie powodowałoby, że dodanie kolejnej metody płatności wymagałoby modyfikowania istniejącego kodu.

## 3. Zastosowanie wzorca Strategy

Wzorzec Strategy pozwala wydzielić każdą metodę płatności do osobnej klasy implementującej wspólny interfejs.

W demonstratorze C# każda metoda płatności implementuje interfejs `IMetodaPlatnosci` z metodą `bool Zaplac(decimal kwota)`. W przykładzie każda strategia symuluje jeden warunek potwierdzenia zakupu.

- `PlatnoscKarta` porównuje kwotę z limitem pojedynczej transakcji.
- `PlatnoscBlik` sprawdza potwierdzenie w aplikacji.
- `PlatnoscPrzelewem` porównuje kwotę zakupu z zaksięgowaną wpłatą.

Klasa `Platnosc` dostaje wybraną metodę w konstruktorze. Jej metoda `WykonajPlatnosc` przekazuje kwotę do `Zaplac` i zwraca wynik.

## 4. Dlaczego wybrano ten wzorzec

Wzorzec Strategy został wybrany, ponieważ:

- umożliwia obsługę różnych metod płatności w jednolity sposób,
- oddziela logikę poszczególnych metod płatności,
- ogranicza liczbę instrukcji warunkowych w głównej logice zakupu biletu,
- ułatwia dodawanie kolejnych metod płatności,
- pozwala testować poszczególne strategie niezależnie,
- dobrze pasuje do dalszego wykorzystania testów jednostkowych w etapie 3.

Zastosowanie wzorca zwiększa również czytelność i możliwość rozbudowy kodu odpowiedzialnego za obsługę płatności.

## 5. Zakres zastosowania w projekcie

Wzorzec dotyczy kroku płatności podczas zakupu biletu. Demo w C# pozwala sprawdzić ten krok niezależnie od planowanego backendu w Spring Boot.

Wywołanie w demonstratorze:

`Program.cs` → `Platnosc.WykonajPlatnosc(kwota)` → `IMetodaPlatnosci.Zaplac(kwota)`

Dla biletu za 28,50 zł płatność BLIK bez potwierdzenia zwraca `false`, a po potwierdzeniu zwraca `true`. Wyniki wyświetla `Program.cs`.
