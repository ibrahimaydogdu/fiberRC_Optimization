# V3a FE sure olcumu tablosu (T3 DLL; bayrak kapali/acik/dd; 10 tasarim; 7 tekrar medyan; 2 tur). Cikti: 04_Results/ex3/v3a/time/TIME_TABLE.md
import os, statistics as st
b = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', '..', '04_Results', 'ex3', 'v3a', 'time')
V = [('off', 'bayrak kapali (= T2)'), ('noex', 'NoNonSwayExemption'), ('dd', 'IncludeDD'), ('both', 'ikisi acik')]
def load(v, r): return {l.split(';')[0]: float(l.split(';')[2]) for l in open(os.path.join(b, v, 'time_r%d.csv' % r)) if l.strip()}
des = list(load('off', 1).keys())
out = ['# V3a: FE (Ex3Problem.Evaluate) sure olcumu (FEM; tek makine, tek surec, 8 mantiksal cekirdek; 7 tekrar medyan, 1 isinma; 2 tur)\n',
       'Etiket: FEM-SURE. Betik `tools/v3a_time_table.py`; ham `time/<kol>/time_r{1,2}.csv`. Olcum sirasinda baska agir surec (ETABS) calismiyordu. Kampanya butce karari K4(b) icin.\n',
       '| tasarim | ' + ' | '.join(n for _, n in V) + ' | dd/kapali | noex/kapali |', '|---|' + '---|' * (len(V) + 2)]
tot = {}
for d in des:
    row = {}
    for v, _ in V:
        row[v] = st.mean([load(v, 1)[d], load(v, 2)[d]])
        tot[v] = tot.get(v, 0.0) + row[v]
    out.append('| %s | ' % d + ' | '.join('%.1f ms' % row[v] for v, _ in V) + ' | %.2f | %.2f |' % (row['dd'] / row['off'], row['noex'] / row['off']))
out.append('| **toplam (10 tasarim)** | ' + ' | '.join('%.1f ms' % tot[v] for v, _ in V) + ' | **%.3f** | **%.3f** |' % (tot['dd'] / tot['off'], tot['noex'] / tot['off']))
out.append('\nToplam oranlar: dd/kapali = %.3f (+%%%.1f), noex/kapali = %.3f (+%%%.1f), ikisi/kapali = %.3f (+%%%.1f). Tur 1 ve tur 2 toplamlari ayri: ' % (tot['dd'] / tot['off'], 100 * (tot['dd'] / tot['off'] - 1), tot['noex'] / tot['off'], 100 * (tot['noex'] / tot['off'] - 1), tot['both'] / tot['off'], 100 * (tot['both'] / tot['off'] - 1)) +
           '; '.join('%s r%d %.1f ms' % (v, r, sum(load(v, r).values())) for v, _ in V for r in (1, 2)))
out.append('\n**K4(b) esigi (hakem): FE suresi artisi <= %%10.** Olcum: dd +%%%.1f -> esigi ASIYOR; karar IA\'ya sorulur (kampanya butcesi; dd yalniz nihai optimum kontrolu olarak da kullanilabilir: hakem V2f dis §2(1)). noex +%%%.1f (<= %%10).' % (100 * (tot['dd'] / tot['off'] - 1), 100 * (tot['noex'] / tot['off'] - 1)))
out.append('\nSinirlama: kampanya FE suresi Analysis3D + Ex3Evaluator toplamidir; kampanyada rastgele x ve G/W oturumlari ve kolon/kiris tasarimi ayni; olcum 10 tasarimda, yalniz bu makinede. FE basina sure kampanyada (YAKO/BTO/ATO) farkli x dagiliminda degisebilir.')
open(os.path.join(b, 'TIME_TABLE.md'), 'w', encoding='utf-8').write('\n'.join(out) + '\n'); print('\n'.join(out))
