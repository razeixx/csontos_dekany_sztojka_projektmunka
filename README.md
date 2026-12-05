# Magyarország Lakosságnyilvántartó Rendszere

A **Magyarország Lakosságnyilvántartó Rendszere** egy C# nyelven készülő konzolos alkalmazás. Célja a lakosok adatainak nyilvántartása, kezelése, keresése és alapvető elemzése. A program a rendelkezésre álló forráskódok alapján személyek felvételét, listázását, módosítását, törlését, valamint név, azonosító és település szerinti keresést támogat.

> **Dokumentációs megjegyzés:** Ez a README a feltöltött forrásfájlok és a projektfájl alapján készült. Ahol a kód nem igazolja egy funkció teljes működését, ott ezt külön jelezzük.

## 1. A projekt neve

**Magyarország Lakosságnyilvántartó Rendszere**

## 2. A projekt célja

A projekt célja egy olyan konzolos nyilvántartó rendszer létrehozása, amelyben a lakosok adatai kezelhetők, és a lakóhelyük alapján kereshetők. A rendszer a lakosok személyes adatainak tárolása mellett lehetőséget biztosít az adatok módosítására, a lakosok törlésére, valamint bizonyos statisztikai számítások elvégzésére.

A hosszabb távú cél a lakosok lakóhely szerinti hierarchikus csoportosítása:

**Régió → Megye → Járás → Település → Lakos**

## 3. Fejlesztők

