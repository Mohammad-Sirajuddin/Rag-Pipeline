// Decompiled with JetBrains decompiler
// Type: Inventor.ClientBrowserNodeDefinitionSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComEventInterface(typeof (ClientBrowserNodeDefinitionSink), typeof (ClientBrowserNodeDefinitionSink_EventProvider))]
[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public interface ClientBrowserNodeDefinitionSink_Event
{
  event ClientBrowserNodeDefinitionSink_OnActivateEventHandler OnActivate;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnActivate(
    [In] ClientBrowserNodeDefinitionSink_OnActivateEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnActivate(
    [In] ClientBrowserNodeDefinitionSink_OnActivateEventHandler obj0);

  event ClientBrowserNodeDefinitionSink_OnGetDisplayObjectsEventHandler OnGetDisplayObjects;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnGetDisplayObjects(
    [In] ClientBrowserNodeDefinitionSink_OnGetDisplayObjectsEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnGetDisplayObjects(
    [In] ClientBrowserNodeDefinitionSink_OnGetDisplayObjectsEventHandler obj0);

  event ClientBrowserNodeDefinitionSink_OnLabelEditEventHandler OnLabelEdit;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnLabelEdit(
    [In] ClientBrowserNodeDefinitionSink_OnLabelEditEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnLabelEdit(
    [In] ClientBrowserNodeDefinitionSink_OnLabelEditEventHandler obj0);
}
