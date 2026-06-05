// Decompiled with JetBrains decompiler
// Type: Inventor.PathAndSectionTwistsSweepDef
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The PathAndSectionTwistsSweepDef object provides access to the information that defines the variables for a sweep feature defined by a path and twist sections.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("F369E470-65BE-4BB7-B3E8-AB32C9F6CC22")]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface PathAndSectionTwistsSweepDef
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent SweepFeature of the definition.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  SweepFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Read-write property that gets and sets the taper angle of sweep. This property is applicable when the SweepType is kPathSweepType and kPathAndSectionTwistSweepType and when the ProfileOrientation is kNormalToPath.</summary>
  [DispId(83990273)]
  Parameter TaperAngle { [DispId(83990273), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-write property that gets and sets the orientation of sweep profile. This property is applicable when the SweepType is kPathSweepType and kPathAndSectionTwistSweepType.</summary>
  [DispId(83990274)]
  SweepProfileOrientationEnum ProfileOrientation { [DispId(83990274), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83990274), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that gets the twisted sweep sections and the twist conditions at these sections. This method is applicable when the SweepType is kPathAndSectionTwistSweepType.</summary>
  /// <param name="SectionTwistPoints">
  ///     <summary />
  /// </param>
  /// <param name="SectionTwistVectors">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83990275)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetSectionTwists(
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection SectionTwistPoints,
    [MarshalAs(UnmanagedType.Interface)] out ObjectCollection SectionTwistVectors);

  /// <summary>Method that sets the twisted sweep sections and the twist conditions at these sections. This method is applicable when the SweepType is kPathAndSectionTwistSweepType.</summary>
  /// <param name="SectionTwistPoints">
  ///     <summary />
  /// </param>
  /// <param name="SectionTwistVectors">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83990276)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetSectionTwists([MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistPoints, [MarshalAs(UnmanagedType.Interface), In] ObjectCollection SectionTwistVectors);
}
