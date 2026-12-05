# Talenoter – eksamensspørgsmål 1

## Tidsplan

- 0:00–5:00: Slides 1–6 – hele den metodiske kæde.
- 5:00–10:00: Slides 7–11 – besvarelse af spørgsmål 1.
- 10:00–15:00: Slide 12, VS Code-demonstration og slide 15 som afslutning.
- Slides 13–14 er backup, hvis live-demonstrationen eller GitHub ikke kan vises.

## Slides 1–6 – projektets metodiske arbejde

### Slide 1 – WebGoat.NET

Projektets hovedspørgsmål er, hvordan sandsynligheden for misbrug kan reduceres inden for tre uger. Jeg følger én konkret case gennem hele metoden: misbrugstilfælde #3, hvor en angriber får adgang til en fremmed brugerkonto.

### Slide 2 – Eksamenens tre dele

Først viser jeg den samlede metode. Derefter besvarer jeg spørgsmål 1 om identifikation, analyse og prioritering. Til sidst demonstrerer jeg kode og verifikation i VS Code.

### Slide 3 – Metodekæden

Vi begyndte med systemets forretningsmål og udledte sikkerhedsmål som misbrugstilfælde. Risikovurderingen prioriterede arbejdet, og trusselsmodelleringen omsatte den valgte forretningsrisiko til tekniske trusler og sikkerhedskrav. Kravene dannede grundlag for implementering og verifikation.

### Slide 4 – Systemmål og sikkerhedsmål

Vi identificerede fire centrale brugstilfælde og deres aktiver. CIA blev brugt som brainstormstøtte til at undersøge, hvordan fortrolighed, integritet og tilgængelighed kunne kompromitteres. Det gav fire tilknyttede misbrugstilfælde.

### Slide 5 – Risikovurdering og valg

Risiko blev vurderet som konsekvens gange sandsynlighed. #4 fik den højeste score på 25, mens #3 fik 20. Vi valgte #3, fordi login er forretningskritisk og ikke blot kan slås fra, og fordi casen kunne følges sammenhængende til en konkret implementering. De øvrige cases er resterende risici og ikke formelt accepterede risici.

### Slide 6 – Fra trussel til forbedring

For loginflowet modellerede vi klient, backend, Identity/database og tillidsgrænser. STRIDE pegede især på spoofing, manipulerede inputs, manglende logging og mulig informationslækage. Herfra udledte vi krav om server-side validering, objektinvarians, sikker afvisning og kontrolleret fejlhåndtering.

## Slides 7–11 – besvarelse af spørgsmål 1

### Slide 7 – Kort svar

Sikkerhedsproblemer identificeres med udgangspunkt i systemets værdi og aktiver, analyseres gennem misbrugstilfælde, risiko og tekniske trusler og prioriteres ud fra både risikoscore og den konkrete forretningskontekst.

### Slide 8 – Identifikation

Brugstilfælde gør det tydeligt, hvad der skal beskyttes. Misbrugstilfælde beskriver, hvad der ikke må ske. CIA giver struktur, men metoden afhænger af deltagernes domæneviden og er ikke udtømmende. Derfor dokumenterede vi antagelser og manglende viden.

### Slide 9 – Analyse

Konsekvensen blev vurderet ud fra økonomi, brugerpåvirkning, data, drift, jura og omdømme. Sandsynligheden blev vurderet ud fra frekvens, sværhedsgrad og attraktivitet. Tallene er kvalificerede skøn, ikke objektive sandheder, men de gør beslutningsgrundlaget synligt.

### Slide 10 – Prioritering

Den højeste score er et vigtigt signal, men ikke den eneste beslutningsfaktor. Vi inddrog også forretningskritikalitet, projektets rammer, gennemførlighed og forventet sikkerhedseffekt. Fravalget af #4 i projektet betyder ikke, at en risikoejer har accepteret risikoen.

### Slide 11 – Refleksion og svar

Metodens styrke er sporbarheden fra forretning til kontrol. Begrænsningen er, at både brainstorm, risikoværdier, STRIDE og automatiserede værktøjer kan overse forhold. Metoden fjerner ikke risiko automatisk; den gør valg, antagelser og resterende risici eksplicitte og mulige at revurdere.

## Slides 12–15 – demonstration og verifikation

### Slide 12 – skift til VS Code

Forklar først problemet og valget. Vis derefter filerne i denne rækkefølge:

1. `WebGoat.NET/WebGoat.NET/ViewModels/LoginViewModel.cs`
2. `WebGoat.NET/WebGoat.NET/ViewModels/RegisterViewModel.cs`
3. `WebGoat.NET/WebGoat.NET/Domain/Primitives/Username.cs`
4. `WebGoat.NET/WebGoat.NET/Domain/Primitives/NewPassword.cs`
5. `WebGoat.NET/WebGoat.NET/Controllers/AccountController.cs`
6. `WebGoat.NET/WebGoat.NET.Tests/UnitTests.cs`
7. `.github/workflows/dotnet.yml`

WebGoat.NET må kun køres lokalt og isoleret.

### Live-demo – cirka fire minutter

Vis Data Annotations og forklar, at strukturelt ugyldigt input afvises før authentication. Vis derefter konstruktøren i `Username`, hvor ugyldige tilstande ikke kan repræsenteres. I `AccountController` vises, at domæneprimitivet oprettes før kaldet til ASP.NET Identity, og at `ArgumentException` omsættes til en kontrolleret `ModelState`-fejl.

Vis én positiv og én negativ test i `UnitTests.cs`. Kør eller fremvis resultatet fra `dotnet test`: 10 tests består. Vis til sidst workflowet med unit tests, NuGet-scanning og CodeQL på de seks ændrede filer.

### Slides 13–14 – backup og overgang til kode

Slide 13 viser implementeringen før og efter. Slide 14 viser, hvordan validering og domæneprimitiver flytter kontrollen frem i loginflowet, før ASP.NET Identity kaldes. Brug dem som visuel forklaring før VS Code eller som backup, hvis live-demonstrationen ikke kan gennemføres.

### Slide 15 – konklusion

Unit tests dokumenterer de regler, vi har kodet, men ikke alle sikkerhedsegenskaber. NuGet Audit finder kendte sårbarheder i tredjepartspakker, mens CodeQL analyserer egen kildekode. Ingen af værktøjerne beviser, at systemet er sikkert. Samlet har vi reduceret sandsynligheden for misbrug i loginflowet, men kontoovertagelse og de øvrige misbrugstilfælde udgør fortsat resterende risiko.

## Praktisk backup før eksamen

- Hav præsentationen både som `.pptx`, `.odp` og `.pdf`.
- Hav et tidligere testresultat eller skærmbillede fra GitHub Actions tilgængeligt.
- Åbn de syv VS Code-filer på forhånd i den rigtige rækkefølge.
- Kør ikke WebGoat.NET offentligt eller via en interneteksponeret adresse.
