DI-mallin virtaussuunta:
UI -> Service -> Interface

1. Rajapinta
   Rajapinta kuvaa logiikan, ei UI:ta.

2. Service
   Service toteuttaa rajapinnan:
   - tekee laskennan
   - muodostaa tulostettavan tekstin
   - ei tulosta
   - ei lue syötettä
   - ei kutsu UI:ta

3. UI
   UI:
   - tulostaa
   - kutsuu Serviceä
   - ei tee logiikkaa
   - ei toteuta logiikkarajapintaa

4. Program.cs
   DI-säiliö:
   - rekisteröi rajapinnan ja toteutuksen
   - injektoi Service -> UI

Miksi tämä on oikea tapa?
Koska se noudattaa Microsoftin virallista DI-mallia:
“Injection of the service into the constructor of the class where it's used.”
“The worker service doesn't use the concrete type, only the interface.”
“The DI container creates the instance.”
