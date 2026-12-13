# TestingNotes

Tähän tiedostoon on koottu omia muistiinpanoja ja havaintoja xUnitista, yksikkötestauksesta ja testien kirjoittamisesta.

# Testauksen perusajatus

Metodit kannattaa testata erikseen silloin, kun ne sisältävät logiikkaa.

Esimerkkejä:

- käyttäjän syötteen validointi
- laskutoimitukset
- ehtolauseet
- silmukat
- olion tilan muuttaminen
- merkkijonojen rakentaminen
- interpolointi
- tietojen yhdistäminen

Vaikka metodi palauttaisi vain merkkijonon, se voi silti sisältää logiikkaa, joka kannattaa testata.

# Arrange – Act – Assert

Suurin osa testeistä noudattaa AAA-mallia:

# Arrange

Valmistellaan testissä tarvittavat oliot ja lähtötiedot.

# Act

Suoritetaan testattava metodi.

# Assert

Varmistetaan, että palautettu tulos vastaa odotettua lopputulosta.

# Assert-metodin valinta

# Assert.Equal

Käytetään yksittäisten arvojen tarkistamiseen.

Esimerkkejä:

- string
- int
- decimal
- bool

# Assert.Collection

Käytetään kokoelmien testaamiseen silloin, kun:

- alkioiden määrä on tärkeä
- alkioiden järjestys on tärkeä
- alkioiden arvot ovat tärkeitä

# Assert.Contains

Käytetään silloin, kun kokoelmasta halutaan tarkistaa tiettyjen arvojen olemassaolo ilman, että koko sisältöä tarkistetaan tarkassa järjestyksessä.

Esimerkiksi:

- silmukan tuottama tulos

# Tärkeä havainto

Pelkkä vihreä testi ei tarkoita, että testi testaa oikeaa asiaa.

Esimerkki:

Assert.True(true);
Assert.False(false);

Testi menee läpi, mutta ei tarkista metodin palauttamia arvoja.

Hyvän testin Assert-osion pitäisi käyttää metodin palauttamaa dataa.

# Escape-sequencet testeissä

Module 3:n testeissä käytetään tarkoituksella escape sequenceja odotetuissa arvoissa:

- `\n`
- `\t`
- `\"`
- `\\`
- `\u`

Näin testit varmistavat merkkijonojen muotoilun ja escape-merkkien toiminnan, eivätkä pelkästään lopullista konsoliin tulostuvaa tekstiä.

# Dependency Injection ja testaus

UI:n ja logiikan erottaminen helpottaa testaamista merkittävästi.

# Service-kerros

Voidaan testata suoraan ilman käyttöliittymää.

# UI-kerros

Vastaa ensisijaisesti esityksestä ja konsolitulostuksesta.

Käyttöliittymätestausta voidaan harjoitella myöhemmin toisessa oppimisprojektissa ennen sen soveltamista tähän projektiin.

## Omat tärkeimmät havainnot

Projektin aikana tehtyjä keskeisiä oivalluksia:

- Rajapinnat mahdollistavat toteutuksesta riippumattoman ohjelmoinnin.
- Kaikkea dataa ei kannata muuntaa merkkijonoksi.
- Logiikasta kannattaa palauttaa mahdollisimman aito tietotyyppi.
- Listoja kannattaa käyttää silloin, kun data luonnostaan muodostaa kokoelman.
- Esitys ja logiikka kannattaa erottaa toisistaan.
- Assert-metodi kannattaa valita palautettavan datan rakenteen perusteella.
- Kokoelmaa testattaessa Assert.Collection on usein luonteva valinta.
- Testissä pitää aina varmistaa, että Assert todella tarkistaa metodin palauttamaa dataa.