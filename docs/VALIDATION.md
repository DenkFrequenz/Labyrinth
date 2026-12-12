# Prüfung der Version 1.0.1

- Unity 6000.7.0f1; Android 8+, Ziel-API 36, ARM64.
- Alle 7.912 Regelprüfungen im öffentlichen Android-Build bestanden.
- Signierte Release-APK als Update von 1.0.0 auf dem Android-15-Emulator installiert und gestartet. Paketkennung, Signatur und vorhandener öffentlicher Testspielstand bleiben erhalten.
- Menü, Klang und Projekt-/Urheberansicht visuell geprüft. Ravensburger-Hinweis und beide Projekt-Schaltflächen sind lesbar. Beide Schaltflächen öffnen per Android-Intent die korrekte GitHub-Adresse: Repository und Issues.
- Öffentliche und private Installation besitzen weiterhin getrennte Pakete, Signaturen und Datenbereiche. Private Version 0.4.2 und ihr Testspielstand bleiben unverändert.
- Keine Unity- oder Android-Laufzeitfehler im Testprotokoll. Release-Signatur und 16-KB-ZIP-Ausrichtung geprüft; keine Android-Berechtigungen angefordert.
- Quellstand und APK auf private Zugänge und Signierdateien geprüft. Vollständige Quellen und Lizenztexte sind beigefügt.

## Übernommene Prüfungen

Spielregeln, KI, Darstellung, Animationen und Ton sind unverändert gegenüber 1.0.0 und der abgenommenen privaten Basis 0.4.2. Die Änderung am Laufzeitcode beschränkt sich auf Projekt-/Urheberansicht und deren Beschriftung. Die 61 Darstellungskontrollen sowie der Android-Test für Laufbewegung, Schatzaufnahme und Kameragesten der privaten Basis werden nicht als erneut ausgeführte Tests gezählt.

Die Leicht-KI wurde zuvor mit einem begrenzten Referenzspieler über 6.000 Partien geprüft: 5.753 Siege, 135 Unentschieden und 112 Niederlagen. Das ist ein Simulationsvergleich, keine Garantie für menschliche Gewinnquoten.

## Grenzen

Die öffentliche APK wurde nicht auf jedem Android-Gerät getestet. Leistung und Audioausgabe auf einem physischen Handy wurden in dieser Freigabe nicht unabhängig geprüft.
