// Decompiled with JetBrains decompiler
// Type: Inventor.iFeatureSketchPlaneInput
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The iFeatureSketchPlaneInput object represents the sketch plane input information of an iFeature. The iFeatureSketchPlaneInput object is used specify the geometry's and other data necessary for the sketch plane input of an iFeature.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("77244784-A1C1-429E-A61F-E6E480B8DFEF")]
[ComImport]
public interface iFeatureSketchPlaneInput
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that gets the prompt that is used for this input during the placement of the iFeature.</summary>
  [DispId(83943681)]
  string Prompt { [DispId(83943681), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that gets the name associated with this input. When placing an iFeature using the API you can use the name to identify each input when assigning the desired values and entities.</summary>
  [DispId(83943684)]
  string Name { [DispId(83943684), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the type of geometry that are valid. The value returned is the sum of values specifying the valid entity types.</summary>
  [DispId(83943683)]
  iFeatureEntityInputTypeEnum EntityType { [DispId(83943683), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the geometry matching the sketch plane input.</summary>
  [DispId(83944705)]
  object PlaneInput { [DispId(83944705), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; [DispId(83944705), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.IDispatch), In] set; }

  /// <summary>Method that sets the position of the iFeature on the plane provided.</summary>
  /// <param name="Point">
  ///     <summary>Input object that specifies the 3D location of the iFeature on the plane.</summary>
  /// </param>
  /// <param name="Axis">
  ///     <summary>Specifies the vector along which the X-axis of iFeature will be aligned.</summary>
  /// </param>
  /// <param name="RotationAngle">
  ///     <summary>Specifies the angle in radians by which the axis will be rotated about a vector perpendicular to the plane used for placing the iFeature.</summary>
  /// </param>
  /// <returns />
  [DispId(83944706)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPosition([MarshalAs(UnmanagedType.Interface), In] Point Point, [MarshalAs(UnmanagedType.Interface), In] Vector Axis, [In] double RotationAngle);

  /// <summary>Gets and sets whether the geometry selection needs to be flipped.</summary>
  [DispId(83944707)]
  bool FlipOption { [DispId(83944707), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83944707), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
