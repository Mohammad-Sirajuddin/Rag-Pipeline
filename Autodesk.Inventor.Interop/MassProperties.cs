// Decompiled with JetBrains decompiler
// Type: Inventor.MassProperties
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The MassProperties object provides access to properties that provide read and write access to various mass property information.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("2FA1D3CF-EAFF-4D47-9E13-E5B074C1565C")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface MassProperties
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the volume of the model in database units.</summary>
  [DispId(50366209)]
  double Volume { [DispId(50366209), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366209), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Property that returns the area of the entity.</summary>
  [DispId(50366210)]
  double Area { [DispId(50366210), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the mass of the model in database units.</summary>
  [DispId(50366211)]
  double Mass { [DispId(50366211), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366211), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets/sets the desired level of computational accuracy of the mass property calculations.</summary>
  [DispId(50366212)]
  MassPropertiesAccuracyEnum Accuracy { [DispId(50366212), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366212), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Indicates the computational accuracy of mass properties calculations.</summary>
  [DispId(50366220)]
  MassPropertiesAccuracyEnum AvailableAccuracy { [DispId(50366220), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets the center of mass.</summary>
  [DispId(50366214)]
  Point CenterOfMass { [DispId(50366214), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that gets the moments of inertia about the reference axis with the center of gravity as origin.</summary>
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
  [DispId(50366215)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void XYZMomentsOfInertia(
    out double Ixx,
    out double Iyy,
    out double Izz,
    out double Ixy,
    out double Iyz,
    out double Ixz);

  /// <summary>Property that gets the moments of inertia about the principal axis.</summary>
  /// <param name="I1">
  ///     <summary>Output Double that specifies the first moment of inertia.</summary>
  /// </param>
  /// <param name="I2">
  ///     <summary>Output Double that specifies the second moment of inertia.</summary>
  /// </param>
  /// <param name="I3">
  ///     <summary>Output Double that specifies the third moment of inertia.</summary>
  /// </param>
  /// <returns />
  [DispId(50366216)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PrincipalMomentsOfInertia(out double I1, out double I2, out double I3);

  /// <summary>Property that gets the radius of gyration about the principal axis.</summary>
  /// <param name="Kx">
  ///     <summary>Output Double that returns the X partial radius of gyration.</summary>
  /// </param>
  /// <param name="Ky">
  ///     <summary>Output Double that returns the Y partial radius of gyration.</summary>
  /// </param>
  /// <param name="Kz">
  ///     <summary>Output Double that returns the Z partial radius of gyration.</summary>
  /// </param>
  /// <returns />
  [DispId(50366217)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RadiusOfGyration(out double Kx, out double Ky, out double Kz);

  /// <summary>Property that gets the actual accuracy achieved while computing the mass property calculations.</summary>
  /// <param name="AchievedAccuracyArea">
  ///     <summary>Gets the actual accuracy achieved while computing the mass property calculations for the area.</summary>
  /// </param>
  /// <param name="AchievedAccuracyVolume">
  ///     <summary>Gets the actual accuracy achieved while computing the mass property calculations for the vol/com/centroid.</summary>
  /// </param>
  /// <returns />
  [DispId(50366218)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AchievedAccuracy(out double AchievedAccuracyArea, out double AchievedAccuracyVolume);

  [DispId(50366219)]
  double _AccuracyValue { [DispId(50366219), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that deterimines whether mass property calculations are cached with the component.</summary>
  [DispId(50366221)]
  bool CacheResultsOnCompute { [DispId(50366221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366221), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether cosmetic welds should be included for mass property calculations.</summary>
  [DispId(50366222)]
  bool IncludeCosmeticWelds { [DispId(50366222), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366222), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether BOM quantity overrides should be used for assembly components to perform mass property calculations.</summary>
  [DispId(50366223)]
  bool IncludeQuantityOverrides { [DispId(50366223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366223), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the mass value is overridden.</summary>
  [DispId(50366224)]
  bool MassOverridden { [DispId(50366224), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366224), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets whether the volume value is overridden.</summary>
  [DispId(50366225)]
  bool VolumeOverridden { [DispId(50366225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50366225), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets the rotation from the active edit coordinate system of the target to the principal coordinate system.</summary>
  /// <param name="Rx">
  ///     <summary>Output the rotation angle in radian along X axis.</summary>
  /// </param>
  /// <param name="Ry">
  ///     <summary>Output the rotation angle in radian along Y axis.</summary>
  /// </param>
  /// <param name="Rz">
  ///     <summary>Output the rotation angle in radian along Z axis.</summary>
  /// </param>
  /// <returns />
  [DispId(50366226)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RotationToPrincipal(out double Rx, out double Ry, out double Rz);
}
