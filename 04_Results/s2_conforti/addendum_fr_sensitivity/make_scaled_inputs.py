import csv,sys
src,dst,k=sys.argv[1],sys.argv[2],float(sys.argv[3])
rows=list(csv.reader(open(src)))
for r in rows[1:]:
    r[8]=repr(float(r[8])*k); r[9]=repr(float(r[9])*k)
csv.writer(open(dst,'w',newline='')).writerows(rows)
