// Decompiled with JetBrains decompiler
// Type: Inventor.RegionProperties
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The RegionProperties object. This object provides information relating to a profile region, including centroid, perimeter, rotation angle, moments of inertia, and axes.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[DefaultMember("Type")]
[Guid("4735D53B-FEF2-4671-9430-3D60964D850B")]
[ComImport]
public interface RegionProperties
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(0)]
  ObjectTypeEnum Type { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  object Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Get and sets the desired accuracy of calculations.</summary>
  [DispId(83992065)]
  AccuracyEnum Accuracy { [DispId(83992065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83992065), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the area of the section in database units.</summary>
  [DispId(83992066)]
  double Area { [DispId(83992066), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the perimeter of the section in database units.</summary>
  [DispId(83992067)]
  double Perimeter { [DispId(83992067), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the centroid of the section.</summary>
  [DispId(83992068)]
  object Centroid { [DispId(83992068), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Method that returns the principal axes.</summary>
  /// <param name="XAxis">
  ///     <summary>Output Vector object that indicates the direction of the X axis.</summary>
  /// </param>
  /// <param name="YAxis">
  ///     <summary>Output Vector object that indicates the direction of the Y axis.</summary>
  /// </param>
  /// <returns />
  [DispId(83992069)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PrincipalAxes([MarshalAs(UnmanagedType.Interface)] out Vector XAxis, [MarshalAs(UnmanagedType.Interface)] out Vector YAxis);

  /// <summary>Method that returns the moments of inertia about the principal axes.</summary>
  /// <param name="Ix">
  ///     <summary>Output Double that specifies the first moment of inertia.</summary>
  /// </param>
  /// <param name="Iy">
  ///     <summary>Output Double that specifies the second moment of inertia.</summary>
  /// </param>
  /// <param name="Iz">
  ///     <summary>Output Double that specifies the third moment of inertia.</summary>
  /// </param>
  /// <returns />
  [DispId(83992070)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PrincipalMomentsOfInertia(out double Ix, out double Iy, out double Iz);

  /// <summary>Method that returns the moments of inertia about the sketch origin.</summary>
  /// <param name="Ixx">
  ///     <summary>Output Double that returns the XX partial moment.</summary>
  /// </param>
  /// <param name="Iyy">
  ///     <summary>Output Double that returns the YY partial moment.</summary>
  /// </param>
  /// <param name="Izz">
  ///     <summary>Output Double that returns the ZZ partial moment.</summary>
  /// </param>
  /// <param name="Ixy">
  ///     <summary>Output Double that returns the XY partial moment.</summary>
  /// </param>
  /// <param name="Iyz">
  ///     <summary>Output Double that returns the YZ partial moment.</summary>
  /// </param>
  /// <param name="Ixz">
  ///     <summary>Output Double that returns the XZ partial moment.</summary>
  /// </param>
  /// <returns />
  [DispId(83992071)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void MomentsOfInertia(
    out double Ixx,
    out double Iyy,
    out double Izz,
    out double Ixy,
    out double Iyz,
    out double Ixz);

  /// <summary>Method that returns the radius of gyration about the principal axes.</summary>
  /// <param name="Kxx">
  ///     <summary>Output Double that returns the X partial radius of gyration.</summary>
  /// </param>
  /// <param name="Kyy">
  ///     <summary>Output Double that returns the Y partial radius of gyration.</summary>
  /// </param>
  /// <param name="Kzz">
  ///     <summary>Output Double that returns the Z partial radius of gyration.</summary>
  /// </param>
  /// <returns />
  [DispId(83992072)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RadiusOfGyration(out double Kxx, out double Kyy, out double Kzz);

  /// <summary>Property that returns the angle of rotation of the principal axes.</summary>
  [DispId(83992073)]
  double RotationAngle { [DispId(83992073), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns torsion coefficients of sketch profile.</summary>
  /// <param name="Torsion">
  ///     <summary>The torsion value.</summary>
  /// </param>
  /// <param name="WorstStressValue">
  ///     <summary>WorstStressValue</summary>
  /// </param>
  /// <param name="WorstStressPosition">
  ///     <summary>WorstStressPosition</summary>
  /// </param>
  /// <param name="FiniteElementNodeCount">
  ///     <summary>FiniteElementNodeCount</summary>
  /// </param>
  /// <returns />
  [DispId(83992074)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTorsionProperties(
    out double Torsion,
    out double WorstStressValue,
    [MarshalAs(UnmanagedType.Interface)] out Point WorstStressPosition,
    [In] int FiniteElementNodeCount = 10000);

  /// <summary>Method that returns the moments of inertia about the centroid of the section.</summary>
  /// <param name="Ixx">
  ///     <summary>Output Double that returns the XX partial moment.</summary>
  /// </param>
  /// <param name="Iyy">
  ///     <summary>Output Double that returns the YY partial moment.</summary>
  /// </param>
  /// <param name="Izz">
  ///     <summary>Output Double that returns the ZZ partial moment.</summary>
  /// </param>
  /// <param name="Ixy">
  ///     <summary>Output Double that returns the XY partial moment.</summary>
  /// </param>
  /// <param name="Iyz">
  ///     <summary>Output Double that returns the YZ partial moment.</summary>
  /// </param>
  /// <param name="Ixz">
  ///     <summary>Output Double that returns the XZ partial moment.</summary>
  /// </param>
  /// <returns />
  [DispId(83992075)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void CentroidMomentsOfInertia(
    out double Ixx,
    out double Iyy,
    out double Izz,
    out double Ixy,
    out double Iyz,
    out double Ixz);
}
