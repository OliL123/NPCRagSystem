"""Drive the engine in serve mode from a script: a test client and a reference for front ends.

Starts NPCRAGSystem.exe --serve (any free port), reads the port it prints, connects, and plays
the given lines, sending the next one each time the engine asks for input. Every event is
printed, one per line, as TYPE [style] text. Protocol: docs/design/engine_protocol.md.

    python tools/engine_client.py <path to NPCRAGSystem.exe> <file with one input per line> [extra engine args...]

Set NPCRAG_MODEL (or pass --model <name>) so the engine doesn't wait on its model picker.
"""
import json, socket, subprocess, sys, re

def main():
    exe, script = sys.argv[1], sys.argv[2]
    extra = sys.argv[3:]
    lines = [l.rstrip("\n") for l in open(script, encoding="utf-8")]
    sys.stdout.reconfigure(encoding="utf-8")

    engine = subprocess.Popen([exe, "--serve", "0", *extra], stdout=subprocess.PIPE, stderr=subprocess.STDOUT,
                              text=True, encoding="utf-8", errors="replace")
    port = None
    for out in engine.stdout:
        m = re.search(r"\[serve\] listening on 127\.0\.0\.1:(\d+)", out)
        if m:
            port = int(m.group(1))
            break
    if port is None:
        sys.exit("engine exited without listening")

    sock = socket.create_connection(("127.0.0.1", port))
    reader = sock.makefile("r", encoding="utf-8")
    speech = []
    for raw in reader:
        e = json.loads(raw)
        t = e["type"]
        if t == "speech":
            speech.append(e.get("text", ""))
            continue
        if t == "speech_end":
            print(f"SPEECH  {''.join(speech)}")
            speech = []
            continue
        if t in ("line", "write"):
            text = e.get("text", "")
            if text.strip():
                print(f"{t.upper():6}  [{e.get('style')}] {text.strip()}")
        elif t == "state":
            s = e["state"]
            tm = s["time"]
            where = (s.get("place") or {}).get("name", "?")
            opts = "; ".join(f"{o['number']}={o['kind']}:{o['label']}{'' if o.get('available', True) else ' (unavailable)'}"
                             for o in s.get("options", []))
            talk = s.get("talking")
            who = f" talking to {talk['label']}{' (known)' if talk.get('known') else ''}" if talk else ""
            print(f"STATE   {s['mode']} @ {where}, {tm['weekday']} day {tm['day']} {tm['hour']:02}:{tm['minute']:02}{who}"
                  + (f" | {opts}" if opts else "") + f" | journal {len(s.get('journal', []))}")
        elif t == "thinking":
            print(f"THINK   {'on' if e.get('on') else 'off'}")
        elif t == "input_request":
            nxt = lines.pop(0) if lines else "quit"
            print(f"INPUT > {nxt}")
            sock.sendall((json.dumps({"type": "input", "text": nxt}) + "\n").encode("utf-8"))
        else:
            print(f"{t.upper():6}  {json.dumps(e)}")
        if t == "bye":
            break
    sock.close()
    engine.wait(timeout=60)

if __name__ == "__main__":
    main()
