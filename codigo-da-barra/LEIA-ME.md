# CSC.Barra.exe

Programa separado, sob a **GNU GPL v3**, que aplica a aparência da barra de tarefas do Windows 11 usando a `ExplorerTAP.dll` do TranslucentTB. O CSC Customs envia comandos de texto para ele, um por linha. A lista de comandos está no começo de `Host.cs`.

## Compilar

No PowerShell, nesta pasta:

```powershell
& "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /target:winexe /platform:x64 /optimize+ /codepage:65001 /out:CSC.Barra.exe Host.cs
```

Deixe `CSC.Barra.exe` na mesma pasta de `ExplorerTAP.dll`.

## ExplorerTAP.dll

Vem do TranslucentTB 2026.4, sem alterações. Código correspondente:
https://github.com/TranslucentTB/TranslucentTB/tree/62276f0d1b43be03ada0ae90063f2cb95a74c2f3
