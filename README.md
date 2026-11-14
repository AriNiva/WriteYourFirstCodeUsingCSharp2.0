DI-mallin virtaussuunta:
UI -> Service -> Interface (vai UI -> Interface -> Service?)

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
“Service doesn't use the concrete type, only the interface.”
“The DI container creates the instance.”

PROJEKTIN RAKENTAMINEN

Aloita rajapinnasta (Interface) Tämä on se sopimus jonka varaan muu koodi rakentuu. Miksi ensin?

Rajapinta määrittää mitä toimintoja järjestelmä tarvitsee.
Se pakottaa sinut miettimään mitä haluat tehdä ennen kuin mietit miten se tehdään.
Yksikkötestit on helpompi kirjoittaa, kun rajapinta on olemassa.

Tee palveluluokka (Service) Tämä on sovelluksen "aivot". Miksi toisena?

Service käyttää rajapintaa, mutta ei tiedä toteutuksesta mitään.
Voit kirjoittaa sen täysin ilman konsolia, tiedostoa, tai mitään muuta.
Yksikkötestit voidaan kirjoittaa heti, koska Service riippuu vain rajapinnasta.

Tee rajapinnan toteutus. Tämä on se konkreettinen tapa, jolla viesti tulostetaan. Miksi vasta kolmantena?

Toteutus ei vaikuta Service-luokan logiikkaan.
Voit vaihtaa toteutuksen myöhemmin ilman, että mikään muu hajoaa.

Tee Program.cs (Main) Tämä on sovelluksen "kokoonpanopaikka". Miksi viimeisenä? Kun kaikki palaset ovat valmiit, Main vain yhdistää ne.

Entä yksikkötestit-missä kohtaa ne tehdään?

Paras hetki on vaiheessa 2, kun Service-luokka on valmis mutta toteutusta ei vielä ole. Miksi?

Service riippuu vain rajapinnasta - voit antaa testissä mockin.
Testit eivät tarvitse konsolia.
Testit varmistavat, että Service kutsuu rajapintaa oikein.
Tämä on juuri se syy, miksi dependency injection on niin hyödyllinen.

TESTAAMISESTA:

Testaa metodit erikseen, kun ne sisältävät logiikkaa:

Käyttäjän syöte. Jos metodi tekee jotain riippuen käyttäjän syötteestä:

validointi
virheenkäsittely
haarautuminen
eri polut eri syötteillä -> Testaa metodi erikseen.
Laskutoimitukset Jos metodi laskee:

summia
keskiarvoja
prosentteja
tuloksia
pisteitä -> testaa metodi erikseen.
Ehdot ja haarautuminen Jos metodi sisältää:

if
else
switch
useita polkuja -> Testaa jokainen polku erikseen.
Silmukat Jos metodi sisältää:

for
foreach
while
do while -> Testaa silmukan käyttäytyminen erikseen.
Tilaa muuttava logiikka Jos metodi:

muuttaa olion tilaa
lisää listaan
poistaa listasta
päivittää arvoja -> Testaa metodi erikseen.
Muuttujien käyttö ja merkkijonojen rakentaminen Jos metodi:

käyttää muuttujia
rakentaa merkkijonon useista osista
tekee konkatenointia
tekee interpolointia
yhdistää arvoja tulostusta varten -> Testaa metodi erikseen.
Muuttujien käyttö on logiikkaa joka voi mennä rikki. Siksi ne täytyy testata. Vaikka metodi vain tulostaa, se päättää mitä tulostetaan.

TULOSTUKSEN MUOTOILU

UI:n puolelle tehty muotoilu on arkkitehtuurisesti parempi ratkaisu. Vastuut pysyvät selkeinä.

Palvelu (Service)

sisältää logiikan
laskee
tekee päätöksiä

UI (User Interface)

vastaa esityksestä
muotoilee tulosteen
lisää otsikot
lisää tyhjät rivit
lisää erottimet
Kun muotoilu on UI:ssa, palvelu pysyy puhtaana logiikkaluokkana. Tämä on juuri se malli, jota käytetään oikeissa DI-pohjaisissa sovelluksissa. Myös testattavuuden kannalta paras ratkaisu. Testit pysyvät vakaampina.
