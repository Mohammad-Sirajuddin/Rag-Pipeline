// Decompiled with JetBrains decompiler
// Type: Inventor.DebugInstrumentationSink
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F6F3355B-6984-11D5-8DF3-0010B541CAA8")]
[ComImport]
public interface DebugInstrumentationSink
{
  [DispId(50367361)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ObjectCreated([In] int Cookie);

  [DispId(50367362)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ObjectDestroyed([In] int Cookie);

  [DispId(50367363)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ObjectAddRefd([In] int Cookie, [In] int ToReferenceCount);

  [DispId(50367364)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ObjectReleased([In] int Cookie, [In] int ToReferenceCount);

  [DispId(50367365)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ObjectQueryInterfaced([In] int Cookie, [MarshalAs(UnmanagedType.BStr), In] string InterfaceIID, [In] bool Successful);

  [DispId(50367366)]
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void OnMemberInvoke([In] int Cookie, [MarshalAs(UnmanagedType.BStr), In] string MemberName, [In] EventTimingEnum BeforeOrAfter, [In] int Result);
}
