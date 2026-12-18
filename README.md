# Projekt kina

## Etap 1 – opis systemu kina

[Wymagania, przypadki użycia i diagramy systemu](docs/Etap%201/)

## Etap 2 – płatność za bilet

[Opis wzorca Strategy](docs/Etap%202/Etap%202.md) · [Diagram klas (PNG)](docs/Etap%202/platnosci.png) · [Źródło diagramu (PlantUML)](docs/Etap%202/platnosci.puml)

Demo płatności kartą, BLIK-iem i przelewem uruchom z katalogu głównego projektu za pomocą .NET 10 SDK.

```sh
dotnet run --project Platnosci
```

## Etap 3 - testy i repertuar

```sh
dotnet test Kino.slnx
```

[Opis testów, cykl TDD i scenariusz do uruchomienia](docs/Etap%203/Etap%203.md) · [Dokumentacja API](docs/Etap%203/API.md)
