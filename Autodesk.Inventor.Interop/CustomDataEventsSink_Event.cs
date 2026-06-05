// Decompiled with JetBrains decompiler
// Type: Inventor.CustomDataEventsSink_Event
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComEventInterface(typeof (CustomDataEventsSink), typeof (CustomDataEventsSink_EventProvider))]
[ComVisible(false)]
public interface CustomDataEventsSink_Event
{
  event CustomDataEventsSink_OnRequestCustomDataEventHandler OnRequestCustomData;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnRequestCustomData(
    [In] CustomDataEventsSink_OnRequestCustomDataEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnRequestCustomData(
    [In] CustomDataEventsSink_OnRequestCustomDataEventHandler obj0);

  event CustomDataEventsSink_OnExecuteCustomActionEventHandler OnExecuteCustomAction;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnExecuteCustomAction(
    [In] CustomDataEventsSink_OnExecuteCustomActionEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnExecuteCustomAction(
    [In] CustomDataEventsSink_OnExecuteCustomActionEventHandler obj0);
}
