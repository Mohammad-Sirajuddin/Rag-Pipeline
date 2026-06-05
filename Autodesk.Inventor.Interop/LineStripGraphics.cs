// Decompiled with JetBrains decompiler
// Type: Inventor.LineStripGraphics
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The LineStripGraphics Object. The LineStripGraphics object defines a set of connected lines.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("D2666468-C11D-42F3-AB1E-6E590C5AA182")]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface LineStripGraphics
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the parent object from whom this object can logically be reached.</summary>
  [DispId(2130706434 /*0x7F000002*/)]
  GraphicsNode Parent { [DispId(2130706434 /*0x7F000002*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns a Box object which contains the opposing points of a rectangular box that is guaranteed to enclose this object.</summary>
  [DispId(50356993)]
  Box RangeBox { [DispId(50356993), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the graphics primitive.</summary>
  /// <returns />
  [DispId(50356994)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that gets the anchor information of the graphics object. This method returns an error if the 'Anchored' property returns False.</summary>
  /// <param name="Origin">
  ///     <summary>Output that specifies the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="Anchor">
  ///     <summary>Output that indicates which point is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="AnchorRelativeTo">
  ///     <summary>Output constant indicating which corner of the view the anchor is relative to.</summary>
  /// </param>
  /// <returns />
  [DispId(50356995)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetViewSpaceAnchor(
    [MarshalAs(UnmanagedType.Interface)] out Point Origin,
    [MarshalAs(UnmanagedType.Interface)] out Point2d Anchor,
    out ViewLayoutEnum AnchorRelativeTo);

  /// <summary>Method that anchors the graphics object at the specified point in view space. The Anchored property is set to True.</summary>
  /// <param name="Origin">
  ///     <summary>Input that specifies the origin of the coordinate system.</summary>
  /// </param>
  /// <param name="Anchor">
  ///     <summary>Input that indicates which point is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="AnchorRelativeTo">
  ///     <summary>Input constant indicating which corner of the view the anchor is relative to.</summary>
  /// </param>
  /// <returns />
  [DispId(50356996)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetViewSpaceAnchor([MarshalAs(UnmanagedType.Interface), In] Point Origin, [MarshalAs(UnmanagedType.Interface), In] Point2d Anchor, [In] ViewLayoutEnum AnchorRelativeTo);

  /// <summary>Property that indicates whether this graphics primitive is anchored in view space. This property can only be set to False. The Anchored property is automatically set to True by the SetViewSpaceAnchor method.</summary>
  [DispId(50356997)]
  bool Anchored { [DispId(50356997), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>The RemoveViewSpaceAnchor method removes the view space anchor from the object, and sets the Anchored property to false.</summary>
  /// <returns />
  [DispId(50356998)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void RemoveViewSpaceAnchor();

  /// <summary>Read-only property that returns the Id of the object.</summary>
  [DispId(50356999)]
  int Id { [DispId(50356999), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Gets and sets the GraphicsCoordinateSet associated with the set.</summary>
  [DispId(50357505)]
  GraphicsCoordinateSet CoordinateSet { [DispId(50357505), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357505), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the GraphicsCoordinateIndexSet that defines the indices within the coordinate set to use for the lines of the set.</summary>
  [DispId(50357506)]
  GraphicsIndexSet CoordinateIndexSet { [DispId(50357506), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357506), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Method that returns the current strip lengths. The strip lengths are defined by the number of coordinates used for each strip.</summary>
  /// <param name="StripLengths">
  ///     <summary>Array of Longs that defines the strip lengths. The length of a strip is defined by specifying the number of coordinates used for each strip.</summary>
  /// </param>
  /// <returns />
  [DispId(50357507)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetStripLengths([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] StripLengths);

  /// <summary>Method that sets the current strip lengths. The strip lengths are defined by the number of coordinates used for each strip.</summary>
  /// <param name="StripLengths">
  ///     <summary>Array of Longs that defines the strip lengths. The length of a strip is defined by specifying the number of coordinates used for each strip.</summary>
  /// </param>
  /// <returns />
  [DispId(50357508)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void PutStripLengths([MarshalAs(UnmanagedType.SafeArray, SafeArraySubType = VarEnum.VT_I4), In, Out] ref int[] StripLengths);

  /// <summary>Gets and sets the GraphicsColorSet associated with the set.</summary>
  [DispId(50357509)]
  GraphicsColorSet ColorSet { [DispId(50357509), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357509), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets the GraphicsIndexSet that defines the indices within the GraphicsColorSet to use.</summary>
  [DispId(50357510)]
  GraphicsIndexSet ColorIndexSet { [DispId(50357510), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; [DispId(50357510), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.Interface), In] set; }

  /// <summary>Gets and sets how colors are defined for the line.</summary>
  [DispId(50357511)]
  ColorBindingEnum ColorBinding { [DispId(50357511), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357511), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that allows you to specify a display priority to the set.</summary>
  [DispId(50357512)]
  int DepthPriority { [DispId(50357512), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357512), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Read-write property that specifies whether or not graphics are always visible even if they are blocked by other objects.</summary>
  [DispId(50357513)]
  bool BurnThrough { [DispId(50357513), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357513), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Sets the view transformation settings (e.g. pixel scaling and front facing).</summary>
  /// <param name="Anchor">
  ///     <summary>Input that indicates which point is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="BehaviorType">
  ///     <summary>Input DisplayTransformBehaviorEnum that specifies which transform behaviors are to be used.</summary>
  /// </param>
  /// <param name="PixelScale">
  ///     <summary>Input Double that indicates how many pixels should be used to draw one model unit when pixel scaling is used.</summary>
  /// </param>
  /// <returns />
  [DispId(50357514)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetTransformBehavior(
    [MarshalAs(UnmanagedType.Interface), In] Point Anchor,
    [In] DisplayTransformBehaviorEnum BehaviorType,
    [In] double PixelScale = 1.0);

  /// <summary>Returns the current view transformation settings (e.g. pixel scaling and front facing).</summary>
  /// <param name="TextAnchor">
  ///     <summary>Output Point that returns the point that is unaffected by the transform behavior.</summary>
  /// </param>
  /// <param name="BehaviorType">
  ///     <summary>Output DisplayTransformBehaviorEnum that returns the transform behaviors currently being used.</summary>
  /// </param>
  /// <param name="PixelScale">
  ///     <summary>Output Double that returns the number of pixels that are used to draw one model unit when pixel scaling is used.</summary>
  /// </param>
  /// <returns />
  [DispId(50357515)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetTransformBehavior(
    [MarshalAs(UnmanagedType.Interface)] out Point TextAnchor,
    out DisplayTransformBehaviorEnum BehaviorType,
    out double PixelScale);

  /// <summary>Property that gets and sets the line type override. Setting the property to kDefaultLineType restores the default line type. If the property returns kCustomLineType, the GetCustomLineType method can be used to get further details about the line type.</summary>
  [DispId(50357516)]
  LineTypeEnum LineType { [DispId(50357516), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; [DispId(50357516), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Method that returns information regarding the custom line type in use. The method returns a failure if the return value of the LineType property is not kCustomLineType.</summary>
  /// <param name="LineTypeName">
  ///     <summary>Output string that returns the name of the line type.</summary>
  /// </param>
  /// <param name="LineTypeDescription">
  ///     <summary>Output string that returns the description of the line type.</summary>
  /// </param>
  /// <returns />
  [DispId(50357520)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void GetCustomLineType([MarshalAs(UnmanagedType.BStr)] out string LineTypeName, [MarshalAs(UnmanagedType.BStr)] out string LineTypeDescription);

  /// <summary>Method that sets a custom line type to the curve from the specified .lin file. The method automatically changes the value of LineType property to kCustomLineType.</summary>
  /// <param name="FullFileName">
  ///     <summary>Input string that specifies the full file name of the *.lin file containing the custom line types.</summary>
  /// </param>
  /// <param name="LineTypeName">
  ///     <summary>OInput string that specifies the name of the line type.</summary>
  /// </param>
  /// <param name="ReplaceExisting">
  ///     <summary>Input Boolean that specifies whether to replace the existing line type if a line type of the same name exists.  If set to False, and a line type of the same name exists, this method returns an error.</summary>
  /// </param>
  /// <returns />
  [DispId(50357521)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetCustomLineType([MarshalAs(UnmanagedType.BStr), In] string FullFileName, [MarshalAs(UnmanagedType.BStr), In] string LineTypeName, [In] bool ReplaceExisting);

  /// <summary>Gets and sets the LineWeight applied to this line strip graphics.</summary>
  [DispId(50357517)]
  double LineWeight { [DispId(50357517), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357517), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the LineScale applied to this line strip graphics.</summary>
  [DispId(50357518)]
  double LineScale { [DispId(50357518), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357518), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }

  /// <summary>Gets and sets the LineDefinitionSpace applied to this line strip graphics.</summary>
  [DispId(50357519)]
  LineDefinitionSpaceEnum LineDefinitionSpace { [DispId(50357519), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; [DispId(50357519), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: In] set; }
}
