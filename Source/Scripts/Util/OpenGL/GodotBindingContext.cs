using System;
using System.Runtime.InteropServices;
using OpenTK;

namespace ColorCode.Scripts.Util.OpenGL;

public class GodotBindingsContext : IBindingsContext
{
    private static readonly IntPtr OpenGlLibrary;
    
    static GodotBindingsContext()
    {
        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            OpenGlLibrary = LoadLibraryW("opengl32.dll");
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
        {
            OpenGlLibrary = dlopen("libGL.so.1", RtldNow);
            if (OpenGlLibrary == IntPtr.Zero)
                OpenGlLibrary = dlopen("libGL.so", RtldNow);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            OpenGlLibrary = dlopen("/System/Library/Frameworks/OpenGL.framework/OpenGL", RtldNow);
        }
    }

    public IntPtr GetProcAddress(string procName)
    {
        if (string.IsNullOrEmpty(procName))
            return IntPtr.Zero;

        IntPtr address = IntPtr.Zero;

        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
        {
            address = wglGetProcAddress(procName);
            
            if (address != IntPtr.Zero && 
                address != new IntPtr(1) && 
                address != new IntPtr(2) && 
                address != new IntPtr(3) && 
                address != new IntPtr(-1))
            {
                return address;
            }

            address = GetProcAddressWin(OpenGlLibrary, procName);
        }
        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
        {
            address = dlsym(OpenGlLibrary, procName);
        }

        return address;
    }

    #region Windows P/Invoke
    [DllImport("kernel32.dll", EntryPoint = "LoadLibraryW", CharSet = CharSet.Unicode, SetLastError = true)]
    private static extern IntPtr LoadLibraryW(string lpFileName);

    [DllImport("kernel32.dll", EntryPoint = "GetProcAddress", ExactSpelling = true, SetLastError = true)]
    private static extern IntPtr GetProcAddressWin(IntPtr hModule, string lpProcName);

    [DllImport("opengl32.dll", EntryPoint = "wglGetProcAddress", ExactSpelling = true, SetLastError = true)]
    private static extern IntPtr wglGetProcAddress(string lpszProc);
    #endregion

    #region Linux/Mac P/Invoke
    private const int RtldNow = 0x0002;

    [DllImport("libdl.so.2", EntryPoint = "dlopen")]
    private static extern IntPtr dlopen(string fileName, int flags);

    [DllImport("libdl.so.2", EntryPoint = "dlsym")]
    private static extern IntPtr dlsym(IntPtr handle, string symbol);
    #endregion
}