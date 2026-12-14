# Drift-normalized A/B report. For every launch, each Realm row's mean is divided by the mean of the sqlite-net row
# of the same category and Rows in that same launch; A and B are then compared on those ratios (median over launches).
# Usage: abnorm.py <ab-folder>   (the folder ab.sh wrote, or one of raw/* here)
import csv, glob, os, sys, statistics, collections

root = sys.argv[1]
launches = collections.defaultdict(dict)  # (side, round) -> {(method, rows): mean_ms}
pairs = {}  # (method, rows) -> sqlite-net method of the same category (the next sqlite-net row with the same Rows)
paths = glob.glob(os.path.join(root, '*-[AB]-*/results/*Comparison-report.csv')) + glob.glob(os.path.join(root, '*-[AB]-*/*Comparison-report.csv'))
for path in sorted(paths):
    parts = path.split(os.sep)
    run = parts[-3] if parts[-2] == 'results' else parts[-2]
    _, side, rnd = run.rsplit('-', 2)
    pending = {}
    for r in csv.DictReader(open(path)):
        if not r.get('Mean [ns]'):
            continue
        rows = r.get('Rows', '')
        method = r['Method'].strip("'")
        launches[(side, int(rnd))][(method, rows)] = float(r['Mean [ns]'].replace(',', '')) / 1e6
        if method.startswith('Plugin.Maui.Realm'):
            pending[rows] = method
        elif method.startswith('sqlite-net') and rows in pending:
            pairs[(pending.pop(rows), rows)] = method


ratios = collections.defaultdict(lambda: collections.defaultdict(list))  # (method, rows) -> side -> [ratio]
raw = collections.defaultdict(lambda: collections.defaultdict(list))
for (side, _), means in sorted(launches.items()):
    for (method, rows), mean in means.items():
        raw[(method, rows)][side].append(mean)
        ref = pairs.get((method, rows))
        if ref and (ref, rows) in means:
            ratios[(method, rows)][side].append(mean / means[(ref, rows)])

print(f"{'method':48} {'rows':>6} {'A ms':>8} {'B ms':>8} {'raw B/A':>8} {'norm B/A':>9}  n")
for key in sorted(raw):
    method, rows = key
    a, b = raw[key]['A'], raw[key]['B']
    if not a or not b:
        continue
    ma, mb = statistics.median(a), statistics.median(b)
    line = f"{method[:48]:48} {rows:>6} {ma:8.3f} {mb:8.3f} {mb / ma:8.3f}"
    ra, rb = ratios[key]['A'], ratios[key]['B']
    if ra and rb:
        line += f" {statistics.median(rb) / statistics.median(ra):9.3f}"
    print(line + f"  {len(a)}/{len(b)}")
