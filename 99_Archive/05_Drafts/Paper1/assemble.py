"""Paper1 birlestirme betigi.

Kullanim (proje kokunden veya herhangi bir yerden):
    python -I -X utf8 05_Drafts/Paper1/assemble.py [en|tr|all] [--keep-notes] [--no-docx]

Ne yapar:
  1. Bolumleri sirayla birlestirir ve MANUSCRIPT_EN.md / MANUSCRIPT_TR.md uretir:
     00 Title/Abstract, 01 Introduction, 02 Methods, 03 Results, 04 Discussion,
     05 Conclusions, 06 DataAvailability, REFERENCES_ALL.md (bulunamayan dosya atlanir, uyari yazilir).
  2. Ek Materyal dosyasini (05_Supplementary_*.md) ayri belge olarak SUPPLEMENTARY_EN/TR.md ve .docx derler
     (ana metne katilmaz).
  3. .agents/tools/docx_style/md2docx.py mantigiyla .docx uretir; Lua suzgecinin dile gore etiketli
     (Table/Figure, Cizelge/Sekil) kopyasi gecici dizinde kullanilir. Arac dosyalari DEGISTIRILMEZ.
  4. Numaralama taramasi: Table/Figure/Equation basliklari ve metin ici atiflar.

Varsayilan olarak iskelet/taslak talimat paragraflari (kopyada) cikarilir; --keep-notes ile tutulur.
Girdi .md dosyalari degistirilmez.
"""
import os
import re
import shutil
import subprocess
import sys
import tempfile

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
TOOL = os.path.join(ROOT, ".agents", "tools", "docx_style")
sys.path.insert(0, TOOL)
import md2docx  # noqa: E402

SECTIONS = {
    "en": ["00_Title_Abstract_EN.md", "01_Introduction_EN.md", "02_Methods_EN.md", "03_Results_EN.md",
           "04_Discussion_EN.md", "05_Conclusions_EN.md", "06_DataAvailability_EN.md", "07_Declarations_EN.md", "REFERENCES_ALL.md"],
    "tr": ["00_Title_Abstract_TR.md", "01_Introduction_TR.md", "02_Methods_TR.md", "03_Results_TR.md",
           "04_Discussion_TR.md", "05_Conclusions_TR.md", "06_DataAvailability_TR.md", "07_Declarations_TR.md", "REFERENCES_ALL.md"],
}
SUPP = {"en": "05_Supplementary_EN.md", "tr": "05_Supplementary_TR.md"}
LABELS = {"tr": ("Çizelge", "Şekil"), "en": ("Table", "Figure")}

# Taslak/iskelet notlari (kopyada cikarilir)
NOTE_PARA_PREFIX = (
    "[SKELETON", "[İSKELET", "[DRAFT derived", "[TASLAK;", "[STRUCTURE ONLY", "[YALNIZ YAPI",
    "[Internal list", "[İç liste", "[Skeleton table", "[İskelet çizelgesi",
    "[DRAFT, to be approved", "[TASLAK, yazarlarca",
)
DROP_HEADINGS = ("## 3.7 ", "## 4.6 ")


def read(path):
    with open(path, encoding="utf-8") as f:
        return f.read()


def strip_notes(text):
    out = []
    drop = False
    for block in re.split(r"\n\s*\n", text):
        b = block.strip()
        if b.startswith(DROP_HEADINGS):
            drop = True
            continue
        if b.startswith("## ") or b.startswith("# "):
            drop = False
        if drop:
            continue
        if b.startswith(NOTE_PARA_PREFIX):
            continue
        out.append(block)
    return "\n\n".join(out) + "\n"


def title_block(text):
    """Ilk '# Baslik' satirini pandoc title blogu yapar (Title stili)."""
    m = re.match(r"\s*#\s+(.+?)\s*\n", text)
    if not m:
        return text
    t = m.group(1).replace('"', "'")
    return '---\ntitle: "%s"\n---\n\n' % t + text[m.end():]


def build_docx(src_md, dst_docx, lang):
    labels = LABELS[lang]
    with tempfile.TemporaryDirectory() as tmp:
        ref = shutil.copy(os.path.join(TOOL, "reference.docx"), os.path.join(tmp, "reference.docx"))
        lua = open(os.path.join(TOOL, "captions_equations.lua"), encoding="utf-8").read()
        lua = lua.replace("'Tablo', 'Tablo', tab_n", "'%s', 'Tablo', tab_n" % labels[0])
        lua = lua.replace("'Figür', 'Figur', fig_n", "'%s', 'Figur', fig_n" % labels[1])
        if labels[0] not in lua or labels[1] not in lua:
            print("UYARI: Lua etiket degisimi dogrulanamadi")
        lua_t = os.path.join(tmp, "captions_equations.lua")
        open(lua_t, "w", encoding="utf-8").write(lua)
        shutil.copy(src_md, os.path.join(tmp, "in.md"))
        figsrc = os.path.join(HERE, "figures")
        if os.path.isdir(figsrc):
            shutil.copytree(figsrc, os.path.join(tmp, "figures"))
        out = os.path.join(tmp, "out.docx")
        cmd = [md2docx._find_pandoc(), os.path.join(tmp, "in.md"), "-o", out, "--from",
               "markdown+tex_math_dollars", "--reference-doc", ref, "--lua-filter", lua_t,
               "--resource-path", tmp]
        r = subprocess.run(cmd, capture_output=True, text=True, encoding="utf-8")
        if r.stderr.strip():
            print("pandoc:", r.stderr.strip()[:1200])
        if r.returncode != 0:
            print("HATA: pandoc rc", r.returncode)
            return False
        md2docx.postprocess(out)
        shutil.copy(out, dst_docx)
    print("docx:", dst_docx)
    return True


