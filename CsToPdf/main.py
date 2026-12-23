from __future__ import annotations

import hashlib
import re
from dataclasses import dataclass
from pathlib import Path

from fpdf import FPDF


@dataclass
class EntreeCs:
    nom_pdf: str
    nom_cs: str
    chemin_relatif_cs: str
    chemin_absolu_cs: Path


def lire_repertoire(chemin: str) -> Path:
    """Vérifie et retourne le chemin d'un répertoire sous forme d'objet Path."""
    repertoire = Path(chemin).expanduser().resolve()

    if not repertoire.exists():
        raise FileNotFoundError(f"Le chemin n'existe pas : {repertoire}")
    if not repertoire.is_dir():
        raise NotADirectoryError(f"Le chemin n'est pas un répertoire : {repertoire}")

    return repertoire


def _nom_pdf_unique(chemin_relatif: Path, utilises: set[str]) -> str:
    """Génère un nom de PDF lisible et sans collision pour chaque fichier .cs."""
    base = re.sub(r"[^A-Za-z0-9_-]+", "_", chemin_relatif.stem).strip("_") or "fichier"
    empreinte = hashlib.sha1(chemin_relatif.as_posix().encode("utf-8")).hexdigest()[:8]
    candidat = f"{base}_{empreinte}.pdf"

    while candidat in utilises:
        empreinte = hashlib.sha1(f"{chemin_relatif.as_posix()}_{candidat}".encode("utf-8")).hexdigest()[:8]
        candidat = f"{base}_{empreinte}.pdf"

    utilises.add(candidat)
    return candidat


def _nettoyer_texte_latin1(texte: str) -> str:
    """Évite les erreurs d'encodage avec les polices standard PDF (Helvetica/Courier)."""
    return texte.replace("\t", "    ").encode("latin-1", errors="replace").decode("latin-1")


def generer_pdf_source(entree: EntreeCs, dossier_out: Path) -> None:
    """Génère le PDF contenant le code source d'un fichier .cs."""
    contenu = entree.chemin_absolu_cs.read_text(encoding="utf-8", errors="replace")

    pdf = FPDF(orientation="P", unit="mm", format="A4")
    pdf.set_margins(left=12, top=12, right=12)
    pdf.set_auto_page_break(auto=True, margin=12)
    pdf.add_page()

    # En-tête du fichier
    pdf.set_font("Helvetica", style="B", size=11)
    pdf.set_text_color(0, 0, 0)
    pdf.multi_cell(
        0,
        6,
        _nettoyer_texte_latin1(f"Fichier : {entree.chemin_relatif_cs}"),
        new_x="LMARGIN",
        new_y="NEXT",
    )
    pdf.ln(3)

    # Code source numéroté
    pdf.set_font("Courier", size=8)
    lignes = contenu.splitlines()
    if not lignes:
        pdf.multi_cell(0, 4.5, "(Fichier .cs vide)", new_x="LMARGIN", new_y="NEXT")
    else:
        for numero_ligne, ligne in enumerate(lignes, start=1):
            texte = _nettoyer_texte_latin1(f"{numero_ligne:4d} | {ligne}")
            pdf.multi_cell(0, 4.2, texte, new_x="LMARGIN", new_y="NEXT", wrapmode="CHAR")

    pdf.output(str(dossier_out / entree.nom_pdf))


def _construire_arborescence(entrees: list[EntreeCs], racine_nom: str) -> list[str]:
    """Construit une représentation texte en arbre des fichiers .cs."""
    arbre: dict = {}
    for entree in entrees:
        courant = arbre
        parties = Path(entree.chemin_relatif_cs).parts
        for partie in parties:
            courant = courant.setdefault(partie, {})

    lignes = [f"{racine_nom}/"]

    def _parcourir(noeud: dict, prefixe: str) -> None:
        cles = sorted(noeud.keys(), key=str.lower)
        for index, cle in enumerate(cles):
            est_dernier = index == len(cles) - 1
            connecteur = "└── " if est_dernier else "├── "
            est_dossier = bool(noeud[cle])
            suffixe = "/" if est_dossier else ""
            lignes.append(f"{prefixe}{connecteur}{cle}{suffixe}")
            if est_dossier:
                extension_prefixe = "    " if est_dernier else "│   "
                _parcourir(noeud[cle], prefixe + extension_prefixe)

    _parcourir(arbre, "")
    return lignes


