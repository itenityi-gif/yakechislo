using System;
using System.Collections.Generic;
using System.Formats.Asn1;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace P32
{
    internal static class NativeMethods
    {
        [DllImport("user32.dll", CharSet=CharSet.Unicode)]
        internal static extern int MessageBox(IntPtr hwnd, string text, string caption, uint type);
    }
}
