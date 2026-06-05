// Decompiled with JetBrains decompiler
// Type: Inventor.CameraEventsSink_Event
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
[ComEventInterface(typeof (CameraEventsSink), typeof (CameraEventsSink_EventProvider))]
public interface CameraEventsSink_Event
{
  event CameraEventsSink_OnCameraChangeEventHandler OnCameraChange;

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void add_OnCameraChange([In] CameraEventsSink_OnCameraChangeEventHandler obj0);

  [MethodImpl(MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void remove_OnCameraChange([In] CameraEventsSink_OnCameraChangeEventHandler obj0);
}