def generer_sommaire_pdf(entrees: list[EntreeCs], racine: Path, dossier_out: Path) -> Path:
    """Génère out/sommaire.pdf avec l'arborescence et le tableau récapitulatif."""
    chemin_sommaire = dossier_out / "sommaire.pdf"

    pdf = FPDF(orientation="L", unit="mm", format="A4")
    pdf.set_margins(left=12, top=12, right=12)
    pdf.set_auto_page_break(auto=True, margin=12)
    pdf.add_page()

    largeur_utile = pdf.w - pdf.l_margin - pdf.r_margin

    # Titre
    pdf.set_font("Helvetica", style="B", size=14)
    pdf.multi_cell(
        0,
        8,
        _nettoyer_texte_latin1(f"Sommaire des fichiers C# — {racine.name}"),
        new_x="LMARGIN",
        new_y="NEXT",
    )
    pdf.ln(2)

    # Arborescence
    pdf.set_font("Helvetica", style="B", size=10)
    pdf.cell(0, 6, "Arborescence des fichiers .cs", new_x="LMARGIN", new_y="NEXT")
    pdf.set_font("Courier", size=8)
    for ligne in _construire_arborescence(entrees, racine.name):
        pdf.multi_cell(0, 4, _nettoyer_texte_latin1(ligne), new_x="LMARGIN", new_y="NEXT", wrapmode="CHAR")

    pdf.ln(5)

    # Tableau récapitulatif
    pdf.set_font("Helvetica", style="B", size=10)
    pdf.cell(0, 6, "Tableau des fichiers", new_x="LMARGIN", new_y="NEXT")
    pdf.ln(1)

    col_widths = [78.0, 62.0, largeur_utile - 78.0 - 62.0]
    headers = ["Nom du fichier PDF", "Nom du fichier cs", "chemin du fichier cs"]

    def _dessiner_en_tete_tableau() -> None:
        pdf.set_font("Helvetica", style="B", size=9)
        pdf.set_fill_color(230, 235, 240)
        x_start = pdf.get_x()
        y_start = pdf.get_y()
        for largeur, titre in zip(col_widths, headers):
            pdf.rect(x_start, y_start, largeur, 7, style="DF")
            pdf.set_xy(x_start + 1.5, y_start + 1.5)
            pdf.cell(largeur - 3, 4, _nettoyer_texte_latin1(titre))
            x_start += largeur
        pdf.set_xy(pdf.l_margin, y_start + 7)

    _dessiner_en_tete_tableau()
    pdf.set_font("Courier", size=8)

    for entree in entrees:
        valeurs = [entree.nom_pdf, entree.nom_cs, entree.chemin_relatif_cs]
        hauteur_ligne = 5.5
        if pdf.get_y() + hauteur_ligne > pdf.h - pdf.b_margin:
            pdf.add_page()
            _dessiner_en_tete_tableau()
            pdf.set_font("Courier", size=8)

        x_start = pdf.get_x()
        y_start = pdf.get_y()
        for largeur, valeur in zip(col_widths, valeurs):
            texte = _nettoyer_texte_latin1(valeur)
            pdf.rect(x_start, y_start, largeur, hauteur_ligne)
            pdf.set_xy(x_start + 1.5, y_start + 1.2)
            pdf.cell(largeur - 3, 3.2, texte)
            x_start += largeur
        pdf.set_xy(pdf.l_margin, y_start + hauteur_ligne)

    pdf.output(str(chemin_sommaire))
    return chemin_sommaire


def _est_dans_dossier_ignore(chemin: Path, racine: Path, dossiers_ignores: set[str]) -> bool:
    """Retourne True si un chemin traverse un dossier ignoré (ex. obj)."""
    relatif = chemin.relative_to(racine)
    parties_dossiers = {partie.lower() for partie in relatif.parts[:-1]}
    return any(partie in dossiers_ignores for partie in parties_dossiers)


def exporter_cs_vers_pdf(
    chemin_repertoire: str,
    dossiers_ignores: tuple[str, ...] = ("obj",),
) -> list[EntreeCs]:
    """Parcourt récursivement les .cs (hors obj), génère les PDF dans ./out et crée ./out/sommaire.pdf."""
    racine = lire_repertoire(chemin_repertoire)
    dossier_out = (Path.cwd() / "out").resolve()
    dossier_out.mkdir(parents=True, exist_ok=True)

    ignores = {nom.lower() for nom in dossiers_ignores}

    fichiers_cs = sorted(
        (
            p
            for p in racine.rglob("*.cs")
            if p.is_file()
            and dossier_out not in p.resolve().parents
            and p.resolve() != dossier_out
            and not _est_dans_dossier_ignore(p, racine, ignores)
        ),
        key=lambda p: p.relative_to(racine).as_posix().lower(),
    )

    noms_pdf_utilises: set[str] = set()
    entrees: list[EntreeCs] = []

    for fichier_cs in fichiers_cs:
        chemin_relatif = fichier_cs.relative_to(racine).as_posix()
        entree = EntreeCs(
            nom_pdf=_nom_pdf_unique(fichier_cs.relative_to(racine), noms_pdf_utilises),
            nom_cs=fichier_cs.name,
            chemin_relatif_cs=chemin_relatif,
            chemin_absolu_cs=fichier_cs,
        )
        generer_pdf_source(entree, dossier_out)
        entrees.append(entree)

    generer_sommaire_pdf(entrees, racine, dossier_out)
    return entrees


if __name__ == "__main__":
    chemin_entree = input("Entrez le chemin du répertoire : ").strip()

    try:
        resultats = exporter_cs_vers_pdf(chemin_entree)
        dossier_sortie = (Path.cwd() / "out").resolve()
        print(f"{len(resultats)} fichier(s) .cs exporté(s) dans : {dossier_sortie}")
    except (FileNotFoundError, NotADirectoryError) as exc:
        print(f"Erreur : {exc}")