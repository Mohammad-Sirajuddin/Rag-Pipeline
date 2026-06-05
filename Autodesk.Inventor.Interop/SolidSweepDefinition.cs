// Decompiled with JetBrains decompiler
// Type: Inventor.SolidSweepDefinition
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>SolidSweepDefinition Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("1DD4A980-A4A8-4BEA-8691-FA05F1BAAC95")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface SolidSweepDefinition
{
  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SweepFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the collection of bodies affected by this feature.&amp;nbsp;If this property is not set for multi-body parts, the default solid body is used as the affected body.&amp;nbsp;This property applies only to features in a part.</summary>
  [DispId(84075778)]
  ObjectCollection AffectedBodies { [DispId(84075778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84075778), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that creates a copy of this SolidSweepDefinition object.&amp;nbsp;The new SolidSweepDefinition object is independent of any feature.&amp;nbsp;It can be edited and used as input to edit an existing feature or to create a new Sweep feature.</summary>
  /// <returns />
  [DispId(84075779)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  SolidSweepDefinition Copy();

  /// <summary>Read-write property that gets and sets whether to keep the toolbody.</summary>
  [DispId(84075780)]
  bool KeepToolbody { [DispId(84075780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84075780), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the type of operation used to add the feature to the model.</summary>
  [DispId(84075781)]
  PartFeatureOperationEnum Operation { [DispId(84075781), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84075781), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the orientation of sweep.</summary>
  [DispId(84075784)]
  SweepProfileOrientationEnum Orientation { [DispId(84075784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(84075784), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that gets and sets the entity that defines the path of the sweep.</summary>
  [DispId(84075782)]
  Path Path { [DispId(84075782), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84075782), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the SurfaceBody object used to define the toolbody of the sweep.</summary>
  [DispId(84075783)]
  SurfaceBody ToolBody { [DispId(84075783), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(84075783), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Read-write property that gets and sets the twist angle of sweep.</summary>
  [DispId(84075785)]
  object TwistAngle { [DispId(84075785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Struct)] get; [DispId(84075785), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Struct), In] set; }

  /// <summary>Read-write property that gets and sets the twist axis.</summary>
  [DispId(84075786)]
  object TwistAxis { [DispId(84075786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(84075786), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Method that sets the twist angle info.</summary>
  /// <param name="TwistAngle">
  ///     <summary>Input numeric or string value to set the twist angle, a parameter will be created for the twist angle when the sweep is created. If a numeric value is supplied, the value is in radian. If a string value is supplied it will be used as the expression for the newly created parameter, if the value is supplied without a unit qualifier it will default to the current document angle unit. The following is a valid entry for it, assuming the parameter d1 already exists and defines a angle “d1+3 deg”.</summary>
  /// </param>
  /// <param name="TwistAxis">
  ///     <summary>Optional input object to specify the twist axis. This is required if the TwistAngle is specified with non-zero value. This can be a linear Edge, WorkAxis or Face which can infer an axis. When a Face object is specified it should be a cylindrical, conical, elliptical or toroidal surface where its axis is used.</summary>
  /// </param>
  /// <returns />
  [DispId(84075787)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTwistInfo([MarshalAs(UnmanagedType.Struct), In] object TwistAngle, [MarshalAs(UnmanagedType.Struct), In, Optional] object TwistAxis);

  /// <summary>Method that sets the orientation info.</summary>
  /// <param name="Orientation">
  ///     <summary>Input SweepProfileOrientationEnum  to set the orientation of the sweep.</summary>
  /// </param>
  /// <param name="AlignToVector">
  ///     <summary>Optional input object to specify the align to vector. This is required if the Orientation is specified to kAlignToVector. This can be a linear Edge, WorkAxis, WorkPlane or Face which can infer an axis. When a WorkPlane or planar Face object is specified, its normal is used, when a cylindrical, conical, elliptical or toroidal Face is specified its axis is used.</summary>
  /// </param>
  /// <returns />
  [DispId(84075788)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetOrientationInfo([In] SweepProfileOrientationEnum Orientation, [MarshalAs(UnmanagedType.Struct), In, Optional] object AlignToVector);

  /// <summary>Read-write property that gets and sets the object to define the align to vector.</summary>
  [DispId(84075789)]
  object AlignToVector { [DispId(84075789), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(84075789), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }
}
