# V3-REP: eski V3 kapı tabloları ↔ düzeltilmiş program (FemRcModelFix 687cb60d) kapı tabloları. Eşikler değişmez.
import re,os
base=os.path.dirname(os.path.abspath(__file__)); R=os.path.dirname(base)
jobs=[("O1-P","O1P","A"),("O1-P","O1P","C"),("O1-P2","O1P2","A"),("O1-ACT1","O1ACT1","A"),("O1-Z1","O1Z1","A"),("O1-L0","O1L0","A")]
rx=re.compile(r'^\| (V3-.*?) \| (.*) \| (.*?) \| \*\*(.+?)\*\* \|')
def rows(p):
    if not os.path.exists(p): return None
    d={}
    for l in open(p,encoding="utf-8-sig"):
        m=rx.match(l.strip())
        if m: d[m.group(1)]=(m.group(2),m.group(4))
    return d
def short(s): return s.replace("|","\|")[:110]
out=[]
for code,n,m in jobs:
    new=rows(os.path.join(base,"etabs_"+n,m,"gate_table_ps1_output.md"))
    oldp=os.path.join(R,code,m,"gate_table.md"); old=rows(oldp)
    if code=="O1-P" and m=="A": pass
    out.append(f"\n### {code} — mod {m}\n")
    if new is None: out.append("YENİ tablo yok.\n"); continue
    out.append("| Kapı | ESKİ durum | YENİ durum | YENİ ölçüm |\n|---|---|---|---|")
    for k,(meas,st) in new.items():
        o=old.get(k,("","yok"))[1] if old else "eski tablo yok"
        out.append(f"| {k} | {o} | {st} | {short(meas)} |")
    out.append("")
open(os.path.join(base,"_vrep_tables.md"),"w",encoding="utf-8").write("\n".join(out))
# durum matrisi
names=[j[0]+"("+j[2]+")" for j in jobs]
data={}
for code,n,m in jobs:
    data[(code,m)]=(rows(os.path.join(R,code,m,"gate_table.md")),rows(os.path.join(base,"etabs_"+n,m,"gate_table_ps1_output.md")))
keys=list(data[("O1-P2","A")][1].keys())
mat=["| Kapı | "+" | ".join(names)+" |","|---|"+"---|"*len(names)]
for k in keys:
    cells=[]
    for code,_,mm in jobs:
        o,nw=data[(code,mm)]
        a=o.get(k,("","-"))[1] if o else "-"; b=nw.get(k,("","-"))[1] if nw else "-"
        cells.append(b if a==b else f"{a}→**{b}**")
    mat.append(f"| {k} | "+" | ".join(cells)+" |")
open(os.path.join(base,"_vrep_matrix.md"),"w",encoding="utf-8").write("\n".join(mat))
print("\n".join(mat))
