// Decompiled with JetBrains decompiler
// Type: Inventor.StyleEventsClass
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[DefaultMember("Type")]
[ComSourceInterfaces("Inventor.StyleEventsSink\0\0")]
[Guid("4732A4F0-D435-4F10-8548-4DBE68276D58")]
[ClassInterface(ClassInterfaceType.None)]
[ComImport]
public class StyleEventsClass : StyleEventsObject, StyleEvents, StyleEventsSink_Event
{
  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  internal extern StyleEventsClass();

  [DispId(0)]
  public virtual extern ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(2130706434 /*0x7F000002*/)]
  public virtual extern object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(2130706433 /*0x7F000001*/)]
  public virtual extern object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnDelete([In] StyleEventsSink_OnDeleteEventHandler obj0);

  public virtual extern event StyleEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnDelete([In] StyleEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnNewStyle([In] StyleEventsSink_OnNewStyleEventHandler obj0);

  public virtual extern event StyleEventsSink_OnNewStyleEventHandler OnNewStyle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnNewStyle([In] StyleEventsSink_OnNewStyleEventHandler obj0);

  public virtual extern event StyleEventsSink_OnActivateStyleEventHandler OnActivateStyle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnActivateStyle([In] StyleEventsSink_OnActivateStyleEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnActivateStyle([In] StyleEventsSink_OnActivateStyleEventHandler obj0);

  public virtual extern event StyleEventsSink_OnStyleChangeEventHandler OnStyleChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnStyleChange([In] StyleEventsSink_OnStyleChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnStyleChange([In] StyleEventsSink_OnStyleChangeEventHandler obj0);

  public virtual extern event StyleEventsSink_OnMigrateStyleLibraryEventHandler OnMigrateStyleLibrary;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void add_OnMigrateStyleLibrary(
    [In] StyleEventsSink_OnMigrateStyleLibraryEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  public virtual extern void remove_OnMigrateStyleLibrary(
    [In] StyleEventsSink_OnMigrateStyleLibraryEventHandler obj0);
}
