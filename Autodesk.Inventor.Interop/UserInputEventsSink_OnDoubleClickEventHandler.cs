// Decompiled with JetBrains decompiler
// Type: Inventor.UserInputEventsSink_OnDoubleClickEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[ComVisible(false)]
[TypeLibType(TypeLibTypeFlags.FHidden)]
public delegate void UserInputEventsSink_OnDoubleClickEventHandler(
  [MarshalAs(UnmanagedType.Interface), In] ObjectsEnumerator SelectedEntities,
  [In] SelectionDeviceEnum SelectionDevice,
  [In] MouseButtonEnum Button,
  [In] ShiftStateEnum ShiftKeys,
  [MarshalAs(UnmanagedType.Interface), In] Point ModelPosition,
  [MarshalAs(UnmanagedType.Interface), In] Point2d ViewPosition,
  [MarshalAs(UnmanagedType.Interface), In] View View,
  [MarshalAs(UnmanagedType.Interface), In] NameValueMap AdditionalInfo,
  out HandlingCodeEnum HandlingCode);
