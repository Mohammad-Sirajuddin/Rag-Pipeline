// Decompiled with JetBrains decompiler
// Type: Inventor.BSplineCurveDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The BSplineCurveDefinition object is a transient object. It is a convenient way to define a spline, perhaps to then create a BSplineCurve object. For more information, see the Transient Geometry overview.</summary>
[Guid("30630D32-6807-4D69-8E77-224FD90A21BF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface BSplineCurveDefinition
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the FitMethod setting.</summary>
  [DispId(67130625)]
  SplineFitMethodEnum FitMethod { [DispId(67130625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130625), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that adds point and its corresponding weight and tangent information to the definition.</summary>
  /// <param name="Point">
  ///     <summary>Input object that specifies the point.</summary>
  /// </param>
  /// <param name="Weight">
  ///     <summary>Optional input double that specifies the weight for the input point. If not specified, a default value of 1 is used.</summary>
  /// </param>
  /// <param name="Tangent">
  ///     <summary>Optional input UnitVector object that defines the tangent of the BSpline curve at this point.</summary>
  /// </param>
  /// <returns />
  [DispId(67130626)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddPoint([MarshalAs(UnmanagedType.Interface), In] Point Point, [In] double Weight = 1.0, [MarshalAs(UnmanagedType.Struct), In, Optional] object Tangent);

  /// <summary>Gets and sets the length for the curve.</summary>
  [DispId(67130627)]
  double Length { [DispId(67130627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130627), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the curve should have a fixed length.</summary>
  [DispId(67130628)]
  bool FixedLength { [DispId(67130628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(67130628), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
