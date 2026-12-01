# Engine protocol: running the game behind a front end (Unity)

Status: **built 2026-11-30** (protocol version 1). Code: `Game/IO/NetworkGameView.cs`,
`Game/IO/IGameView.cs`. Test client: `tools/engine_client.py`. Tests: `tests/.../NetworkTests.cs`.

## The idea

The engine is a .NET 8 program and Unity runs its own older C# runtime, so Unity can't load the
engine directly. Instead the engine runs as a background process on the player's machine and
Unity is the window: it shows what the engine sends and sends back what the player types. The
engine is unchanged by this; the console is just another front end on the same interface
(`IGameView`).

```
Unity (the window)  ⇄  local socket, 127.0.0.1 only  ⇄  NPCRAGSystem.exe --serve  ⇄  Ollama (this PC or a host PC)
```

## Launching

```
NPCRAGSystem.exe --serve [port] [--model <name>] [--ollama <url>] [--dev]
```

- `--serve 0` (or no port) picks a free port and prints it on stdout:
  `[serve] listening on 127.0.0.1:52344`. The launcher reads that line, then connects.
  `--serve 47500` uses that port.
- The engine waits for one connection before it starts the game. It listens on 127.0.0.1 only:
  nothing off the machine can connect.
- **Model:** headless, nobody can answer the console model picker, so the model comes from
  `--model`, else `NPCRAG_MODEL`, else `"model"` in `Data/settings.json`, else `hermes-npc:latest`.
- **Model server:** `--ollama`, else `NPCRAG_OLLAMA_URL`, else `"ollama_url"` in `Data/settings.json`,
  else this machine. This is how a tester plays against a host PC.
- Startup messages (loading, model) still go to stdout; everything the player should see goes
  over the socket.

## Messages

One JSON object per line (UTF-8, `\n`), both ways. Fields a message doesn't use are left out.

**Engine → front end**

