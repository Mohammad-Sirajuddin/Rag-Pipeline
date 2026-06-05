// Decompiled with JetBrains decompiler
// Type: Inventor.RibbonPanel
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>A RibbonPanel object represents a panel within a ribbon tab.</summary>
[Guid("916EFE1C-6493-4712-92D7-CD789914321A")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface RibbonPanel
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent RibbonTab object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  RibbonTab Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  Application Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the display name of the ribbon panel.</summary>
  [DispId(50425345)]
  string DisplayName { [DispId(50425345), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the unique internal name of the ribbon panel.</summary>
  [DispId(50425346)]
  string InternalName { [DispId(50425346), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Property that returns the CommandControls collection object that provides access to all the visible controls within the panel.</summary>
  [DispId(50425347)]
  CommandControls CommandControls { [DispId(50425347), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the string that uniquely identifies the client. This is the CLSID of the AddIn in a string form, e.g. "{C9A6C580-3817-11D0-BE4E-080036E87B02}".</summary>
  [DispId(50425348)]
  string ClientId { [DispId(50425348), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Method that deletes the RibbonPanel.</summary>
  /// <returns />
  [DispId(50425349)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Gets and sets whether the ribbon panel is currently visible in the ribbon. Note that this property applies only when the parent ribbon tab and the ribbon within which the tab lives are currently active.</summary>
  [DispId(50425353)]
  bool Visible { [DispId(50425353), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50425353), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets sets whether the ribbon panel docked within the ribbon.</summary>
  [DispId(50425350)]
  bool Docked { [DispId(50425350), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50425350), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Method that moves the RibbonPanel to a new location within the ribbon tab.</summary>
  /// <param name="TargetPanelInternalName">
  ///     <summary>Input String that specifies the \internal name of an existing panel to reposition the panel next to. The InsertBeforeTargetPanel argument indicates whether to reposition the panel before or after the target panel.</summary>
  /// </param>
  /// <param name="InsertBeforeTargetPanel">
  ///     <summary>Input Boolean that specifies whether to reposition the panel before or after the target ribbon panel.</summary>
  /// </param>
  /// <returns />
  [DispId(50425351)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Reposition([MarshalAs(UnmanagedType.BStr), In] string TargetPanelInternalName, [In] bool InsertBeforeTargetPanel);

  /// <summary>Property that returns the CommandControls collection object that provides access to all controls in the slideout section of the panel. </summary>
  [DispId(50425352)]
  CommandControls SlideoutControls { [DispId(50425352), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the keyboard access key for the slideout controls within the panel.</summary>
  [DispId(50425354)]
  string SlideOutKeyTip { [DispId(50425354), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50425354), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Method that moves the ribbon panel. If the panel is docked, calling this method automatically undocks the panel and honors the input values.</summary>
  /// <param name="Top">
  ///     <summary>Input Long that specifies the distance between the top of the screen and top of the panel.</summary>
  /// </param>
  /// <param name="Left">
  ///     <summary>Input Long that specifies the distance between the left edge of the screen and left edge of the panel.</summary>
  /// </param>
  /// <returns />
  [DispId(50425355)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Move([In] int Top, [In] int Left);
}
