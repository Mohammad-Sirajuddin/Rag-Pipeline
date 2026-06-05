// Decompiled with JetBrains decompiler
// Type: Inventor._VbaApplicationClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FAppObject | TypeLibTypeFlags.FPreDeclId | TypeLibTypeFlags.FHidden)]
[Guid("AB36A045-09FE-4A67-8637-E08CC2735092")]
[ComSourceInterfaces("Inventor._VbaImplementationEvents\0\0")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class _VbaApplicationClass : VbaApplication, _VbaApplication, _VbaImplementationEvents_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern _VbaApplicationClass();

  [DispId(50334209 /*0x03000A01*/)]
  public virtual extern Application ThisApplication { [DispId(50334209 /*0x03000A01*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  [DispId(50334210 /*0x03000A02*/)]
  public virtual extern InventorServer ThisServer { [DispId(50334210 /*0x03000A02*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
