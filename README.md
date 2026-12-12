# Labyrinth für Android

Ein Schiebelabyrinth auf einem dreidimensionalen Spieltisch: Wege verschieben, Schätze erreichen und gegen die KI spielen. Zu Beginn stehen **Klassik** und **Junior** zur Auswahl. Die App funktioniert offline, ohne Konto und ohne Werbung.

**Dieses Spiel basiert auf „Das verrückte Labyrinth“ von Ravensburger, entwickelt von Max J. Kobbert.** Es ist eine unabhängige Umsetzung und kein offizielles Ravensburger-Produkt. Als Referenz dienen die klassischen und Junior-Regeln sowie die [offizielle Ravensburger-App](https://play.google.com/store/apps/details?id=com.ravensburger.labyrinth).

[Android-App herunterladen](https://github.com/DenkFrequenz/Labyrinth/releases/latest) · [Fehler melden](https://github.com/DenkFrequenz/Labyrinth/issues) · [Quellen und Lizenzen](THIRD_PARTY_NOTICES.md)

![Labyrinth auf Android](docs/images/game.png)

## Spielen

- Ein menschlicher Spieler gegen ein bis drei lokale KI-Gegner; Leicht, Mittel und Schwer.
- Klassik: 7 × 7 Felder, 24 persönliche Schatzkarten, danach zum eigenen Start zurückkehren.
- Junior: 5 × 5 Felder, zwölf gemeinsame Ziele nach der Junior-Ausgabe von 2022.
- Beweglicher Spieltisch: mit einem Finger drehen, mit zwei Fingern zoomen und verschieben. „Ansicht zurück“ setzt die Kamera zurück.
- Erst eine freie Karte drehen und am Rand einschieben, dann ein erreichbares Feld antippen. Helle Wege markieren erreichbare Felder.
- Schatzkarten werden gemischt und aufgedeckt. Figuren laufen, Kerzen flackern sanft und das aktuelle Schatzsymbol erhält einen ruhigen Leuchtschein.
- Musik und Spielgeräusche sind getrennt regelbar. Der Spielstand wird automatisch gespeichert.

## Installation

Öffentliche Ausgabe **1.0.1**, Android 8 oder neuer, ARM64. Lade die APK aus den Releases herunter und öffne sie auf dem Android-Gerät. Falls Android danach fragt, erlaube die Installation für die verwendete Download-App. Die Datei SHA256SUMS.txt im Release enthält die Prüfsummen.

App-Kennung: de.denkfrequenz.labyrinth. Die App benötigt keine Android-Berechtigungen. Sie enthält keine Analyse- oder Werbe-SDKs. Unter **Klang → Projekt & Urheber** öffnen **GitHub-Projekt** und **Fehler melden** das Repository beziehungsweise die GitHub Issues im externen Browser. Dort steht auch der Ravensburger-Hinweis. Details: [Datenschutz](PRIVACY.md).

## Selbst bauen

Benötigt werden **Unity 6000.7.0f1** mit Android Build Support einschließlich SDK, NDK und OpenJDK sowie eine aktivierte Unity-Installation.

1. Öffne den Ordner Unity in Unity Hub.
2. Wähle Android als Build-Ziel.
3. Rufe die Editor-Methode Labyrinth.Editor.Build.Android auf, beispielsweise über die Kommandozeile:

```sh
Unity -batchmode -nographics -quit -projectPath "$PWD/Unity" -buildTarget Android -executeMethod Labyrinth.Editor.Build.Android -logFile build.log
```

Die Ausgabe liegt unter Unity/Builds/Labyrinth-1.0.1.apk. Der Build führt die enthaltenen Regelprüfungen aus. Für einen eigenen Release muss die APK mit einem eigenen Android-Schlüssel signiert werden; veröffentlichte Updates dieses Projekts verwenden den gesondert verwahrten Release-Schlüssel. Private Schlüssel und Serverkonfigurationen sind nicht Bestandteil dieses Repositorys.

## Regeln und Prüfung

Regelreferenzen: [Klassik-Anleitung](https://product-files.ravensburger.cloud/manuals/664432.pdf) und [Junior-Anleitung von 2022](https://product-files.ravensburger.cloud/manuals/663264.pdf). Junior folgt ausdrücklich der Ausgabe von 2022 einschließlich des direkten Zugs zu einem bereits erreichbaren Ziel.

Der KI-Schwierigkeitsgrad Leicht ist auf einen hohen Anteil an Spielersiegen abgestimmt. Das ist keine Garantie für den Ausgang jeder Partie. Die geprüften Eigenschaften und Grenzen dieser Veröffentlichung stehen in [docs/VALIDATION.md](docs/VALIDATION.md).

Dieses Projekt ist unabhängig von Ravensburger und kein offizielles Ravensburger-Produkt. Lizenzhinweise: [LICENSE.md](LICENSE.md) und [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md).