- **[Csontos Fanni - GitHub menedzser - repó létrehozása, branch stratégia kidolgozása és a README.md karbantartása.]**
- **[Sztojka Gergő - Rendszertervező - követelmény lista és kezdeti osztályterv megtervezése.]**
- **[Dékány Milán - Vezető fejlesztő - C# konzolos projekt alapvázának létrehozása VS-ban és Git-be feltöltés.]**

## 4. Használt technológiák

- **C#** – a programozási nyelv.
- **.NET Framework 4.7.2** – a projektfájlban megadott célkeretrendszer.
- **Visual Studio** – a projekt fejlesztéséhez és futtatásához használható fejlesztői környezet.
- **LINQ** – listák kereséséhez, szűréséhez és összesítéséhez.
- **TXT fájlok és `System.IO`** – az adatok beolvasásához és mentéséhez.
- **Git és GitHub** – a forráskód verziókezeléséhez és közös fejlesztéséhez.

## 5. A projekt követelményei

A rendszerrel szembeni főbb követelmények:

- Lakosok adatainak beolvasása és listázása.
- Új lakos felvétele.
- Meglévő lakos adatainak módosítása.
- Lakos törlése.
- Keresés egyedi azonosító alapján.
- Keresés név alapján.
- Keresés település alapján.
- Az átlagéletkor kiszámítása.
- Adatok mentése és betöltése TXT fájlból.
- Hibás adatok, hiányzó fájlok és fájlkezelési hibák jelzése.
- A lakosok lakóhely szerinti csoportosításának támogatása.

## 6. A program futtatása

### Szükséges környezet

- Windows operációs rendszer.
- Visual Studio, amely támogatja a .NET Framework 4.7.2 projektet.
- A .NET Framework 4.7.2 fejlesztői összetevői.

### Futtatás Visual Studio segítségével

1. A GitHub-tároló klónozása vagy a projekt letöltése ZIP-fájlként.
2. A megoldás (`.slnx`) vagy a projekt (`.csproj`) megnyitása Visual Studio-ban.
3. A szükséges adatfájlok elhelyezése a programban beállított útvonalon.
4. A projekt lefordítása a **Build / Build Solution** paranccsal.
5. A program indítása az **F5** vagy a **Ctrl + F5** billentyűkombinációval.

A pontos adatfájl-útvonalat és a menürendszer indítását a `Program.cs` határozza meg. Ennek a fájlnak a tartalma nem volt része a most átadott forrásfájloknak, ezért az indítás részleteit a teljes projekt alapján kell véglegesíteni.

## 7. Az adatmodell bemutatása

### `Szemely`

A `Szemely` osztály egy lakos adatait tárolja. A feltöltött kódban szereplő tulajdonságai:

- egyedi azonosító (`Azonosito`),
- vezetéknév és keresztnév,
- születési név,
- anya neve,
- születési hely és dátum,
- nem,
- telefonszám,
- járás
- megye
- régio
- halálozás dátuma,
- törölt állapot.

Az `El` tulajdonság a halálozás dátuma alapján jelzi, hogy a személy élőként szerepel-e a nyilvántartásban. Az `Eletkor()` metódus a születési dátum és – ha rendelkezésre áll – a halálozás dátuma alapján számítja ki az életkort.

### `SzemelyAzonosito`

A `SzemelyAzonosito` osztály külön objektumban kezeli az azonosítót. A konstruktor jelenlegi ellenőrzése szerint az azonosítónak 11 karakter hosszúságúnak kell lennie. Az osztály az azonosítók összehasonlításához az `Equals()` és a `GetHashCode()` metódust is felülírja.

### `Nem`

A `Nem` felsorolás két értéket tartalmaz: `Ferfi` és `No`.

### További területi osztályok

A projektfájl `Telepules`, `jaras`, `megye` és `regio` témájú forrásfájlokat is felsorol. A most átadott fájlok között a `jaras` osztály szerepelt, de jelenlegi tartalma üres. A település, megye és régió osztályok részletes megvalósítása nem volt elérhető a dokumentáció elkészítésekor.

## 8. A település–járás–megye–régió kapcsolat

A projekt tervezett lakóhelyi hierarchiája:

```text
Régió
 -- Megye
     -- Járás
         -- Település
             -- Lakos
```

A személyhez településkapcsolat rendelése a forráskódban megjelenik: a fájlkezelő egy településkereső függvényt is fogadhat, a keresési és listázási osztályok pedig a lakos `Lakhely` adatát használják.

A teljes hierarchia működése azonban a rendelkezésre álló fájlokból még nem igazolható. A `jaras` osztály jelenleg üres, a megyei, régiós és települési osztályok forráskódja pedig nem állt rendelkezésre. Ezeket a kapcsolatokat a teljes projektben kell ellenőrizni és befejezni.

## 9. A főbb algoritmusok leírása

- **Azonosító szerinti keresés:** a program a `FirstOrDefault()` segítségével megkeresi az adott azonosítóhoz tartozó, nem törölt lakost.
- **Név szerinti keresés:** a `Where()` segítségével kiválasztja azokat a lakosokat, akik teljes neve, vezetékneve vagy keresztneve megfelel a keresésnek. A keresés nem különbözteti meg a kis- és nagybetűket.
- **Település szerinti keresés:** a program a lakosok településnevét hasonlítja össze a megadott névvel.
- **Duplikáció ellenőrzése:** a fájl beolvasásakor `HashSet` segítségével ellenőrzi, hogy egy azonosító többször szerepel-e.
- **Életkor számítása:** a program figyelembe veszi, hogy az adott évben volt-e már a lakos születésnapja.
- **Átlag számítása:** a LINQ `Average()` metódusa számítja ki az aktív lakosok átlagéletkorát.
- **Logikai törlés:** a törlés nem távolítja el a személyt a listából, hanem a `Torolt` tulajdonságot `true` értékre állítja.

## 10. Keresési és szűrési lehetőségek

A feltöltött osztályok alapján az alábbi keresések érhetők el:

| Keresés | Működés |
|---|---|
| Azonosító szerint | Pontos azonosító-egyezést keres. |
| Név szerint | Részleges teljesnév-egyezést, illetve vezeték- vagy keresztnév-egyezést keres. |
| Település szerint | A település pontos nevére keres, kis- és nagybetűtől függetlenül. |

A keresések nem jelenítik meg a `Torolt == true` állapotú lakosokat.

## 11. Statisztikák

A most átadott kódból egy statisztikai funkció működése írható le részletesen:

- **Átlagéletkor:** az `AtlagEletkorSzamitas` osztály az aktív, nem törölt lakosok átlagéletkorát számítja ki, egy tizedesjegy pontossággal.

A projektfájl további statisztikai fájlokat is felsorol, például `Statisztikak.cs`, `RegiosLakosszamitas.cs` és `LegfiatalabbLegidosebbLakosok.cs`. Ezek tényleges működését a hozzájuk tartozó forráskódok alapján lehet majd pontosan dokumentálni.

## 12. Az adattárolás módja

A program TXT fájlokat használ, UTF-8 kódolással. A `FajlKezelo` alapértelmezett mezőelválasztója a pontosvessző (`;`).

A feltöltött fájlkezelő az alábbi mezősorrendet olvassa és menti:

```text
Azonosító;Vezetéknév;Keresztnév;Születési dátum;Nem;Település;Törölt
```

A születési dátum beolvasásakor az alábbi formátumokat fogadja el:

- `yyyy-MM-dd`
- `yyyy.MM.dd`
- `yyyy/MM/dd`

A fájlkezelés része a hiányzó fájl ellenőrzése, az üres vagy hibás sorok jelzése, az ismétlődő azonosítók kiszűrése, valamint az olvasási és írási hibák kezelése.

**Fontos korlátozás:** a `Szemely` osztály több adatot tartalmaz, mint amennyit a jelenlegi `FajlKezelo` beolvas és ment. A születési név, az anya neve, a születési hely, a telefonszám és a halálozás dátuma például nem szerepel a jelenlegi fájlformátumban.

## 13. GitHub munkafolyamat

A közös fejlesztéshez a Git és a GitHub használható. Javasolt munkafolyamat:

1. A projekt közös GitHub repositoryban történő tárolása.
2. Minden fejlesztő a saját feladatán vagy külön fejlesztői ágon dolgozik.
3. A módosítások mentése `commit` segítségével, érthető üzenettel.
4. A változtatások feltöltése a GitHubra (`push`).
5. A közös kód frissítése (`pull`).
6. A kész fejlesztések összevezetése (`merge` vagy pull request).
7. Összevezetés után a program újrafordítása és tesztelése.

## 14. Feladatmegosztás


| Fejlesztő | Feladat |
| Csontos Fanni - GitHub menedzser | 
[**1. mérföldkő:**GitHub repositoryt, C# projektet, branch-stratégiát,
**2. mérföldkő:**Regio osztályt, az osztályok közötti kapcsolatokat. 
**3. mérföldkő:**települések kezelését, alapvető adatellenőrzést. 
**4. mérföldkő:**életkor szerinti szűrést, legalább 4-féle rendezést. 
**5. mérföldkő:** települési lakosságszámítást, megyei lakosságszámítást, 
**6. mérföldkő:**adatok betöltését, adatok mentését,
**7. mérföldkő:**keresést, szűrést ,rendezést ,statisztikákat
**8. mérföldkő:**a végleges GitHub repositoryt, a projektbemutatót.] |

| Sztojka Gergő - Rendszertervező | 
[**1. mérföldkő:**követelménylistát, kezdeti osztálytervet, 
**2. mérföldkő:**Lakos osztályt, Telepules osztályt. 3. mérföldkő:lakos törlését, lakosok listázását, 
**4. mérföldkő:**megye szerinti szűrést, régió szerinti szűrést,
**5. mérföldkő:**régiós lakosságszámítást, átlagéletkor számítását, 
**6. mérföldkő:** TXT vagy más megfelelő formátumú adattárolást,
**7. mérföldkő:**fájlbetöltést, fájlmentést, üres adatállományt, hibás adatállományt
**8. mérföldkő:**a README.md fájlt, a tesztelési dokumentációt,] |

| Dékány Milán - Vezető fejlesztő] | 
[**1. mérföldkő:**projektleírást, feladatmegosztást, 
**2. mérföldkő:** Jaras osztályt, Megye osztályt. 
**3. mérföldkő:**települések kezelését, alapvető adatellenőrzést. 
**4. mérföldkő:** név szerinti keresést, azonosító szerinti keresést, település szerinti keresést, 
**5. mérföldkő:**legfiatalabb és legidősebb lakos meghatározását,legalább 10 statisztikát. 
**6. mérföldkő:**hibás fájl kezelését, hiányzó fájl kezelését. 
**7. mérföldkő:**új lakos felvételét, duplikált azonosítót, nem létező települést, hibás dátumot
**8. mérföldkő:**a végleges programot, a teljes dokumentációt,] |

