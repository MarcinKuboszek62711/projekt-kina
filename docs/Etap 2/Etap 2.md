# Wzorzec projektowy Strategy

## 1. Wybrany wzorzec

W projekcie zastosowany zostanie wzorzec projektowy Strategy.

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

Wzorzec Strategy pozwoli wydzielić każdą metodę płatności do osobnej klasy implementującej wspólny interfejs.

W systemie zostanie utworzony wspólny interfejs odpowiedzialny za realizację płatności, a następnie osobne strategie dla poszczególnych metod płatności:

- CardPaymentStrategy – płatność kartą,
- BlikPaymentStrategy – płatność BLIK,
- TransferPaymentStrategy – płatność przelewem.

Klasa odpowiedzialna za obsługę zakupu biletu będzie korzystać ze wspólnego interfejsu, dzięki czemu nie będzie musiała znać szczegółów implementacji konkretnej metody płatności.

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

Wzorzec Strategy zostanie zastosowany w module obsługi płatności podczas zakupu biletu.

Schemat działania będzie wyglądał następująco:

Zakup biletu → PaymentService → wybrana strategia płatności

W zależności od wybranej przez klienta metody system wykorzysta odpowiednią implementację strategii.
