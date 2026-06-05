// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEventsSink_OnPreSelectEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public delegate void UserInputEventsSink_OnPreSelectEventHandler(
  [MarshalAs(UnmanagedType.IDispatch), In, Out] ref object PreSelectEntity,
  out bool DoHighlight,
  [MarshalAs(UnmanagedType.Interface), In, Out] ref ObjectCollection MorePreSelectEntities,
  [In] SelectionDeviceEnum SelectionDevice,
  [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
  [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
  [MarshalAs(UnmanagedType.Interface), In] View View);
