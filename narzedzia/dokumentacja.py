"""Tworzy opis API z komentarzy XML zapisanych przez kompilator C#."""
from pathlib import Path
import sys
import xml.etree.ElementTree as ET

root = Path(__file__).resolve().parents[1]
konfiguracja = sys.argv[1] if len(sys.argv) > 1 else "Debug"
wiersze = ["# Dokumentacja API"]

for projekt in ("Platnosci", "Repertuar"):
    plik = root / projekt / "bin" / konfiguracja / "net10.0" / (projekt + ".xml")
    if not plik.is_file():
        sys.exit(f"Brakuje {plik.name}. Najpierw wykonaj dotnet build -c {konfiguracja}.")
    elementy = ET.parse(plik).findall("./members/member")
    for element in elementy:
        rodzaj, nazwa = element.attrib["name"].split(":", 1)
        opis = " ".join(element.findtext("summary").split())
        if rodzaj == "T":
            wiersze.extend(["", "## " + nazwa, "", opis])
            continue

        nazwa, _, argumenty = nazwa.partition("(")
        klasa, _, metoda = nazwa.rpartition(".")
        if metoda == "#ctor":
            metoda = klasa.rsplit(".", 1)[-1]
        parametry = element.findall("param")
        if rodzaj == "M":
            typy = argumenty.rstrip(")").split(",") if argumenty else []
            sygnatura = ", ".join(t.rsplit(".", 1)[-1] + " " + p.attrib["name"]
                                  for t, p in zip(typy, parametry))
            metoda += "(" + sygnatura + ")"
        wiersze.extend(["", "### `" + metoda + "`", "", opis])
        if parametry:
            wiersze.append("")
        for p in parametry:
            wiersze.append(f'- `{p.attrib["name"]}` - {p.text.strip()}')
        if element.find("returns") is not None:
            wiersze.extend(["", "Wynik: " + element.findtext("returns").strip()])
        for blad in element.findall("exception"):
            typ = blad.attrib["cref"].rsplit(".", 1)[-1]
            wiersze.extend(["", f'`{typ}` - {blad.text.strip()}'])

(root / "docs" / "Etap 3" / "API.md").write_text("\n".join(wiersze) + "\n", encoding="utf-8")
