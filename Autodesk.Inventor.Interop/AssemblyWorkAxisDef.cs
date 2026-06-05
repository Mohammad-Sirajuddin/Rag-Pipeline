// Decompiled with JetBrains decompiler
// Type: Inventor.AssemblyWorkAxisDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The AssemblyWorkAxisDef object allows you to get and set the information that specifies a fixed work axis.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F9885CB4-7B68-45E3-953F-B287BE1C6FAF")]
[ComImport]
public interface AssemblyWorkAxisDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkAxis Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the collection of constraints that are acting on the work axis. This returns all of the constraints, including those returned by the DefinitionConstraints property.</summary>
  [DispId(100670721)]
  AssemblyConstraintsEnumerator Constraints { [DispId(100670721), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets all of the data defining an assembly work axis.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Output object that defines the origin of the work axis.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Output object that defines the X-axis vector of the work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(100670722)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.Interface)] out Point OriginPoint, [MarshalAs(UnmanagedType.Interface)] out UnitVector Axis);

  /// <summary>Method that sets all of the data defining an assembly work axis.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Input object that defines the origin of the work axis.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input object that defines the X-axis vector of the work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(100670723)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutData([MarshalAs(UnmanagedType.Interface), In] Point OriginPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector Axis);

  /// <summary>Property that returns the origin point of the work axis.</summary>
  [DispId(100670724)]
  Point OriginPoint { [DispId(100670724), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the X-axis vector of the work axis.</summary>
  [DispId(100670725)]
  UnitVector Axis { [DispId(100670725), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
