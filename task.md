# Task Briefing fuer AI-Agenten

## Ziel der Uebung
Diese Uebung fuehrt schrittweise von linearer, eng gekoppelter Prozesssimulation zu einer entkoppelten Architektur mit Delegates und Events.

## Rahmenbedingungen
- Sprache: C#
- Ausgabe: Konsole
- Stil: klare Trennung von Prozesslogik und UI/Ausgabe
- Arbeitsweise: pro Aufgabe nachvollziehbare Aenderungen, lauffaehiger Code

## Aufgabenuebersicht
- Aufgabe 1: Lineare Implementierung analysieren
- Aufgabe 2: Delegate einfuehren
- Aufgabe 3: Mehrere Subscriber an den Delegate anbinden
- Aufgabe 4: Auf Events mit EventArgs refaktorieren

## Aufgabe 1: Lineare Implementierung verstehen
### Ziel
Verstehen, welche Teile des vorhandenen Codes Fachlogik und welche reine Darstellung sind.

### Umzusetzen
- Die vier Analysefragen in der README beantworten:
1. Prozesslogik
2. Konsolenvisualisierung
3. schwer wiederverwendbare Teile fuer GUI/Web
4. notwendige Anpassungen fuer Logging
- Antworten direkt in die README eintragen.
- LiaScript-Badge-Link in der README auf den eigenen Fork/Branch anpassen.

### Abnahmekriterien
- Alle 4 Fragen sind konkret beantwortet.
- Antworten stehen an den vorgesehenen Stellen in der README.
- Badge-Link wurde angepasst.
- Es gibt einen PR-faehigen Branch.

### Optionale Schritte
- Keine expliziten optionalen Schritte in Aufgabe 1.

## Aufgabe 2: Delegate einfuehren
### Ziel
Die Prozesslogik meldet Fortschritt nur noch indirekt ueber einen Delegate.

### Umzusetzen
- Delegate mit Signatur einfuehren:
  - `public delegate void ProgressReporter(string stepName, int percent);`
- Prozesssimulation so umbauen, dass sie nicht direkt in die Konsole schreibt, sondern den Delegate aufruft.
- Ausgabe-/Visualisierungslogik in eine passende Methode auslagern, die an den Delegate gebunden wird.

### Abnahmekriterien
- Delegate mit passender Signatur existiert.
- Die Simulationsschleife ruft den Delegate auf.
- Direkte Fortschrittsausgabe in der Prozesslogik wurde entfernt.
- Programm ist weiterhin lauffaehig.

### Optionale Schritte
- Keine expliziten optionalen Schritte in Aufgabe 2.

## Aufgabe 3: Mehrere Subscriber anbinden
### Ziel
Ein Delegate ruft mehrere unabhaengige Reaktionen auf denselben Fortschrittsstand auf.

### Umzusetzen
- Mindestens zwei Subscriber an den Progress-Delegate anbinden:
  - Fortschrittsbalken zeichnen
  - Warnung bei 50%
- Optionaler dritter Subscriber:
  - Fortschritt protokollieren (Log-Ausgabe)

### Abnahmekriterien
- Delegate hat mehrere Subscriber (multicast).
- Fortschrittsbalken wird weiterhin korrekt aktualisiert.
- Bei 50% erscheint eine Warnung je Schritt.
- Anwendung bleibt stabil/lauffaehig.

### Optionale Schritte
- Zusaetzlicher Logging-Subscriber fuer Fortschrittsmeldungen.
- Konsolenlayout mit `Console.SetCursorPosition(left, top)` stabilisieren.
- Terminal vor Ausgabe mit `Console.Clear()` leeren.
- Progressbars oben halten, Textausgaben darunter platzieren.

## Aufgabe 4: Auf Events refaktorieren
### Ziel
Von Delegate-Verkabelung auf benannte Events wechseln und die Verantwortlichkeiten sauber trennen.

### Umzusetzen
- Klasse `ProcessRunner` erstellen.
- Events in `ProcessRunner` bereitstellen, z. B.:
  - `ProgressChanged`
  - `StepStarted`
  - `StepCompleted`
  - `ProcessCompleted`
- Passende EventArgs-Typen bereitstellen (z. B. `ProgressChangedEventArgs`, `ProcessStepEventArgs`).
- `ProcessRunner` darf keine direkte Konsolen-UI kennen.
- UI/Ausgabe als Subscriber auf Events abonnieren.

### Abnahmekriterien
- Events sind in `ProcessRunner` deklariert und werden im Ablauf korrekt ausgeloest.
- Event-Daten werden typisiert ueber EventArgs uebergeben.
- Prozesslogik und UI sind getrennt.
- Reaktionslogik (Progressbar, Warnung, Logging) ist ueber Event-Subscriptions angeschlossen.
- Anwendung ist lauffaehig und zeigt den erwarteten Ablauf.

### Optionale Schritte
- Event-basierte Zusatzsubscriber erweitern (z. B. detaillierteres Logging).
- Konsolenlayout aus Aufgabe 3 in die Event-Subscriber uebernehmen.

## Gesamt-Abnahmekriterien (ueber alle Aufgaben)
- Der Prozess wird weiterhin vollstaendig simuliert.
- Die Entkopplung verbessert sich schrittweise sichtbar:
  - linear -> delegate-basiert -> event-basiert.
- Neue Reaktionen koennen ohne Aenderung der Kernprozesslogik hinzugefuegt werden.
- Loesung ist buildbar und lauffaehig.

## Artefakte fuer Review
- Aktualisierte README mit Antworten und Erklaertexten.
- Code pro Aufgabe im jeweiligen Projektstand.
- Build-/Run-Nachweis (lokal).
- Branch + Pull Request.
