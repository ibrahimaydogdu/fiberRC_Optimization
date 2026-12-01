import re
ks=['1.0','0.8','0.6']
secs={}
for k in ks:
    t=open(f's2_results_x{k}.md',encoding='utf-8').read()
    a=t.split('## Varyant')[1].split('\n## Varyant')[0]
    secs[k]=a
out=[]
out.append("""# REPORT.md: S2 Conforti vd. (2013) fR duyarlılığı (POST HOC EK; ön kayıtlı DEĞİL)

**Etiket: post hoc, ön kayıtlı değil.** Ek materyal adayı; ana metne giriş yok; Critic + IA bekler. "Model doğrulandı" denmez. Ön kayıt `../S2_CONFORTI_PREREG.md` (SHA-256 `fc5098ca15cb26880fde28bd7de1065301152ebc07ab569451657aaaa06dc595`) ve ana `../REPORT.md` değiştirilmedi. G0/G1/G2 bantları ön kayıttaki değerleriyle **bant değiştirilmeden** uygulandı; sonuçlar bantlara bakılmadan aynen aşağıdadır.

## 1. Yöntem
- Aynı sürücü ve aynı dondurulmuş `RcCore.dll` (SHA-256 `14f84b7552de4020dd653cde19a5e7ccf258b0afa491f6f0be476751a6bdbeef`); sürücü kaynağı birebir kopya (`Program.vb` SHA-256 `0c6ab806...d687`, `S2Conforti.exe` `1e8cbb4d...e372`; orijinalle aynı). Kopya klasörü: `03_Code_Execution/program_work/S2Conforti_fr/` (orijinal `S2Conforti/` değişmedi).
- Tek fark: girdi CSV'sindeki fR1 ve fR3 sütunları k ile çarpıldı (`make_scaled_inputs.py`; k = 1,0; 0,8; 0,6). Diğer tüm girdiler (fc, fy, d, As, Mexp), γ = φ = 1, Linear = True, EpsFu 0,02, **üretim konfigürasyonu lcs = 0,7h = 175 mm** (varyant V-A) değişmedi. MSR kirişlerde fR = 0 olduğundan k etkisizdir.
- Kontrol: k = 1,0 çıktısı ön kayıtlı `../s2_model_raw.csv` ile bayt bayt aynı (`cmp` başarılı).
- Analiz: `../s2_analyze.py` birebir kopyası (`s2_analyze_copy.py`), bant mantığı aynı. Aşağıda yalnız V-A (üretim) sunulur; diğer varyantlar (lcs100, lcs200, RP) `s2_results_x*.md` içinde.
- k seçimi (0,8 ve 0,6) post hoc; IA/Critic talebi, ön kayıtta yok. Bu, tek parametreli duyarlılıktır, kalibrasyon değildir.

## 2. Özet (V-A, R = Mexp/Mmodel; R > 1: model Mexp'i düşük hesaplar)
""")
rows=[]
for k in ks:
    a=secs[k]
    def g(p): return re.search(p,a).group(0)
    mean=float(re.search(r'ortalama (\d\.\d+)',a.split('G1b')[1]).group(1))
    cov=re.search(r'CoV %([\d.]+)',a).group(1)
    sd=re.search(r'SD ([\d.]+)',a).group(1)
    msr=re.search(r'ort R\(MSR\) = ([\d.]+)',a).group(1)
    frc=re.search(r'ort R\(FRC\) = ([\d.]+)',a).group(1)
    ver={n:re.search(rf'\*\*{n}\*\* \(.*?\*\*(GECTI|KALDI)\*\*',a).group(1) for n in ['G0','G1a','G1b','G1c','G2a']}
    g2b=re.search(r'\*\*G2b\*\*.*?\*\*(GECTI|KALDI)\*\* \((\d)/4\)',a)
    rows.append((k,mean,sd,cov,msr,ver,g2b.group(1),g2b.group(2)))
tr={'GECTI':'GEÇTİ','KALDI':'KALDI'}
out.append("| k (fR çarpanı) | ort R (8 FRC) | SD | CoV (%) | ort R (4 MSR) | G0 | G1a | G1b | G1c | G2a | G2b |\n|---|---|---|---|---|---|---|---|---|---|---|")
for k,mean,sd,cov,msr,v,g2,n in rows:
    out.append(f"| {k} | {mean:.4f} | {sd} | {cov} | {msr} | {tr[v['G0']]} | {tr[v['G1a']]} | {tr[v['G1b']]} | {tr[v['G1c']]} | {tr[v['G2a']]} | {tr[g2]} ({n}/4) |")
out.append("\nBant tanımları (ön kayıttan): G0 = 4 MSR her biri R ∈ [0,93; 1,07]; G1a = 8 FRC her biri R ∈ [0,90; 1,10]; G1b = ortalama R ∈ [0,95; 1,05]; G1c = CoV ≤ %5; G2a = lifli |R−1| ortalaması < lifsiz-referans; G2b = 4 koşulda ΔMmodel/ΔMexp ∈ [0,5; 1,5].\n")
for k in ks:
    out.append(f"## 3.{ks.index(k)+1}. fR × {k}: kiriş başına sonuç ve kapılar (V-A, lcs = 175 mm)\n")
    out.append("| Kiriş | Mexp | Mmodel | R | R−1 (%) | Mmodel,fR=0 | R0 | c (mm) | EpsT | FibreLimited |\n|---|---|---|---|---|---|---|---|---|---|")
    a=secs[k]
    for l in a.split('\n'):
        if l.startswith('| W'): out.append(l)
    out.append("")
    tail=a[a.index('- **G0'):a.index('Cift ortalamasi')]
    out.append(tail.replace('GECTI','GEÇTİ').replace('KALDI','KALDI').rstrip()+"\n")
open('REPORT_body.tmp','w',encoding='utf-8').write("\n".join(out))
