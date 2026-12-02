# -*- coding: utf-8 -*-
import json

path = r"F:\Myself\Projects\tiaozhanxiaochu\extracted\22\packages\home\resources\components\home-page\HomePage-b576e.lh"
data = json.load(open(path, encoding="utf-8"))

def brief(n):
    keep = {}
    for k, v in n.items():
        if k == "_$child":
            continue
        if isinstance(v, (str, int, float, bool)) or v is None:
            keep[k] = v
    return keep

def walk(n, depth=0):
    if not isinstance(n, dict):
        return
    name = n.get("name", "")
    t = n.get("_$type", "")
    print("  " * depth + f"{t} {name}")
    info = brief(n)
    interesting = ("x", "y", "width", "height", "anchorX", "anchorY", "src", "text", "fontSize", "color", "align", "visible", "scaleX", "scaleY")
    parts = []
    for k in interesting:
        if k in info:
            parts.append(f"{k}={info[k]}")
    if parts:
        print("  " * depth + "  " + ", ".join(parts))
    for c in n.get("_$child") or []:
        walk(c, depth + 1)

start = None

def find(n, name):
    if isinstance(n, dict):
        if n.get("name") == name:
            return n
        for c in n.get("_$child") or []:
            found = find(c, name)
            if found:
                return found
    return None

start = find(data, "StartButton")
print("\n==== RAW StartButton ====")
print(json.dumps(start, ensure_ascii=False, indent=2)[:6000])

js = open(r"F:\Myself\Projects\tiaozhanxiaochu\extracted\22\packages\code-home-page\game.js", encoding="utf-8", errors="ignore").read()
out = open(r"F:\Myself\Projects\see_who_pulls_faster\Tools\TiaoZhanXiaoChu\_start_snip.txt", "w", encoding="utf-8")
for needle in ("refreshStartCostVisibility(){", "refreshStartCostVisibility(", "getStartText()"):
    i = js.find(needle)
    out.write("\nNEEDLE %s %s\n" % (needle, i))
    if i >= 0:
        out.write(js[i:i + 900])
        out.write("\n")
out.close()

# print only nodes whose name or descendant mentions start / heart / level
keys = ("start", "heart", "level", "strat", "play", "button", "cost", "stamina")

def relevant(n):
    blob = json.dumps(n, ensure_ascii=False).lower()
    return any(k in blob for k in keys)

for c in data.get("_$child") or []:
    name = c.get("name", "")
    if relevant(c):
        print("\n====", name)
        walk(c)
