"""Original deterministic content builder and independent forward-rule verifier."""
import json, random, collections, pathlib, argparse
from itertools import permutations
ROOT=pathlib.Path(__file__).resolve().parents[1]
PATH=ROOT/'Assets/Games/WaterSort/Resources/levels.json'
def move(s,i,j,c):
    if not (0 <= i < len(s) and 0 <= j < len(s)): return None
    if i==j or not s[i] or len(s[j])>=c or (s[j] and s[i][-1]!=s[j][-1]): return None
    n=0
    for v in reversed(s[i]):
        if v!=s[i][-1]:break
        n+=1
    n=min(n,c-len(s[j])); r=list(s);r[i]=s[i][:-n];r[j]=s[j]+s[i][-n:];return tuple(r)
def solved(s,c):return all(not t or (len(t)==c and len(set(t))==1) for t in s)
def solve(s,c,limit=25000):
    key=lambda x:tuple(sorted(x)); q=collections.deque([(s,())]);seen={key(s)}
    while q:
        x,p=q.popleft()
        if solved(x,c):return p
        for i in range(len(x)):
            for j in range(len(x)):
                y=move(x,i,j,c)
                if y is None:continue
                k=key(y)
                if k in seen:continue
                if len(seen)>=limit:return None
                seen.add(k);q.append((y,p+((i,j),)))
    return None
def generate():
    rng=random.Random(20261207);levels=[];seen=set()
    # Random candidate layouts, accepted only with replayable forward solutions.
    for colors,count in [(2,10),(3,30),(4,60)]:
        attempts=0; target=len(levels)+count; batch=[]
        while len(levels)+len(batch)<target:
            attempts+=1
            if attempts>5000:raise RuntimeError('generation exhausted')
            a=[v for v in range(1,colors+1) for _ in range(4)];rng.shuffle(a)
            s=tuple(tuple(a[i:i+4]) for i in range(0,len(a),4))+((),())
            k=tuple(sorted(s))
            if k in seen or solved(s,4):continue
            p=solve(s,4)
            if not p:continue
            seen.add(k);batch.append({'capacity':4,'tubes':[{'colors':list(t)} for t in s],'solution':[{'from':i,'to':j} for i,j in p],'minimum_pours':len(p)})
        batch.sort(key=lambda x:x['minimum_pours']);levels.extend(batch)
    for i,l in enumerate(levels):l['id']=f'v1-{i+1:04d}'
    PATH.parent.mkdir(parents=True,exist_ok=True);PATH.write_text(json.dumps({'version':1,'seed':20261207,'levels':levels},indent=2)+'\n')
def require(condition, message):
    if not condition:
        raise ValueError(message)


def verify_catalog(data):
    require(isinstance(data, dict), "Catalog must be an object")
    version = data.get("version")
    require(type(version) is int and version == 1, "Unsupported catalog version")
    require(type(data.get("seed")) is int, "Catalog seed must be an integer")
    levels = data.get("levels")
    require(isinstance(levels, list) and levels, "Catalog must contain levels")

    seen = set()
    ids = set()
    for position, level in enumerate(levels, 1):
        require(isinstance(level, dict), f"Level {position} must be an object")
        level_id = level.get("id")
        require(isinstance(level_id, str) and level_id.strip() == level_id and level_id,
                f"Level {position} must have a stable ID")
        require(level_id not in ids, f"Duplicate level ID {level_id}")
        ids.add(level_id)

        capacity = level.get("capacity")
        require(type(capacity) is int and capacity == 4, f"{level_id}: expected capacity four")
        tubes = level.get("tubes")
        require(isinstance(tubes, list) and 3 <= len(tubes) <= 16,
                f"{level_id}: expected three to sixteen tubes")
        contents = []
        for tube in tubes:
            colors = tube.get("colors") if isinstance(tube, dict) else None
            require(isinstance(colors, list) and len(colors) in (0, capacity),
                    f"{level_id}: starting tubes must be full or empty")
            require(all(type(color) is int and color > 0 for color in colors),
                    f"{level_id}: color IDs must be positive integers")
            contents.append(tuple(colors))

        state = tuple(contents)
        require(sum(not tube for tube in state) == 2, f"{level_id}: expected two empty tubes")
        counts = collections.Counter(color for tube in state for color in tube)
        require(all(count == capacity for count in counts.values()),
                f"{level_id}: each color must total one tube")
        require(not solved(state, capacity), f"{level_id}: starting layout is solved")

        key = tuple(sorted(state))
        require(key not in seen, f"{level_id}: duplicate layout under tube permutation")
        seen.add(key)

        solution = level.get("solution")
        require(isinstance(solution, list) and solution, f"{level_id}: missing solution")
        minimum_pours = level.get("minimum_pours")
        require(type(minimum_pours) is int and minimum_pours == len(solution),
                f"{level_id}: minimum_pours must match stored solution length")
        for step, pour in enumerate(solution, 1):
            prefix = f"{level_id}: solution step {step}"
            require(isinstance(pour, dict), f"{prefix} must be an object")
            source, destination = pour.get("from"), pour.get("to")
            require(type(source) is int and type(destination) is int,
                    f"{prefix} must use integer tube indices")
            require(not solved(state, capacity), f"{prefix} follows a solved board")
            state = move(state, source, destination, capacity)
            require(state is not None, f"{prefix} is illegal")
        require(solved(state, capacity), f"{level_id}: solution does not solve the board")
    return len(ids)


def canonical_with_color_relabeling(state, colors):
    def relabel(order):
        labels = dict(zip(colors, order))
        return tuple(sorted(tuple(labels[color] for color in tube) for tube in state))

    return min(relabel(order) for order in permutations(range(len(colors))))


def report_difficulty(data):
    pours_by_colors = collections.defaultdict(collections.Counter)
    equivalents = collections.defaultdict(list)
    skipped = []
    for level in data["levels"]:
        state = [tube["colors"] for tube in level["tubes"]]
        colors = sorted({color for tube in state for color in tube})
        pours_by_colors[len(colors)][level["minimum_pours"]] += 1
        if len(colors) <= 6:
            key = canonical_with_color_relabeling(state, colors)
            equivalents[key].append(level["id"])
        else:
            skipped.append(level["id"])

    for color_count, counts in sorted(pours_by_colors.items()):
        print(f"{color_count} colors, minimum pours by level count: {dict(sorted(counts.items()))}")
    first_ten = ", ".join(f"{level['id']}={level['minimum_pours']}" for level in data["levels"][:10])
    print(f"First ten levels: {first_ten}")
    audited_count = len(data["levels"]) - len(skipped)
    print(f"Color-renaming audit: {len(equivalents)} distinct layouts across {audited_count} levels.")
    for ids in equivalents.values():
        if len(ids) > 1:
            print("Equivalent layouts: " + ", ".join(ids))
    if skipped:
        print("Color-renaming audit skipped boards with more than six colors: " + ", ".join(skipped))


def verify(audit=False):
    data = json.loads(PATH.read_text(encoding="utf-8"))
    count = verify_catalog(data)
    print(f"PASS: {count} unique tube-permutation layouts; all stored forward solutions replay "
          "to solved states.")
    if audit:
        report_difficulty(data)


if __name__=='__main__':
    parser = argparse.ArgumentParser()
    parser.add_argument("--generate", action="store_true")
    parser.add_argument("--audit", action="store_true", help="Show difficulty and color-renaming audit")
    args = parser.parse_args()
    if args.generate:
        if PATH.exists():
            parser.error("The accepted catalog already exists. Generate a separate candidate with python3 -m tools.append_levels.")
        generate()
    verify(audit=args.audit)
