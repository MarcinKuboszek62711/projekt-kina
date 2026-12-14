# Dokumentacja API

## Kino.Platnosci.IMetodaPlatnosci

Wspólny sposób sprawdzenia, czy wybrana metoda przyjmuje płatność za bilet.

### `Zaplac(Decimal kwota)`

Sprawdza płatność według zasad wybranej metody.

- `kwota` - Cena biletu w złotych.

Wynik: true dla zaakceptowanej płatności, false dla odrzuconej.

## Kino.Platnosci.Platnosc

Przekazuje cenę biletu do metody płatności wybranej przy zakupie.

### `Platnosc(IMetodaPlatnosci metoda)`

Przypisuje metodę do tej płatności.

- `metoda` - Strategia wybrana przez klienta.

`ArgumentNullException` - Nie podano metody płatności.

### `WykonajPlatnosc(Decimal kwota)`

Zleca sprawdzenie kwoty wybranej strategii.

- `kwota` - Cena biletu w złotych.

Wynik: Wynik zwrócony przez wybraną metodę płatności.

## Kino.Platnosci.PlatnoscBlik

Symuluje odpowiedź aplikacji bankowej na płatność BLIK.

### `PlatnoscBlik(Boolean potwierdzonoWAplikacji)`

Zapisuje stan potwierdzenia dla jednej próby płatności.

- `potwierdzonoWAplikacji` - Czy klient zatwierdził płatność w aplikacji bankowej.

### `Zaplac(Decimal kwota)`

Sprawdza, czy bilet można uznać za opłacony.

- `kwota` - Cena biletu w złotych.

Wynik: true, jeśli kwota jest dodatnia i klient zatwierdził płatność.

## Kino.Platnosci.PlatnoscKarta

Symuluje sprawdzenie limitu pojedynczej transakcji kartą.

### `PlatnoscKarta(Decimal limitTransakcji)`

Ustawia limit transakcji używany w przykładzie.

- `limitTransakcji` - Maksymalna kwota pojedynczej transakcji w złotych.

### `Zaplac(Decimal kwota)`

Sprawdza, czy bilet można uznać za opłacony.

- `kwota` - Cena biletu w złotych.

Wynik: true, jeśli kwota jest dodatnia i mieści się w limicie, włącznie z jego górną granicą.

## Kino.Platnosci.PlatnoscPrzelewem

Porównuje cenę biletu z kwotą zaksięgowaną na koncie.

### `PlatnoscPrzelewem(Decimal zaksiegowanaKwota)`

Przyjmuje kwotę wpłaty przypisanej do zakupu.

- `zaksiegowanaKwota` - Wartość zaksięgowanego przelewu w złotych.

### `Zaplac(Decimal kwota)`

Sprawdza, czy bilet można uznać za opłacony.

- `kwota` - Cena biletu w złotych.

Wynik: true, jeśli dodatnia cena biletu jest dokładnie równa wpłacie.

## Kino.Repertuar.PanelPracownika

Przyjmuje polecenia pracownika i pokazuje repertuar bieżącej sesji.

### `Uruchom(TextReader wejscie, TextWriter wyjscie)`

Otwiera pusty repertuar. Polecenie „dodaj” zapisuje seans, „lista” pokazuje zapisane seanse, a „koniec” zamyka sesję.

- `wejscie` - Źródło poleceń, po jednym w wierszu.
- `wyjscie` - Miejsce zapisu potwierdzeń, błędów i listy seansów.

## Kino.Repertuar.RepertuarKina

Przechowuje seanse w pamięci na czas jednej sesji.

### `Seanse`

Kopia listy seansów w kolejności ich dodania.

### `SprobujDodac(Seans seans)`

Dodaje seans, jeśli jego termin jest wolny w wybranej sali.

- `seans` - Pokaz, który pracownik chce dopisać do repertuaru.

Wynik: true po zapisaniu seansu. W razie konfliktu zwraca false i zachowuje dotychczasową listę.

`ArgumentNullException` - Nie podano seansu.

## Kino.Repertuar.Seans

Jeden pokaz filmu w określonej sali i terminie.

### `Film`

Tytuł wybranego filmu.

### `Sala`

Numer sali kinowej.

### `Poczatek`

Początek seansu według czasu lokalnego kina.

### `Koniec`

Chwila zwolnienia sali. Następny seans może się wtedy rozpocząć.

### `Seans(String film, Int32 sala, DateTime poczatek, Int32 czasTrwaniaMin)`

Wyznacza przedział zajętości sali na podstawie czasu trwania filmu.

- `film` - Niepusty tytuł filmu.
- `sala` - Numer sali, liczony od 1.
- `poczatek` - Data i godzina rozpoczęcia w kinie.
- `czasTrwaniaMin` - Czas trwania filmu w pełnych minutach.

`ArgumentException` - Brak tytułu filmu.

`ArgumentOutOfRangeException` - Numer sali lub czas trwania nie jest dodatni albo koniec seansu wypada poza zakresem dat.
