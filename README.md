# Freefall for Windows

An independent Windows desktop preview based on [Freefall by walidboulanouar and contributors](https://github.com/walidboulanouar/freefall/tree/b015caacb838178b6cb7855e0b2e413e052725a5). The C# launcher runs the Python Windows backend and bundles it with PyInstaller.

## Build and run

On Windows x64 with .NET Framework 4.8 and [uv](https://docs.astral.sh/uv/), open PowerShell in the repository root.

```powershell
uv venv .buildenv --python 3.11
uv pip install --python .buildenv -r windows-build.txt -e .
.buildenv\Scripts\python.exe -m PyInstaller --noconfirm Engine.spec
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /out:dist\Engine\Freefall.exe WindowsDesktop.cs
.buildenv\Scripts\python.exe windows-notices.py
dist\Engine\Engine.exe run --provider fake:demo --decider local --dry-run --text hi
.\dist\Engine\Freefall.exe
```

Keep the entire dist/Engine directory together. Start with **Offline demo**. It captures the screen locally and simulates a fixed task without clicking or typing.

## Privacy and testing

The offline engine demo passed on Windows and the launcher opened. Gemini planning and live control are experimental and unverified. The launcher accepts text tasks only. Use your own Gemini API key. Gemini receives screenshots and task text, and usage may incur costs. Close sensitive content first. Local logs in `%LOCALAPPDATA%\FreefallPreview\runs` may contain private information.

Live mode can click and type after confirmation. Test in an isolated environment. Press Esc twice quickly to stop. Closing the launcher alone does not stop the engine.

## Contributing

Open an issue or pull request with reproduction steps and your Windows version. Remove sensitive data from reports. Please include dry-run test results with changes.

## License and attribution

[MIT](LICENSE). Preserve the copyright and permission notice when redistributing. Check bundled dependency licenses separately. See [Windows notes](WINDOWS-PREVIEW.txt) and the [original project documentation](UPSTREAM.md). Upstream download links refer to the original project.
