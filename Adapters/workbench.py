"""Offline paired player for trusted AssetContinuum motionCheck responses."""
import base64
import json
from pathlib import Path
from reviews import frames


def render(before, after):
    a, b = frames(before), frames(after)
    if a.keys() != b.keys():
        raise ValueError("Different clips or timestamps")

    def png(data):
        if not data.startswith(b"\x89PNG\r\n\x1a\n"):
            raise ValueError("Expected PNG")
        return "data:image/png;base64," + base64.b64encode(data).decode("ascii")

    clips = {}
    for key in sorted(a):
        name, t = key
        clips.setdefault(name, []).append([t, png(a[key]), png(b[key]), a[key] != b[key]])
    payload = json.dumps(list(clips.items()), allow_nan=False).replace("<", r"\u003c")
    return PAGE.replace("__DATA__", payload)


PAGE = """<!doctype html><html lang="en"><meta charset="utf-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<meta http-equiv="Content-Security-Policy" content="default-src 'none'; img-src data:; script-src 'unsafe-inline'; style-src 'unsafe-inline'">
<title>PoseSmith · Motion review</title>
<style>
body{color:#ecf5ff;background:#101723;font:16px system-ui;margin:4vw auto;width:min(94vw,1400px)}
h1{font-size:clamp(22px,3vw,36px);font-weight:550}small{color:#80dec6;letter-spacing:.14em}
section,nav{display:flex;gap:12px;align-items:center;flex-wrap:wrap}
figure{flex:1;margin:1em 0;min-width:260px}img{width:100%;display:block;margin-top:10px;border-radius:8px}
input{width:100%;accent-color:#80dec6}select,button{background:#20344a;color:inherit;padding:10px;border:1px solid #38506a;border-radius:6px;font:inherit}
button:hover{background:#315672}output{color:#80dec6;font-variant-numeric:tabular-nums}
</style>
<small>POSESMITH / LOCAL REVIEW</small><h1>Motion comparison</h1>
<nav><select id="clip" aria-label="Clip"></select><output id="stamp"></output></nav>
<section><figure>Original<img id="left" alt="Original"></figure>
<figure>Candidate<img id="right" alt="Candidate"></figure></section>
<input id="cursor" type="range" min="0" value="0" aria-label="Frame">
<nav><button id="back">Previous</button><button id="play">Play</button>
<button id="next">Next</button><select id="speed" aria-label="Speed">
<option value="1">1×</option><option value=".5">½×</option><option value=".25">¼×</option></select>
<button id="mark">Flag frame</button></nav><ol id="notes"></ol>
<script>
const data=__DATA__, el=id=>document.getElementById(id);
let rows,i=0,timer;
data.forEach(([name],j)=>el('clip').add(new Option(name,j)));
function show(k){
 i=(k+rows.length)%rows.length;
 const [t,a,b,changed]=rows[i];
 el('left').src=a;el('right').src=b;el('cursor').value=i;
 el('stamp').textContent=(i+1)+' / '+rows.length+' · '+t.toFixed(3)+' s · '+(changed?'Changed':'Identical bytes');
}
function stop(){clearTimeout(timer);timer=null;el('play').textContent='Play'}
function start(){
 el('play').textContent='Pause';
 const gap=i+1<rows.length?rows[i+1][0]-rows[i][0]:rows[1][0]-rows[0][0];
 timer=setTimeout(()=>{show(i+1);start()},1000*gap/Number(el('speed').value));
}
function select(){
 stop();rows=data[el('clip').selectedIndex][1];el('cursor').max=rows.length-1;
 el('play').disabled=rows.length<2;show(0);
}
el('clip').onchange=select;
el('cursor').oninput=e=>{stop();show(Number(e.target.value))};
el('back').onclick=()=>{stop();show(i-1)};
el('next').onclick=()=>{stop();show(i+1)};
el('play').onclick=()=>timer?stop():start();
el('mark').onclick=()=>{
 stop();const j=el('clip').selectedIndex,k=i,item=document.createElement('li'),btn=document.createElement('button');
 btn.textContent=data[j][0]+' · '+rows[k][0].toFixed(3)+' s';
 btn.onclick=()=>{el('clip').selectedIndex=j;select();show(k)};
 item.append(btn);el('notes').append(item);
};
select();
</script></html>"""


if __name__ == "__main__":
    import argparse
    parser = argparse.ArgumentParser(description=__doc__)
    for name in ("before", "after", "out"):
        parser.add_argument(name, type=Path)
    args = parser.parse_args()
    if args.out.suffix.lower() != ".html" or args.out.exists():
        parser.error("Use a new .html output path")
    page = render(*(json.loads(p.read_text(encoding="utf-8-sig")) for p in (args.before, args.after)))
    with args.out.open("x", encoding="utf-8") as stream:
        stream.write(page)
