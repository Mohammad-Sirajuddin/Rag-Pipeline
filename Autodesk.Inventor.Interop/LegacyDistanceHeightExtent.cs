// Decompiled with JetBrains decompiler
// Type: Inventor.LegacyDistanceHeightExtent
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The LegacyDistanceHeightExtent is used by the FlangeFeature object when the 'Old Method' is specified in the Flange feature dialog.</summary>
[Guid("31B7388A-3B81-4568-B697-9C1F0D09E7AC")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface LegacyDistanceHeightExtent
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the parent PartFeature of the definition.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  PartFeature Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parameter controlling the extent distance of the flange.</summary>
  [DispId(83995905)]
  Parameter Distance { [DispId(83995905), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the direction of the flange.</summary>
  [DispId(83995906)]
  PartFeatureExtentDirectionEnum FlangeDirection { [DispId(83995906), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(83995906), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] set; }
}
