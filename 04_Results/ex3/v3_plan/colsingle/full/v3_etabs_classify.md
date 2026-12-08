# ETABS tek-kolon turu: siniflandirma (betimsel; on kayit §6 kurali; iki esik)

Gecersiz/eksik vaka: 68, 71 (69 gecerli). Oran = ETABS/X. dar: <=%0,8; literal: <=%1,0; sinir bandi (esik; %1,2).

## (A) Vaka girdi kuvvetleri (programin/el hesabinin delta_ns=1 talebi; ETABS talebi delta_ns icerir: talep+kapasite karisik)

|esik|dagilim|
|---|---|
|dar|ayristirilamadi: 50; sinirda: 11; uc yontem ortusur: 5; ETABS~program: 3|
|lit|ayristirilamadi: 50; uc yontem ortusur: 7; sinirda: 7; ETABS~program: 4; ETABS~yuzey, program farkli: 1|

### (A) - Vaka turu

|tur|n|ETABS/PROGRAM min-med-maks|ETABS/EL-TANIM min-med-maks|ETABS/YUZEY min-med-maks|
|---|---|---|---|---|
|T1|8|1.010-1.012-1.026|1.010-1.017-1.036|1.010-1.017-1.036|
|T2a|12|0.890-0.952-1.012|0.891-0.951-1.012|1.002-1.021-1.038|
|T2b|9|0.887-0.957-1.006|0.887-0.957-1.006|1.005-1.017-1.042|
|T3|8|0.874-0.910-0.938|0.874-0.910-0.938|1.020-1.032-1.038|
|T3b|8|0.626-0.872-0.929|0.626-0.872-0.929|1.019-1.035-1.049|
|T4|3|0.972-0.994-0.999|0.973-0.996-0.999|1.009-1.010-1.032|
|T6|8|0.929-0.964-0.984|0.929-0.965-0.984|1.011-1.023-1.035|
|T8|7|0.888-0.904-0.925|0.888-0.904-0.925|1.017-1.020-1.037|
|T9|6|0.984-1.008-1.014|0.984-1.008-1.014|1.016-1.024-1.032|

### (A) - Rol

|rol|n|ETABS/PROGRAM min-med-maks|ETABS/EL-TANIM min-med-maks|ETABS/YUZEY min-med-maks|
|---|---|---|---|---|
|emin-baskin|12|0.924-1.011-1.026|0.924-1.011-1.036|1.009-1.017-1.037|
|emin-yan|46|0.874-0.929-1.014|0.874-0.929-1.014|1.010-1.028-1.042|
|emin-yok|11|0.626-1.003-1.012|0.626-1.003-1.012|1.002-1.009-1.049|

## (B) ETABS PMM kuvvetlerinde yeniden hesap (talep tarafi ayrildi; V2f yontemi)

|esik|dagilim|
|---|---|
|dar|ayristirilamadi: 41; sinirda: 16; uc yontem ortusur: 5; ETABS~yuzey, program farkli: 4; ETABS~program: 3|
|lit|ayristirilamadi: 41; ETABS~yuzey, program farkli: 9; uc yontem ortusur: 8; sinirda: 8; ETABS~program: 3|

### (B) - Vaka turu

|tur|n|ETABS/PROGRAM min-med-maks|ETABS/EL-TANIM min-med-maks|ETABS/YUZEY min-med-maks|
|---|---|---|---|---|
|T1|8|1.010-1.017-1.033|1.010-1.017-1.033|1.010-1.017-1.033|
|T2a|12|0.880-0.946-1.012|0.880-0.946-1.012|1.002-1.014-1.025|
|T2b|9|0.875-0.954-1.006|0.876-0.954-1.006|1.004-1.011-1.030|
|T3|8|0.865-0.902-0.933|0.866-0.903-0.933|1.013-1.022-1.031|
|T3b|8|0.625-0.869-0.924|0.625-0.869-0.924|1.013-1.029-1.049|
|T4|3|0.970-1.010-1.032|0.970-1.010-1.032|1.009-1.010-1.032|
|T6|8|0.924-0.961-0.982|0.925-0.961-0.982|1.010-1.019-1.030|
|T8|7|0.877-0.893-0.916|0.877-0.893-0.916|1.007-1.009-1.029|
|T9|6|0.973-0.999-1.006|0.973-0.999-1.006|1.008-1.012-1.020|

### (B) - Rol

|rol|n|ETABS/PROGRAM min-med-maks|ETABS/EL-TANIM min-med-maks|ETABS/YUZEY min-med-maks|
|---|---|---|---|---|
|emin-baskin|12|0.910-1.012-1.033|0.910-1.012-1.033|1.009-1.017-1.033|
|emin-yan|46|0.865-0.924-1.006|0.866-0.924-1.006|1.004-1.019-1.033|
|emin-yok|11|0.625-1.003-1.012|0.625-1.003-1.012|1.002-1.009-1.049|

(B) PROGRAM sutunu: ColCap 58 vaka; EL-TANIM VEKIL 11 vaka (ColCap e_min varyanti ETABS PMM kuvvetine ikinci e_min ekler; Critic tur 2 K1). Vekil siniflandirmada PROGRAM yerine kullanilir.

R biçimi - PMM tablosu farki: maks 0.00050 (n=69)
