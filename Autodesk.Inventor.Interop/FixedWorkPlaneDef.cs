// Decompiled with JetBrains decompiler
// Type: Inventor.FixedWorkPlaneDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a fixed work plane.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("2C16786F-83FF-11D4-8DDB-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface FixedWorkPlaneDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent WorkPlane object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkPlane Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets all of the data defining a fixed work plane.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Output object that defines the origin of the work plane.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Output object that defines the X-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Output object that defines the Y-axis vector of the work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83890433)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.Interface)] out Point OriginPoint, [MarshalAs(UnmanagedType.Interface)] out UnitVector XAxis, [MarshalAs(UnmanagedType.Interface)] out UnitVector YAxis);

  /// <summary>Method that redefines the origin point, x, and y axes of the work plane.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Input object that defines the origin of the work plane.</summary>
  /// </param>
  /// <param name="XAxis">
  ///     <summary>Input object that defines the X-axis vector of the work plane.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Input object that defines the Y-axis vector of the work plane.</summary>
  /// </param>
  /// <returns />
  [DispId(83890434)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutData([MarshalAs(UnmanagedType.Interface), In] Point OriginPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector XAxis, [MarshalAs(UnmanagedType.Interface), In] UnitVector YAxis);

  /// <summary>Property that returns the origin point of the work plane.</summary>
  [DispId(83890435)]
  Point OriginPoint { [DispId(83890435), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the X-axis vector of the work plane.</summary>
  [DispId(83890436)]
  UnitVector XAxis { [DispId(83890436), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Y-axis vector of the work plane.</summary>
  [DispId(83890437)]
  UnitVector YAxis { [DispId(83890437), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
