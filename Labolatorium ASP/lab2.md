# Lab 2 – Widoki Razor, formularze i walidacja

## Zadanie B1 – Sekcje w layoucie
* Użycie `@section Styles { ... }` w widoku wstrzykuje zdefiniowane style CSS dokładnie w miejsce `@await RenderSectionAsync("Styles", required: false)` wewnątrz sekcji `<head>` wygenerowanego dokumentu HTML.
* **Co się stanie, gdy widok zdefiniuje sekcję, której layout nie renderuje?**  
  Aplikacja zgłosi błąd środowiska uruchomieniowego (`InvalidOperationException: The following sections have been defined but have not been rendered by the page at '/Views/Shared/_Layout.cshtml'`). Każda zdefiniowana w widoku sekcja musi zostać wyrenderowana przez layout.

## Zadanie E1 – Opcjonalna suma kontrolna ISBN
* Sumę kontrolną pozostawiamy jako opcję (`RequireChecksum = false`), ponieważ dane z bazy `gravity.db` (importowane w kolejnych laboratoriach) zawierają historyczne lub błędne numery ISBN niespełniające algorytmu sumy kontrolnej. Wymuszenie jej na sztywno zablokowałoby możliwość edycji i zapisu zaimportowanych rekordów.

## Zadania do samodzielnego wykonania (pkt 2) – Gdzie wyświetlić komunikat z `IValidatableObject`?
* Błędy zwracane z metody `Validate()` bez przypisania do konkretnego pola (błędy na poziomie całego modelu) wyświetlamy za pomocą tag helpera `<div asp-validation-summary="ModelOnly" class="text-danger"></div>` umieszczonego na górze formularza.

---

## Sprawdzenie

1. **Wysłanie pustego formularza (walidacja kliencka):**  
   Po kliknięciu „Zapisz” przeglądarka nie wysyła żądania HTTP `POST` na serwer. Czerwone komunikaty błędów pojawiają się natychmiast dzięki bibliotekom `jquery.validate` oraz `jquery.validate.unobtrusive` (dołączonym przez `_ValidationScriptsPartial`).

2. **Wyłączenie JavaScript (walidacja serwerowa):**  
   Po wyłączeniu JS w DevTools (`F12` -> `Ctrl+Shift+P` -> *Disable JavaScript*) formularz zostaje wysłany żądaniem `POST`. Kontroler weryfikuje dane przez `!ModelState.IsValid` i ponownie zwraca widok formularza z komunikatami błędów wygenerowanymi po stronie serwera C#.

3. **Eksperyment z wzorcem PRG i klawiszem `F5`:**
    * **Z `RedirectToAction(nameof(Index))` (wzorzec Post-Redirect-Get):** Po dodaniu książki serwer zwraca kod `302 Found`, a przeglądarka wykonuje nowe żądanie `GET /Book`. Wciśnięcie `F5` odświeża wyłącznie bezpieczne żądanie `GET` – książka została dodana tylko **1 raz**.
    * **Z `return View("Index", BookStoreMemory.Books)`:** Przeglądarka pozostaje na wyniku żądania `POST`. Wciśnięcie `F5` wyświetla ostrzeżenie o ponownym przesłaniu formularza i po potwierdzeniu dodaje **zduplikowaną książkę** drugi raz.

4. **Rola atrybutów `data-val-*` w kodzie HTML:**  
   Tag helpery ASP.NET Core (`asp-for`) odczytują atrybuty walidacji z klasy `BookFormViewModel` (np. `[Required]`, `[StringLength]`, `[Range]`) i generują w kodzie HTML atrybuty `data-val="true"`, `data-val-required="..."`, `data-val-length-max="..."`. Biblioteka `jquery.validate.unobtrusive` parsuje te atrybuty i automatycznie egzekwuje reguły walidacji w przeglądarce bez konieczności pisania własnego kodu JavaScript.