## 15. Tesztelési eredmények


| Teszteset | Elvárt eredmény |
|---|---|
| Érvényes TXT fájl beolvasása | Az érvényes sorok lakosként bekerülnek a listába. |
| Hiányzó adatfájl | A program figyelmeztetést jelenít meg; beállítástól függően üres fájlt is létrehozhat. |
| Hibás születési dátum | A hibás sort a beolvasó kihagyja és jelzi. |
| Ismétlődő azonosító | A duplikált sort a beolvasó kihagyja és jelzi. |
| Keresés létező azonosítóval | A megfelelő, nem törölt lakost adja vissza. |
| Keresés nem létező névvel | A program jelzi, hogy nincs találat. |
| Lakos törlése | A lakos törölt állapotba kerül, és a listázás/keresés nem mutatja aktívként. |
| Átlagéletkor számítása | Az aktív lakosok életkorából átlag készül. |

## 16. Ismert korlátozások

- A program konzolos alkalmazás; grafikus felület nem szerepel a vizsgált forrásokban.
- Az adattárolás TXT fájlokon alapul, adatbázis nincs beállítva.
- A jelenlegi fájlformátum nem tárolja a `Szemely` összes tulajdonságát.
- A `jaras` osztály a feltöltött változatban üres.
- A település–járás–megye–régió teljes kapcsolatát a rendelkezésre álló források alapján nem lehet ellenőrizni.
- A `lakoss.cs` fájlban a `Lakhely` tulajdonság a feltöltött változatban a névtér közvetlen tartalmaként szerepel, nem a `Szemely` osztályban. Ezt a fordítás előtt a megfelelő osztályba kell áthelyezni.
- A fájlbeolvasás az azonosító objektum létrehozását is igényli; a jelenlegi `FajlKezelo` kódban az azonosító beállítása javításra szorulhat, ezért a beolvasást teljes tesztadatokkal ellenőrizni kell.
- A tesztelés tényleges eredményei még nincsenek dokumentálva.

## 17. Továbbfejlesztési lehetőségek

- A település, járás, megye és régió kapcsolatainak teljes megvalósítása.
- A fájlbeolvasás és az azonosító létrehozásának javítása.
- A `Szemely` összes fontos adatának mentése és visszaolvasása.
- További keresési és szűrési lehetőségek kialakítása.
- A statisztikák bővítése település, járás, megye és régió szerint.
- Rendezési lehetőségek hozzáadása.
- Automatizált tesztek készítése.
- TXT fájlok helyett adatbázis használata.
- Grafikus felhasználói felület fejlesztése.

---

**Projekt:** Magyarország Lakosságnyilvántartó Rendszere  
**Programozási nyelv:** C#  
**Célkeretrendszer:** .NET Framework 4.7.2  
**Adattárolás:** UTF-8 kódolású, pontosvesszővel elválasztott TXT fájl
