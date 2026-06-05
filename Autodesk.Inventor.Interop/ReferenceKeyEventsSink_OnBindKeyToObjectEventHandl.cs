// Decompiled with JetBrains decompiler
// Type: Inventor.ReferenceKeyEventsSink_OnBindKeyToObjectEventHandler
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

[TypeLibType(TypeLibTypeFlags.FHidden)]
[ComVisible(false)]
public delegate void ReferenceKeyEventsSink_OnBindKeyToObjectEventHandler(
  [MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_UI1), In, Out] ref byte[] ReferenceKey,
  [MarshalAs(UnmanagedType.IDispatch), In] object Document,
  [MarshalAs(UnmanagedType.IDispatch), In, Out] ref object Object,
  out SolutionNatureEnum MatchType,
  [MarshalAs(UnmanagedType.Interface), In] NameValueMap Context,
  [In, Out] ref HandlingCodeEnum HandlingCode);
