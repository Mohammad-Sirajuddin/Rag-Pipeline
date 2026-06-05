// Decompiled with JetBrains decompiler
// Type: Inventor.ModelGeneralNotes
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.InteropServices.CustomMarshalers;

#nullable disable
namespace Inventor;

/// <summary>The ModelGeneralNotes collection object provides access to all of the general notes in a part or assembly and provides functionality to create new general notes.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("0C71D10A-6A99-42EB-8563-6D7F2DD934EF")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[ComImport]
public interface ModelGeneralNotes : IEnumerable
{
  [DispId(84062981)]
  Inventor.Application _Application { [DispId(84062981), TypeLibFunc(TypeLibFuncFlags.FHidden), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Gets the constant that indicates the type of this object.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ModelGeneralNote this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a general note.</summary>
  /// <param name="Definition">
  ///     <summary>Input ModelGeneralNoteDefinition object that defines the general note to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84062977)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelGeneralNote Add([MarshalAs(UnmanagedType.Interface), In] ModelGeneralNoteDefinition Definition);

  /// <summary>Method that creates a general note definition. This is a not a general note but an object that encapsulates all of the information that defines a general note.</summary>
  /// <param name="FormattedText">
  ///     <summary>Input String that specifies the text of the note. This string can contain tags that define internal formatting changes, which override the text style associated with the general note. The formatting is specified using XML tags within the string. By default, all text in the string will be displayed using the text style assigned to the note. You can use the XML tags to override the default style and apply style overrides for all or portions of the text. The formatting overrides are defined using tags. There is an opening tag and closing tag for each formatting override you define. The text between the opening and closing tags is affected by the override. See the list of XML text formatting tags under Reference Topics in the Overviews section.</summary>
  /// </param>
  /// <param name="OnScreen">
  ///     <summary>Input Boolean value that specifies whether the general note is on screen or not.</summary>
  /// </param>
  /// <param name="ScreenQuadrant">
  ///     <summary>Optional input ScreenQuadrantEnum value that specifies the location of the general note on screen. This is ignored if the OnScreen is specified as False. This defaults to kLowerLeftQuadrant if not specified.</summary>
  /// </param>
  /// <param name="AnnotationPlaneDefinition">
  ///     <summary>Optional input AnnotationPlaneDefinition object that defines the annotation plane the general note will be created on.  An existing annotation plane can be specified by using the AnnotationPlaneDefinition object associated with the existing annotation plane. If the OnScreen is specified as True then this argument is ignored, otherwise this is required.</summary>
  /// </param>
  /// <returns />
  [DispId(84062978)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelGeneralNoteDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.BStr), In] string FormattedText,
    [In] bool OnScreen,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ScreenQuadrant,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object AnnotationPlaneDefinition);

  /// <summary>Method that creates a ModelSurfaceTextureSymbolDefinition.&amp;nbsp;This ModelSurfaceTextureSymbolDefinition is to define the model surface texture symbol which is embedded in the model general note.</summary>
  /// <returns />
  [DispId(84062979)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelSurfaceTextureSymbolDefinition CreateEmbeddedSurfaceTextureSymbolDefinition();

  /// <summary>Method that creates a ModelFeatureControlFrameDefinition.&amp;nbsp;This ModelFeatureControlFrameDefinition is to define the model feature control frame symbol which is embedded in the model general note.</summary>
  /// <returns />
  [DispId(84062980)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelFeatureControlFrameDefinition CreateEmbeddedFeatureControlFrameDefinition();
}
