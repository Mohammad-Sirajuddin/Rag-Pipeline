// Decompiled with JetBrains decompiler
// Type: Inventor.StyleEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
[ComEventInterface(typeof (StyleEventsSink), typeof (StyleEventsSink_EventProvider))]
public interface StyleEventsSink_Event
{
  event StyleEventsSink_OnDeleteEventHandler OnDelete;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnDelete([In] StyleEventsSink_OnDeleteEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnDelete([In] StyleEventsSink_OnDeleteEventHandler obj0);

  event StyleEventsSink_OnNewStyleEventHandler OnNewStyle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnNewStyle([In] StyleEventsSink_OnNewStyleEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnNewStyle([In] StyleEventsSink_OnNewStyleEventHandler obj0);

  event StyleEventsSink_OnActivateStyleEventHandler OnActivateStyle;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivateStyle([In] StyleEventsSink_OnActivateStyleEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivateStyle([In] StyleEventsSink_OnActivateStyleEventHandler obj0);

  event StyleEventsSink_OnStyleChangeEventHandler OnStyleChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnStyleChange([In] StyleEventsSink_OnStyleChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnStyleChange([In] StyleEventsSink_OnStyleChangeEventHandler obj0);

  event StyleEventsSink_OnMigrateStyleLibraryEventHandler OnMigrateStyleLibrary;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnMigrateStyleLibrary(
    [In] StyleEventsSink_OnMigrateStyleLibraryEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnMigrateStyleLibrary(
    [In] StyleEventsSink_OnMigrateStyleLibraryEventHandler obj0);
}
