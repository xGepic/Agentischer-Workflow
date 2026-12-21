# 14: Judge mit Stichprobenvergleich

**Was gebaut wird:** Ein Judge (gleiches Modell, eigener Prompt) bewertet jeden Antwortentwurf im Eval-Lauf nach sachlicher Richtigkeit, Vollständigkeit und Ton gegenüber dem Sollverhalten. Der Autor bewertet Stichproben selbst. Der Report zeigt, wie weit Judge und Autor übereinstimmen, damit klar ist, wie weit man dem Judge trauen kann.

**Blockiert durch:** 13: Eval-Konsole und Report

**Status:** ready-for-agent. Braucht den Autor für die Stichproben.

- [ ] Der Judge vergibt pro Antwortentwurf Werte für Richtigkeit, Vollständigkeit und Ton, mit kurzer Begründung
- [ ] Die Judge-Werte stehen getrennt von den deterministischen Kennzahlen im Report
- [ ] Es gibt einen Weg, Stichproben von Hand zu bewerten und diese Bewertungen im Repo abzulegen
- [ ] Der Report zeigt die Übereinstimmung zwischen Judge und Autor
