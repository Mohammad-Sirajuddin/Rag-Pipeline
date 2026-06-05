// Decompiled with JetBrains decompiler
// Type: Inventor.PanelBarEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (PanelBarEventsSink), typeof (PanelBarEventsSink_EventProvider))]
public interface PanelBarEventsSink_Event
{
  event PanelBarEventsSink_OnCommandBarSelectionEventHandler OnCommandBarSelection;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCommandBarSelection(
    [In] PanelBarEventsSink_OnCommandBarSelectionEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCommandBarSelection(
    [In] PanelBarEventsSink_OnCommandBarSelectionEventHandler obj0);
}
