## Proč jsme zvolili návrhový vzor Adapter
Pro integraci nové analytické knihovny do stávajícího systému logování byl zvolen návrhový vzor Adapter. Tento vzor řeší problém nekompatibility mezi očekávaným rozhraním aplikace a rozhraním externí služby.

Hlavní důvody pro toto řešení:

**Nekompatibilita rozhraní:** Naše aplikace je závislá na jednoduchém rozhraní ILogger (metoda Log), zatímco nová knihovna ModernAnalyticsLibrary vyžaduje komplexnější volání (TrackEvent s parametrem závažnosti). Adapter tato dvě rozhraní přemosťuje.

**Zachování čistoty kódu (Open/Closed Principle):** Nemuseli jsme přepisovat kód aplikace ("klienta"), který loguje zprávy, ani upravovat cizí knihovnu ModernAnalyticsLibrary. Změny jsou izolovány uvnitř třídy AnalyticsAdapter.

**Transformace dat:** Adapter nám umožnil definovat výchozí chování pro parametry, které původní rozhraní nemělo. V tomto případě automaticky doplňuje hodnotu severity: 1 pro všechna běžná logování, čímž splňuje požadavky nové knihovny.
