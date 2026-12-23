// CSC.Barra.exe: applies the appearance of the Windows 11 taskbar through ExplorerTAP.dll, from TranslucentTB.
// Copyright (C) 2026 CSC Customs
//
// This program is free software: you can redistribute it and/or modify it under the terms of the
// GNU General Public License as published by the Free Software Foundation, version 3.
// This program is distributed in the hope that it will be useful, but WITHOUT ANY WARRANTY.
// See the GNU General Public License in LICENSE.md.
//
// One command per line on the standard input, one HRESULT per line on the standard output.
//   connect <hwnd>              look <hwnd> <brush> <abgr>      blur <hwnd> <abgr> <amount>
//   default <hwnd>              border <hwnd> <0|1>             restore
// The taskbar returns to the Windows default when the input ends or this process dies.
using System;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;

[assembly: AssemblyTitle("CSC Customs - barra de tarefas")]
[assembly: AssemblyProduct("CSC Customs")]
[assembly: AssemblyDescription("GPLv3. Usa ExplorerTAP.dll, do TranslucentTB.")]
[assembly: AssemblyVersion("1.0.0.0")]

static class Host {
    // ITaskbarAppearanceService.idl of TranslucentTB 2026.4 (vtable order).
    [ComImport, Guid("5bcf9150-c28a-4ef2-913c-4c3ea2f5ead0"), InterfaceType(ComInterfaceType.InterfaceIsIUnknown)]
    interface IAppearance {
        void SetTaskbarAppearance(IntPtr bar, int brush, uint abgr);
        void SetTaskbarBlur(IntPtr bar, uint abgr, float amount);
        void ReturnTaskbarToDefaultAppearance(IntPtr bar);
        void SetTaskbarBorderVisibility(IntPtr bar, int visible);
        void RestoreAllTaskbarsToDefault();
        void RestoreAllTaskbarsToDefaultWhenProcessDies(uint pid);
    }
    [DefaultDllImportSearchPaths(DllImportSearchPath.AssemblyDirectory | DllImportSearchPath.System32)]
    [DllImport("ExplorerTAP.dll", ExactSpelling = true)]
    static extern int InjectExplorerTAP(IntPtr bar, ref Guid iid, [MarshalAs(UnmanagedType.Interface)] out IAppearance service);

    static IAppearance service;

    [STAThread]
    static void Main() {
        string line;
        var input = Console.In;
        var output = Console.Out;
        while ((line = input.ReadLine()) != null) {
            int result = 0;
            try { Run(line.TrimStart('\uFEFF', '\u00EF', '\u00BB', '\u00BF').Split(' ')); }
            catch (Exception error) {
                result = Marshal.GetHRForException(error);
                if (result >= 0) result = unchecked((int)0x80004005);
            }
            output.WriteLine(result.ToString(CultureInfo.InvariantCulture));
            output.Flush();
        }
        try { if (service != null) service.RestoreAllTaskbarsToDefault(); }
        catch (Exception) { }
    }

    static void Run(string[] part) {
        var bar = part.Length > 1 ? new IntPtr(Int64.Parse(part[1], CultureInfo.InvariantCulture)) : IntPtr.Zero;
        if (part[0] == "connect") {
            service = null;
            var iid = typeof(IAppearance).GUID;
            IAppearance next;
            Marshal.ThrowExceptionForHR(InjectExplorerTAP(bar, ref iid, out next));
            if (next == null) throw new InvalidOperationException();
            using (var self = Process.GetCurrentProcess()) next.RestoreAllTaskbarsToDefaultWhenProcessDies((uint)self.Id);
            service = next;
            return;
        }
        if (service == null) throw new InvalidOperationException();
        switch (part[0]) {
            case "look": service.SetTaskbarAppearance(bar, Int32.Parse(part[2], CultureInfo.InvariantCulture), UInt32.Parse(part[3], CultureInfo.InvariantCulture)); break;
            case "blur": service.SetTaskbarBlur(bar, UInt32.Parse(part[2], CultureInfo.InvariantCulture), Single.Parse(part[3], CultureInfo.InvariantCulture)); break;
            case "default": service.ReturnTaskbarToDefaultAppearance(bar); break;
            case "border": service.SetTaskbarBorderVisibility(bar, part[2] == "1" ? 1 : 0); break;
            case "restore": service.RestoreAllTaskbarsToDefault(); break;
            default: throw new ArgumentException();
        }
    }
}