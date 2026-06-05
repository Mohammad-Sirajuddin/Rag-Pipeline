// Decompiled with JetBrains decompiler
// Type: Inventor.FixedWorkAxisDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Object that allows you to get and set the information that specifies a fixed work axis.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("28DD48C5-8D70-11D4-8DDE-0010B541CAA8")]
[ComImport]
public interface FixedWorkAxisDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent WorkAxis object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  WorkAxis Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that gets all of the data defining a fixed work axis.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Output object that defines the origin of the work axis.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Output object that defines the X-axis vector of the work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83892993)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetData([MarshalAs(UnmanagedType.Interface)] out Point OriginPoint, [MarshalAs(UnmanagedType.Interface)] out UnitVector Axis);

  /// <summary>Method that sets the data defining a fixed work axis.</summary>
  /// <param name="OriginPoint">
  ///     <summary>Input object that defines the origin of the work axis.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Input object that defines the X-axis vector of the work axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83892994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutData([MarshalAs(UnmanagedType.Interface), In] Point OriginPoint, [MarshalAs(UnmanagedType.Interface), In] UnitVector Axis);

  /// <summary>Property that indicates the origin point of the work axis.</summary>
  [DispId(83892995)]
  Point OriginPoint { [DispId(83892995), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the X-axis vector of the work plane.</summary>
  [DispId(83892996)]
  UnitVector Axis { [DispId(83892996), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
