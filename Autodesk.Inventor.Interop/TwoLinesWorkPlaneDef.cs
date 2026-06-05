// Decompiled with JetBrains decompiler
// Type: Inventor.TwoLinesWorkPlaneDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a work plane defined by two lines.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("46785C41-7F4A-11D4-8DDB-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TwoLinesWorkPlaneDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent WorkPlane object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkPlane Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets all of the data defining a work planed defined by a two lines. Line1 defines the X-axis.</summary>
  /// <param name="Line1">
  ///     <summary>Output object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <param name="Line2">
  ///     <summary>Output object that represents a line. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  /// </param>
  /// <returns />
  [DispId(83888385 /*0x05000901*/)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.IDispatch)] out object Line1, [MarshalAs(UnmanagedType.IDispatch)] out object Line2);

  /// <summary>Property that returns the first line of the two line defined work plane. This line defines the X-axis of the work plane. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  [DispId(83888387 /*0x05000903*/)]
  object Line1 { [DispId(83888387 /*0x05000903*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the second line of the two line defined work plane. This object can be a linear Edge, WorkAxis, or SketchLine object.</summary>
  [DispId(83888388 /*0x05000904*/)]
  object Line2 { [DispId(83888388 /*0x05000904*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }
}
