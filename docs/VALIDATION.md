# Prüfung der Version 1.0.0

- Unity 6000.7.0f1; Android 8+, Ziel-API 36, ARM64.
- Alle 7.912 Regelprüfungen im öffentlichen Android-Build bestanden.
- Signierte Release-APK auf dem Android-15-Emulator installiert und gestartet. Menü, Spielauswahl, Klassik-Partie, Klang und Urheberangaben geprüft; keine Unity- oder Android-Laufzeitfehler im Testprotokoll.
- Öffentliche und private Installation besitzen getrennte Pakete, Signaturen und Datenbereiche. Vorhandener privater Testspielstand blieb unverändert.
- Release-Signatur und 16-KB-ZIP-Ausrichtung geprüft; keine Android-Berechtigungen angefordert.
- Quellstand und APK auf private Zugänge und Signierdateien geprüft. Vollständige Quellen und Lizenztexte sind beigefügt.

## Übernommene Prüfungen

Spielregeln, KI, Darstellung, Animationen und Ton sind unverändert gegenüber der abgenommenen privaten Basis 0.4.2. Deren 61 Darstellungskontrollen sowie der Android-Test für Laufbewegung, Schatzaufnahme und Kameragesten bleiben deshalb anwendbar. Die einzige Änderung am Laufzeitcode ist der öffentliche Projektlink unter den Urheberangaben. Diese Prüfungen werden nicht als erneut ausgeführte öffentliche Darstellungstests gezählt.

Die Leicht-KI wurde zuvor mit einem begrenzten Referenzspieler über 6.000 Partien geprüft: 5.753 Siege, 135 Unentschieden und 112 Niederlagen. Das ist ein Simulationsvergleich, keine Garantie für menschliche Gewinnquoten.

## Grenzen

Die öffentliche APK wurde nicht auf jedem Android-Gerät getestet. Leistung und Audioausgabe auf einem physischen Handy wurden in dieser Freigabe nicht unabhängig geprüft.
