// Decompiled with JetBrains decompiler
// Type: Inventor.TitleBlock
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>The TitleBlock object represents the instance of a title block on a sheet.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("A907AEB9-A78F-11D5-8DF8-0010B541CAA8")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface TitleBlock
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

  /// <summary>Property returning the title block definition object this title block is an instance of.</summary>
  [DispId(117447425)]
  TitleBlockDefinition Definition { [DispId(117447425), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the position of the title block on the sheet.</summary>
  [DispId(117447426)]
  TitleBlockLocationEnum Location { [DispId(117447426), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Property that returns the position on the sheet where the origin of the title block definition's sketch is positioned.</summary>
  [DispId(117447427)]
  Point2d Position { [DispId(117447427), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that provides the transform that is applied to display the associated title block definition in the correct location on the sheet. The matrix defines the sheet to title block transform.</summary>
  [DispId(117447429)]
  Matrix2d Transformation { [DispId(117447429), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Method that deletes the title block from the sheet.</summary>
  /// <returns />
  [DispId(117447428)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Delete();

  /// <summary>Method that returns the text that is currently displayed for a specific text box. This is useful for text boxes that use input from other sources to define their content, i.e. properties and prompted text. The string displayed within this text box is returned.</summary>
  /// <param name="DefinitionText">
  ///     <summary>Input TextBox object from the referenced TitleBlockDefinition object. This text box is used as in index to specify which text box in the instance to return the text for.</summary>
  /// </param>
  /// <returns />
  [DispId(117447430)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetResultText([MarshalAs(UnmanagedType.Interface), In] TextBox DefinitionText);

  /// <summary>Method that sets the text that was supplied for a specified title block that contains prompted text. The string displayed within this title block is changed.</summary>
  /// <param name="DefinitionText">
  ///     <summary>Input TextBox object from the referenced TitleBlockDefinition object. This text box is used to specify which prompted text box to set the text for.</summary>
  /// </param>
  /// <param name="NewValue">
  ///     <summary>Input String that defines the new text to use for the specified prompted text.</summary>
  /// </param>
  /// <returns />
  [DispId(117447431)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetPromptResultText([MarshalAs(UnmanagedType.Interface), In] TextBox DefinitionText, [MarshalAs(UnmanagedType.BStr), In] string NewValue);

  /// <summary>Gets and sets the name of the title block instance.</summary>
  [DispId(117447432)]
  string Name { [DispId(117447432), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(117447432), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  /// <summary>Property that returns a Box2D object which contains the lower-left and upper-right corners of a rectangle that is guaranteed to enclose this object.</summary>
  [DispId(117447433)]
  Box2d RangeBox { [DispId(117447433), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }
}
