<h1 align="center">Freefall for Windows</h1>

<p align="center"><strong>Preview desktop actions before you let AI click or type.</strong><br>
Windows 10/11 x64 &middot; Early preview &middot; <a href="LICENSE">MIT license</a></p>

<p align="center">
<a href="#quick-start">Quick start</a> &nbsp; / &nbsp;
<a href="#session-modes">Compare modes</a> &nbsp; / &nbsp;
<a href="#privacy-and-control">Privacy</a> &nbsp; / &nbsp;
<a href="https://github.com/veeda241/freefall-windows/issues/new">Report a bug</a>
</p>

<p align="center">
<a href="assets/windows-poster.png"><img src="assets/windows-poster.png" width="30%" alt="Freefall for Windows open-source preview poster"></a>
<a href="assets/windows-launcher.png"><img src="assets/windows-launcher.png" width="64%" alt="Windows launcher with Offline demo selected and the Run offline demo button"></a>
</p>

Freefall lets you try a scripted desktop task locally or ask Gemini to plan actions from a screenshot. Start with **Offline demo** to see how a session works without an API key. The Windows launcher accepts text tasks.

## Quick start

Build from source with [Git](https://git-scm.com/), [uv](https://docs.astral.sh/uv/), and .NET Framework 4.8. Open PowerShell on Windows x64.

```powershell
git clone https://github.com/veeda241/freefall-windows.git
cd freefall-windows
uv venv .buildenv --python 3.11
uv pip install --python .buildenv -r windows-build.txt -e .
.buildenv\Scripts\python.exe -m PyInstaller --noconfirm Engine.spec
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:dist\Engine\Freefall.exe WindowsDesktop.cs
.buildenv\Scripts\python.exe windows-notices.py
.\dist\Engine\Freefall.exe
```

1. Leave **Session** set to **Offline demo**. The model, key, and task fields are disabled for this mode.
2. Select **Run offline demo**. Freefall captures your display locally.
3. Review the simulated steps in the report. The text `hello from Freefall` appears in the plan without being typed into any app.

<details>
<summary><strong>Run the demo from PowerShell</strong></summary>

From the repository root after building, run

```powershell
.\dist\Engine\Engine.exe run --provider fake:demo --decider local --dry-run --text hi
```

Look for `mode=dry-run` and a final `done` step. The offline engine demo passed on Windows and the launcher opened.

</details>

<details>
<summary><strong>Where is the app? Can I move it?</strong></summary>

Open `dist\Engine\Freefall.exe` to launch it again. Move the entire `dist\Engine` folder together. The launcher needs `Engine.exe` and the bundled libraries alongside it.

</details>

## Session modes

| Session | What happens | Shares screenshots with Gemini | Status |
| --- | --- | --- | --- |
| **Offline demo** | Simulates a fixed sequence locally | No | Demo tested |
| **Gemini - plan only** | Previews actions without clicking or typing | Yes | Experimental, unverified |
| **Gemini - live control** | Can click and type after confirmation | Yes | Experimental, unverified |

<details>
<summary><strong>Try a Gemini plan without giving control</strong></summary>

Close sensitive content and open a blank Notepad window. Select **Gemini - plan only**, enter an available vision model ID, and supply your own API key in the launcher or via `GEMINI_API_KEY`. Try this task.

> Show me how you would type a shopping list in Notepad.

Select **Preview plan** and review the sharing prompt. API charges may apply. Never paste your key into the task field or an issue.

</details>

## Privacy and control

> [!WARNING]
> Gemini sessions send screenshots and task text to Google. Test live control in an isolated environment. Type `live` in the console only when ready. **Press Esc twice quickly to stop.** Closing the launcher alone leaves the engine running.

Launcher logs in `%LOCALAPPDATA%\FreefallPreview\runs` can contain private information. Review them before sharing.

## Contribute

[Open an issue](https://github.com/veeda241/freefall-windows/issues/new) with your Windows version, session mode, steps to reproduce, and expected result. Include dry-run results with pull requests.

Explore the [C# launcher](WindowsDesktop.cs), [Python engine](src/freefall), [PyInstaller configuration](Engine.spec), or [Windows build notes](WINDOWS-PREVIEW.txt).

## Credits and license

This independent Windows preview builds on [Freefall by walidboulanouar and contributors](https://github.com/walidboulanouar/freefall/tree/b015caacb838178b6cb7855e0b2e413e052725a5). The [original documentation](UPSTREAM.md) describes upstream apps and downloads.

[MIT licensed](LICENSE). Keep the copyright and permission notice with redistributed copies. Review bundled dependency licenses separately.
