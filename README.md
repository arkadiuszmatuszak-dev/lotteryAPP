# Aplikacja Losowania Numerów

Aplikacja webowa ASP.NET Core w C# do losowania liczb bez powtórzeń.

## Funkcjonalności

- **Ustawienie liczby maksymalnej**: Pole do wprowadzenia górnej granicy losowania (od 1 do podanej wartości)
- **Losowanie**: Przycisk do losowania kolejnych liczb bez powtórzeń
- **Wyświetlanie wyników**: Prezentacja ostatnio wylosowanej liczby w wyróżniony sposób
- **Historia losowań**: Lista wszystkich wylosowanych liczb z postępem procentowym
- **Reset**: Przycisk "Nowe losowanie" do zresetowania puli liczb
- **Automatyczne blokowanie**: Gdy pula się wyczerpie, aplikacja wyświetli komunikat i zablokuje dalsze losowanie

## Technologie

- ASP.NET Core 9.0
- C#
- Razor Pages
- Bootstrap 5
- HTML/CSS

## Uruchomienie

```bash
dotnet run --project LotteryApp.csproj
```

Aplikacja będzie dostępna pod adresem: http://localhost:5029

## Struktura projektu

```
LosowanieNumerow/
├── Models/
│   └── LotteryModel.cs        # Logika losowania
├── Pages/
│   ├── Index.cshtml           # Główny widok
│   └── Index.cshtml.cs        # Code-behind
├── wwwroot/
│   └── css/
│       └── site.css           # Style aplikacji
└── LotteryApp.csproj          # Plik projektu
```

## Algorytm losowania

1. Aplikacja utrzymuje HashSet wylosowanych liczb
2. Przy każdym losowaniu generuje losowy indeks z dostępnych liczb
3. Znajduje liczbę o tym indeksie wśród niewylosowanych wartości
4. Dodaje ją do zbioru wylosowanych
5. Blokuje dalsze losowanie gdy pula się wyczerpie

## Funkcje bezpieczeństwa

- Walidacja wprowadzanych danych (liczba maksymalna ≥ 1)
- Automatyczne blokowanie przycisku losowania po wyczerpaniu puli
- Komunikaty informacyjne o stanie aplikacji