def numbering_scan(text, lang):
    tbl_word, fig_word = LABELS[lang]
    n_tab = len(re.findall(r"^Table:", text, flags=re.M))
    n_fig = len(re.findall(r"^!\[", text, flags=re.M))
    n_eq = len(re.findall(r"^\$\$\s*$", text, flags=re.M)) // 2 + len(re.findall(r"^\$\$[^$\n]+\$\$\s*$", text, flags=re.M))
    # metin ici atiflar (bolum basliklari ve kod yollari hesaba katilmaz)
    body = re.sub(r"`[^`]*`", "", text)
    refs_t = sorted({int(x) for x in re.findall(r"\b%s (\d+)\b(?!\.\d)" % tbl_word, body)})
    refs_f = sorted({int(x) for x in re.findall(r"\b%s (\d+)\b(?!\.\d)" % fig_word, body)})
    eqpat = r"\bDenklem(?:ler)? (\d+)" if lang == "tr" else r"\bEqs?\.? (\d+)\b"
    refs_e = sorted({int(x) for x in re.findall(eqpat, body)})
    print("--- Numaralama taramasi (%s) ---" % lang.upper())
    print("%s basligi: %d | %s: %d | blok denklem: %d" % (tbl_word, n_tab, fig_word, n_fig, n_eq))
    miss_t = [n for n in refs_t if n > n_tab]
    miss_f = [n for n in refs_f if n > n_fig]
    miss_e = [n for n in refs_e if n > n_eq]
    print("atif verilen %s no: %s" % (tbl_word, refs_t))
    print("atif verilen %s no: %s" % (fig_word, refs_f))
    print("atif verilen denklem no: %s" % refs_e)
    if miss_t:
        print("UYARI: basligi henuz olmayan %s atiflari (iskelet yer tutucu): %s" % (tbl_word, miss_t))
    if miss_f:
        print("UYARI: basligi henuz olmayan %s atiflari (iskelet yer tutucu): %s" % (fig_word, miss_f))
    if miss_e:
        print("UYARI: karsiligi olmayan denklem atiflari: %s" % miss_e)
    # baslik numarasi sirasi
    heads = re.findall(r"^#{1,3} (\d+(?:\.\d+)*)[ .]", text, flags=re.M)
    print("bolum basliklari (ilk 12):", heads[:12], "... toplam", len(heads))
    n_pend = len(re.findall(r"\[(?:RESULT PENDING|SONUÇ BEKLİYOR)", text))
    n_star = len(re.findall(r"\[✱", text))
    print("[SONUC BEKLIYOR] yer tutucusu: %d | [✱ ...] yazar karari: %d" % (n_pend, n_star))
    return n_pend


def assemble(lang, keep_notes, do_docx):
    parts = []
    for name in SECTIONS[lang]:
        p = os.path.join(HERE, name)
        if not os.path.isfile(p):
            alt = os.path.join(ROOT, "05_Drafts", name)
            p = alt if os.path.isfile(alt) else None
        if p is None:
            print("UYARI: %s yok, atlandi." % name)
            continue
        t = read(p)
        if not keep_notes:
            t = strip_notes(t)
        if name.startswith("00_"):
            t = title_block(t)
        parts.append(t.strip() + "\n")
        print("eklendi:", name)
    # Referanslar basligi
    text = "\n\n".join(parts)
    L = lang.upper()
    out_md = os.path.join(HERE, "MANUSCRIPT_%s.md" % L)
    with open(out_md, "w", encoding="utf-8", newline="\n") as f:
        f.write(text)
    print("md:", out_md)
    numbering_scan(text, lang)
    if do_docx:
        build_docx(out_md, os.path.join(HERE, "MANUSCRIPT_%s.docx" % L), lang)
    # Ek materyal (ayri belge)
    sp = os.path.join(HERE, SUPP[lang])
    if os.path.isfile(sp):
        out_s = os.path.join(HERE, "SUPPLEMENTARY_%s.md" % L)
        shutil.copy(sp, out_s)
        if do_docx:
            build_docx(out_s, os.path.join(HERE, "SUPPLEMENTARY_%s.docx" % L), lang)
    else:
        print("UYARI: %s yok, ek materyal derlenmedi." % SUPP[lang])


def main():
    args = [a for a in sys.argv[1:] if not a.startswith("--")]
    keep = "--keep-notes" in sys.argv
    do_docx = "--no-docx" not in sys.argv
    langs = ["en", "tr"] if not args or args[0] == "all" else [args[0].lower()]
    for lg in langs:
        print("=== %s ===" % lg.upper())
        assemble(lg, keep, do_docx)


if __name__ == "__main__":
    main()
