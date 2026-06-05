// Decompiled with JetBrains decompiler
// Type: Inventor.DrawingStylesManager
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DrawingStylesManager object provides utilities to manage the various styles in a drawing document.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("1A58DFEF-0B8C-44DF-97AF-4DAC85734B04")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface DrawingStylesManager
{
  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the DrawingStandardStylesEnumerator object. This object provides access to all the standard styles.</summary>
  [DispId(117453569)]
  DrawingStandardStylesEnumerator StandardStyles { [DispId(117453569), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the DimensionStylesEnumerator object. This object provides access to all the dimension styles.</summary>
  [DispId(117453570)]
  DimensionStylesEnumerator DimensionStyles { [DispId(117453570), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  _DrawingDocument Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that gets the TextStyles collection object.</summary>
  [DispId(117453571)]
  TextStylesEnumerator TextStyles { [DispId(117453571), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the active standard style.</summary>
  [DispId(117453572)]
  DrawingStandardStyle ActiveStandardStyle { [DispId(117453572), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(117453572), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Property that gets the ObjectDefaultsStylesEnumerator collection object.</summary>
  [DispId(117453573)]
  ObjectDefaultsStylesEnumerator ObjectDefaultsStyles { [DispId(117453573), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the LayersEnumerator object. This object provides access to all the layers.</summary>
  [DispId(117453574)]
  LayersEnumerator Layers { [DispId(117453574), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the Styles object.</summary>
  [DispId(117453575)]
  Styles Styles { [DispId(117453575), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the LeaderStylesEnumerator object.</summary>
  [DispId(117453576)]
  LeaderStylesEnumerator LeaderStyles { [DispId(117453576), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the BalloonStylesEnumerator object.</summary>
  [DispId(117453577)]
  BalloonStylesEnumerator BalloonStyles { [DispId(117453577), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the FeatureControlFrameStylesEnumerator object.</summary>
  [DispId(117453579)]
  FeatureControlFrameStylesEnumerator FeatureControlFrameStyles { [DispId(117453579), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the SurfaceTextureStylesEnumerator object.</summary>
  [DispId(117453578)]
  SurfaceTextureStylesEnumerator SurfaceTextureStyles { [DispId(117453578), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the HoleTableStylesEnumerator object.</summary>
  [DispId(117453580)]
  HoleTableStylesEnumerator HoleTableStyles { [DispId(117453580), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the CentermarkStylesEnumerator object. This object provides access to all the center mark styles.</summary>
  [DispId(117453581)]
  CentermarkStylesEnumerator CentermarkStyles { [DispId(117453581), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the PartsListStylesEnumerator object. This object provides access to all the parts list styles.</summary>
  [DispId(117453582)]
  PartsListStylesEnumerator PartsListStyles { [DispId(117453582), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the RevisionTableStylesEnumerator object. This object provides access to all the revision table styles.</summary>
  [DispId(117453583)]
  RevisionTableStylesEnumerator RevisionTableStyles { [DispId(117453583), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the TableStylesEnumerator object. This object provides access to all the general table styles.</summary>
  [DispId(117453584)]
  TableStylesEnumerator TableStyles { [DispId(117453584), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that replaces styles.</summary>
  /// <param name="ReplacedStyles">
  ///     <summary>Input ObjectCollection object that specifies the styles to be replaced.</summary>
  /// </param>
  /// <param name="ReplaceStyle">
  ///     <summary>Input Style object that specifies the replace style.</summary>
  /// </param>
  /// <param name="PurgeReplacedStyles">
  ///     <summary>Optional input Boolean that specifies whether to purge the replaced styles or not. This default to False if not specified.</summary>
  /// </param>
  /// <returns />
  [DispId(117453585)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ReplaceStyles(
    [MarshalAs(UnmanagedType.Interface), In] ObjectCollection ReplacedStyles,
    [MarshalAs(UnmanagedType.Interface), In] Style ReplaceStyle,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PurgeReplacedStyles);

  /// <summary>Read-only property that returns the WeldSymbolStylesEnumerator object.</summary>
  [DispId(117453586)]
  WeldSymbolStylesEnumerator WeldSymbolStyles { [DispId(117453586), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Read-only property that returns the EdgeSymbolStylesEnumerator object. This object provides access to all the edge symbol styles.</summary>
  [DispId(117453587)]
  EdgeSymbolStylesEnumerator EdgeSymbolStyles { [DispId(117453587), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
