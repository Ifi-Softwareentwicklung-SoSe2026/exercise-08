<!--

author:   Volker Göhler, Simon Hörtzsch
email:    volker.goehler@informatik.tu-freiberg.de
version:  0.0.1
language: de
narrator: Deutsch Female

edit: true
date: 2026-07-08

link:   https://raw.githubusercontent.com/vgoehler/LiaScript_CSS_Provider/refs/heads/main/dist/university.css

tags: [Sommersemester2026, Softwareentwicklung, Übung08]

-->

[![LiaScript Course](https://raw.githubusercontent.com/LiaScript/LiaScript/master/badges/course.svg)](https://liascript.github.io/course/?https://raw.githubusercontent.com/Ifi-Softwareentwicklung-SoSe2026/exercise_08/refs/heads/main/README.md)

# Aufgabe 08

Softwareentwicklung SoSe2026
============================

## Kontext

In dieser Übung refaktorierst du eine kleine Konsolenanwendung, die einen laufenden Prozess simuliert.
Die aktuelle Implementierung ist bewusst linear aufgebaut: Prozesslogik, Konsolenausgabe, Warnlogik und Abschlussmeldung sind stark miteinander vermischt.

Ziel ist es, das Design schrittweise mit Delegates und anschließend mit Events zu verbessern.

Die Simulation nutzt Fortschrittsbalken, damit der Ablauf im Terminal sichtbar wird.

Lernziele
====================

Nach der Bearbeitung solltest du:

- erklären können, warum eng gekoppelter linearer Code schwer erweiterbar ist,
- einen Delegate definieren und verwenden können,
- Methoden an Delegates oder Events abonnieren können,
- Events aus einer Klasse auslösen können,
- Prozesslogik von UI- bzw. Ausgabelogik trennen können.

## Aufgaben

Alle Aufgabenschritte werden auch durch Issues in GitHub ausgegeben.

### Startpunkt

Öffne das Projekt in `src/ProcessSimulator` und betrachte `Program.cs`.

Führe das Programm aus:

```bash
cd src/ProcessSimulator
dotnet run
```

Du solltest mehrere simulierte Prozessschritte mit Fortschrittsbalken sehen.

### Aufgabe 1: Lineare Implementierung verstehen

Beantworte vor den Codeänderungen kurz:

1. Welche Teile des Codes gehören zur Prozesslogik?

```text
Hier Antwort einfügen
```

2. Welche Teile gehören zur Konsolenvisualisierung?

```text
Hier Antwort einfügen
```


3. Welche Teile wären in einer GUI- oder Webanwendung schwer wiederverwendbar?

```text
Hier Antwort einfügen
```


4. Was müsstest du ändern, wenn du Logging hinzufügen willst?

```text
Hier Antwort einfügen
```


Schreibe dies hier direkt in die `README.md` Datei.

- Ändere auch den Link zum LiaScript Badge am Anfang der Datei.
- Nutze einen Branch und Pull Request.

### Aufgabe 2: Delegate einführen

Erstelle einen Delegate, mit dem Fortschritt gemeldet werden kann.

Vorgeschlagene Signatur:

```csharp
public delegate void ProgressReporter(string stepName, int percent);
```

Ändere die Prozesssimulation so, dass der Fortschritt nicht mehr direkt ausgegeben wird.
Stattdessen soll bei jeder Fortschrittsänderung der Delegate aufgerufen werden.

## Aufgabe 3: Mehrere Subscriber anbinden

Verwende den Delegate, um mehr als eine Methode aufzurufen:

- eine Methode zeichnet den Fortschrittsbalken,
- eine weitere gibt bei 50 % eine Warnung aus,
- optional kann eine Methode Fortschrittsmeldungen protokollieren.

## Aufgabe 4: Auf Events refaktorieren

Erstelle eine Klasse `ProcessRunner` mit Events wie z. B.:

```csharp
public event EventHandler<ProgressChangedEventArgs>? ProgressChanged;
public event EventHandler<ProcessStepEventArgs>? StepStarted;
public event EventHandler<ProcessStepEventArgs>? StepCompleted;
public event EventHandler? ProcessCompleted;
```

`ProcessRunner` soll nichts über die Konsolen-UI wissen.

## Aufgabe 5: System erweitern

Füge mindestens zwei neue Event-Subscriber hinzu, zum Beispiel:

- Logger,
- Sound-/Beep-Benachrichtigung,
- Statistiksammler,
- Warnsystem für lang laufende Schritte,
- zweite Fortschrittsvisualisierung.

## Erwartetes Ergebnis

Am Ende soll weiterhin derselbe Prozess simuliert werden, aber mit sauber getrennten Verantwortlichkeiten:

- `ProcessRunner` steuert den simulierten Prozess,
- Event-Argumentklassen beschreiben, was passiert ist,
- UI-/Ausgabeklassen reagieren auf Events,
- neues Verhalten lässt sich ohne Änderung der Prozesslogik ergänzen.

## Reflexionsfragen

1. Warum sind Events in diesem Beispiel besser als direkte Methodenaufrufe?
2. Was ist der Unterschied zwischen Delegate und Event?
3. Warum sollte der Prozess-Runner nicht direkt auf die Konsole schreiben?
4. Wo sind ereignisbasierte Entwürfe in der Softwareentwicklung noch nützlich?