| type | fields | meaning |
|---|---|---|
| `hello` | `protocol` | sent on connect; check the version |
| `line` | `style`, `text` | a whole line of text (`text` may be empty: a blank line) |
| `write` | `style`, `text` | text with no line break after it (prompts, a speaker's name before their speech) |
| `speech` | `text`, `actions` | the next piece of an NPC's reply as it streams. Text in `*asterisks*` is physical action; `actions: true` means style it as such |
| `speech_end` | | the reply is complete |
| `thinking` | `on` | the NPC is thinking (`true`) / has started speaking or given up (`false`) |
| `input_request` | | the engine is waiting for the player's next line |
| `state` | `state` | the current situation as data (below): sent with every location view and every conversation turn |
| `bye` | | the game has ended (saved); the engine exits |

**Front end → engine**

| type | fields | meaning |
|---|---|---|
| `input` | `text` | what the player typed (a menu number, a command, or a line of dialogue; empty = stay silent) |

Anything else is ignored. If the front end disconnects, the engine treats it as `quit`: it saves
and exits. Lines sent before disconnecting are still played.

## State

Sent alongside the text, so a front end can draw panels and buttons instead of (or as well as) a
text log. Field names are snake_case.

```json
{"type":"state","state":{
  "mode":"location",
  "time":{"day":1,"hour":8,"minute":0,"weekday":"Monday","weather":"mild and overcast"},
  "place":{"id":"sleeping_hound_bar","name":"The Sleeping Hound","description":"The bar is quiet at this hour..."},
  "options":[
    {"number":1,"kind":"pet","label":"Pet Motte","id":"motte","available":true},
    {"number":2,"kind":"person","label":"A heavy-set man","id":"corin_maret","available":true},
    {"number":5,"kind":"exit","label":"The Kitchen (nearby)","id":"sleeping_hound_kitchen","available":true}
  ],
  "journal":[]
}}
```

- **`mode`**: `location` (the menu is live) or `conversation` (talking; `options` is empty and
  `talking` says to whom: `{"id":…,"label":"a lean, weathered day-labourer","known":false}`).
- **`options`**: every choice on the location menu. **To pick one, send its `number` as input**,
  exactly as typing it would. `kind` is `person`, `exit`, `knock`, `happening` or `pet`.
  `available: false` marks a closed place or a locked way (shown, not enterable).
- **`id`** on a person is their NPC id, so a front end can pick a portrait. **Never display it**:
  for someone the player hasn't met, the `label` is all the player knows.
- **`journal`**: everything the player has noted so far (`day`, `text`, `source`).
- Typed commands (`look`, `time`, `journal`, `leave`, free-text dialogue) work as before.

## Styles

What a line *is*, so the front end can present it however it likes. The console's colour is
given for reference.

| style | used for | console |
|---|---|---|
| `Plain` | ordinary text, menu items, NPC dialogue prefixes' following text | default |
| `Dim` | flavour text, location descriptions, narration asides | dark grey |
| `Dev` | dev-mode logs (`[people]`, `[memory]`, `[gossip]`); only appear with `--dev`; hide or show in a debug panel | dark grey |
| `Note` | informational notices | cyan |
| `Warn` | something the player should notice went wrong | yellow |
| `Error` | an error the player sees | red |
| `Prompt` | the input prompt (`> `, `You: `) | cyan |
| `Speaker` | a speaker's name before their speech; conversation banners | dark yellow |
| `Heading` | a location heading (place, day, time, weather) | dark yellow |
| `Discovery` | "You've met…", "Noted in your journal" | green |
| `Exit` | a way out of the current location | green |
| `Door` | a home you can knock at | dark cyan |
| `Time` | the clock as time passes | default |
| `DevWarn`, `DevNote`, `Debug` | developer diagnostics | dark yellow / dark cyan / default |

New styles may be added in later protocol versions; treat an unknown one as `Plain`.

## A typical exchange

```
← {"type":"hello","protocol":1}
← {"type":"line","style":"Heading","text":"\n── The Sleeping Hound ── Day 1, 08:00 — mild and overcast"}
← {"type":"line","style":"Plain","text":"  2. A heavy-set man"}
← {"type":"write","style":"Prompt","text":"> "}
← {"type":"input_request"}
→ {"type":"input","text":"talk keld"}
← {"type":"line","style":"Speaker","text":"--- Speaking with someone ---"}
← {"type":"write","style":"Prompt","text":"You: "}
← {"type":"input_request"}
→ {"type":"input","text":"Morning. What do you do for work?"}
← {"type":"write","style":"Speaker","text":"\n???: "}
← {"type":"thinking","on":true}
← {"type":"thinking","on":false}
← {"type":"speech","text":"*Pauses, glancing up slightly.* ","actions":true}
← {"type":"speech","text":"I'm a mason. Day labour, mostly.","actions":true}
← {"type":"speech_end"}
→ {"type":"input","text":"quit"}
← {"type":"bye"}
```

(From a real run, trimmed. Texts keep the console's leading `\n` and spacing; a front end can
trim them.)

## A Unity client, in outline

Unity's own networking is enough; no plugins. The socket is read on a background thread and
messages are handed to the main thread, because Unity objects can only be touched there.

```csharp
using System;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using UnityEngine;

[Serializable] public class EngineEvent { public string type; public string style; public string text; public bool actions; public bool on; public int protocol; }
[Serializable] class InputMsg { public string type = "input"; public string text; }

public class EngineConnection : MonoBehaviour
{
    public event Action<EngineEvent> OnEvent;            // the UI subscribes to this
    readonly ConcurrentQueue<EngineEvent> _inbox = new ConcurrentQueue<EngineEvent>();
    Process _engine; TcpClient _tcp; StreamWriter _out;

    void Start()
    {
        // The engine ships inside the build, e.g. StreamingAssets/Engine/NPCRAGSystem.exe.
        var exe = Path.Combine(Application.streamingAssetsPath, "Engine", "NPCRAGSystem.exe");
        _engine = Process.Start(new ProcessStartInfo(exe, "--serve 0")
            { UseShellExecute = false, RedirectStandardOutput = true, CreateNoWindow = true });
        new Thread(Connect) { IsBackground = true }.Start();
    }

    void Connect()
    {
        string line; int port = 0;
        while ((line = _engine.StandardOutput.ReadLine()) != null)   // wait for the port
        {
            var i = line.IndexOf("[serve] listening on 127.0.0.1:");
            if (i >= 0) { port = int.Parse(line.Substring(line.LastIndexOf(':') + 1)); break; }
        }
        _tcp = new TcpClient("127.0.0.1", port);
        var stream = _tcp.GetStream();
        _out = new StreamWriter(stream, new UTF8Encoding(false)) { AutoFlush = true, NewLine = "\n" };
        var reader = new StreamReader(stream, new UTF8Encoding(false));
        while ((line = reader.ReadLine()) != null)
            _inbox.Enqueue(JsonUtility.FromJson<EngineEvent>(line));
    }

    void Update()   // main thread: hand events to the UI
    {
        while (_inbox.TryDequeue(out var e)) OnEvent?.Invoke(e);
    }

    public void Send(string playerText) =>
        _out?.WriteLine(JsonUtility.ToJson(new InputMsg { text = playerText }));

    void OnApplicationQuit()
    {
        Send("quit");                       // the engine saves, sends bye, exits
        if (!_engine.WaitForExit(5000)) _engine.Kill();
    }
}
```

The UI then needs, at minimum: a scrolling text panel (append `line`/`write`, styled by `style`),
the NPC's reply appearing as `speech` arrives (with `*actions*` styled), a "…" while `thinking`
is on, and an input box that is enabled on `input_request` and calls `Send`.

## Packaging for testers

- Publish the engine self-contained so testers don't need .NET installed:
  `dotnet publish -c Release -r win-x64 --self-contained` and copy the output folder
  (including `Data/`) into the Unity build's `StreamingAssets/Engine/`.
- Testers still need a model: Ollama on their own machine, or `ollama_url` in
  `Data/settings.json` pointed at a host PC over a private network (see the playtest notes:
  Tailscale; never expose Ollama to the open internet).

## Not yet

- One front end per engine process; no reconnect (a dropped connection ends the game, saved).
- Two sub-menus still arrive as text only: the people inside a happening ("check out the hiring
  crowd") and the numbered list after `move`. Knock options carry no id yet.
- The people board (who's who) isn't built yet; when it is, it joins the state.
