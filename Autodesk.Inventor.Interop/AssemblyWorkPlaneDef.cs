// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyWorkPlaneDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The AssemblyWorkPlaneDef object allows you to access the information specific to work planes in an assembly.</summary>
[Guid("62F1DC23-FB86-4D0C-81B3-05BF2CD775F4")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface AssemblyWorkPlaneDef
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

  /// <summary>Property that returns the collection of constraints that are acting on the work plane. This returns all of the constraints, including those returned by the DefinitionConstraints property</summary>
  [DispId(100670465)]
  AssemblyConstraintsEnumerator Constraints { [DispId(100670465), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets all of the data defining an assembly work plane.</summary>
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
  [DispId(100670466)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.Interface)] out Point OriginPoint, [MarshalAs(UnmanagedType.Interface)] out UnitVector XAxis, [MarshalAs(UnmanagedType.Interface)] out UnitVector YAxis);

  /// <summary>Method that sets all of the data defining an assembly work plane.</summary>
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
  [DispId(100670467)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutData([MarshalAs(UnmanagedType.Interface), In] Point OriginPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector XAxis, [MarshalAs(UnmanagedType.Interface), In] UnitVector YAxis);

  /// <summary>Property that returns the origin point of the work plane.</summary>
  [DispId(100670468)]
  Point OriginPoint { [DispId(100670468), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the X-axis vector of the work plane.</summary>
  [DispId(100670469)]
  UnitVector XAxis { [DispId(100670469), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the Y-axis vector of the work plane.</summary>
  [DispId(100670470)]
  UnitVector YAxis { [DispId(100670470), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
