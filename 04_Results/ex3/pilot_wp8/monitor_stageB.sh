#!/bin/bash
# Izleme: tamamlanan Asama-B kosu sayisi (toplam 18) ve son satirlar
cd "$(dirname "$0")"
echo "baslangic: $(cat logs/stageB_start.txt 2>/dev/null)  bitis: $(cat logs/stageB_end.txt 2>/dev/null || echo DEVAM)"
echo "biten kosu: $(ls stageB/*.csv 2>/dev/null | wc -l) / 18"
tail -3 logs/stageB_stdout.txt | cut -c1-160
tasklist 2>/dev/null | grep -i Ex3RunnerT3 | head -2
