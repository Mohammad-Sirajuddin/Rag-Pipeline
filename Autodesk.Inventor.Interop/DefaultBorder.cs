// Decompiled with JetBrains decompiler
// Type: Inventor.DefaultBorder
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The DefaultBorder object represents an instance of the default border.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("A907AEE3-A78F-11D5-8DF8-0010B541CAA8")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface DefaultBorder
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property returning the parent sheet object.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  Sheet Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property returning the border definition object that this border is an instance of.</summary>
  [DispId(117446657)]
  BorderDefinition Definition { [DispId(117446657), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the title block from the sheet.</summary>
  /// <returns />
  [DispId(117446658)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that returns the text that is currently displayed for a specific text box. This is useful for text boxes that use input form other sources to define their content, i.e. properties and prompted text. The string displayed within this text box is returned.</summary>
  /// <param name="DefinitionText">
  ///     <summary>Input object from the referenced TitleBlockDefinition object. This text box is used as in index to specify which text box in the instance to return the text for.</summary>
  /// </param>
  /// <returns />
  [DispId(117446659)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetResultText([MarshalAs(UnmanagedType.Interface), In] TextBox DefinitionText);

  /// <summary>Method that sets the text that was supplied for a specified border that contains prompted text. The string displayed within this border is changed.</summary>
  /// <param name="DefinitionText">
  ///     <summary>Input TextBox object from the referenced BorderDefinition object. This text box is used to specify which prompted text box to set the text for.</summary>
  /// </param>
  /// <param name="NewValue">
  ///     <summary>Input String that defines the new text to use for the specified prompted text.</summary>
  /// </param>
  /// <returns />
  [DispId(117446660)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPromptResultText([MarshalAs(UnmanagedType.Interface), In] TextBox DefinitionText, [MarshalAs(UnmanagedType.BStr), In] string NewValue);

  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(117446661)]
  Box2d RangeBox { [DispId(117446661), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets and sets the name of the border instance.</summary>
  [DispId(117446662)]
  string Name { [DispId(117446662), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117446662), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns the number of horizontal zones to be created for the border.</summary>
  [DispId(117449729)]
  int HorizontalZoneCount { [DispId(117449729), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the label style for the horizontal labels. Valid values are kBorderLabelModeAlphabetical, kBorderLabelModeNumeric, and kBorderLabelModeNone.</summary>
  [DispId(117449730)]
  BorderLabelModeEnum HorizontalZoneLabelMode { [DispId(117449730), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the number of vertical zones to be created for the border.</summary>
  [DispId(117449731)]
  int VerticalZoneCount { [DispId(117449731), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the label style for the vertical labels. Valid values are kBorderLabelModeAlphabetical, kBorderLabelModeNumeric, and kBorderLabelModeNone.</summary>
  [DispId(117449732)]
  BorderLabelModeEnum VerticalZoneLabelMode { [DispId(117449732), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns whether the zone numbers begin at the bottom-right or top-left corner. A value of True indicates the bottom-right corner and False specifies the top-left.</summary>
  [DispId(117449733)]
  bool LabelFromBottomRight { [DispId(117449733), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns if delimit zones are indicated by lines or arrowheads. A value of True indicates lines are used and False specifies arrowheads.</summary>
  [DispId(117449734)]
  bool DelimitZonesByLines { [DispId(117449734), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the space between the top edge of the sheet and the border line. The distance is specified in centimeters.</summary>
  [DispId(117449735)]
  double TopMargin { [DispId(117449735), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the space between the bottom edge of the sheet and the border line. The distance is specified in centimeters.</summary>
  [DispId(117449736)]
  double BottomMargin { [DispId(117449736), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the space between the left edge of the sheet and the border line. The distance is specified in centimeters.</summary>
  [DispId(117449737)]
  double LeftMargin { [DispId(117449737), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the space between the right edge of the sheet and the border line. The distance is specified in centimeters.</summary>
  [DispId(117449738)]
  double RightMargin { [DispId(117449738), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(117449739)]
  double _BorderLineWidth { [DispId(117449739), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(117449740)]
  string _Font { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(117449740), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  [DispId(117449741)]
  double _TextLabelHeight { [DispId(117449741), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns if center marks are displayed on the border. A value of True indicates center marks are displayed.</summary>
  [DispId(117449742)]
  bool Centermarks { [DispId(117449742), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }
}
