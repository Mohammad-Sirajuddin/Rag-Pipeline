// Decompiled with JetBrains decompiler
// Type: Inventor.ModelHoleThreadNotes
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

/// <summary>The ModelHoleThreadNotes collection object provides access to all of the hole and thread notes in a part or assembly and provides functionality to create new hole and thread notes.</summary>
[Guid("C5BF9314-D319-44A4-BDFF-16142CE92D58")]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[ComImport]
public interface ModelHoleThreadNotes : IEnumerable
{
  [DispId(84029188)]
  Inventor.Application _Application { [TypeLibFunc(TypeLibFuncFlags.FHidden), DispId(84029188), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Gets the root Application object. Where the property is weakly-typed, it can be set to (QueryInterfaced for) 'Application' when running with Inventor whereas, 'ApprenticeServer' when running with the Apprentice Server.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(0)]
  ModelHoleThreadNote this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that creates a thread or hole note.</summary>
  /// <param name="Definition">
  ///     <summary>Input ModelHoleThreadNoteDefinition object that defines the hole or thread note to be created.</summary>
  /// </param>
  /// <returns />
  [DispId(84029185)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelHoleThreadNote Add([MarshalAs(UnmanagedType.Interface), In] ModelHoleThreadNoteDefinition Definition);

  /// <summary>Method that creates a hole or thread note definition.&amp;nbsp;This is a not a hole or thread note but an object that encapsulates all of the information that defines a hole or thread note.&amp;nbsp;You use the methods and properties of this object to define the hole or threa???[??????.</summary>
  /// <param name="Intent">
  ///     <summary>Input GeometryIntent object that defines the hole or thread geometry to attach the note to.  The intent object must reference geometry associated with a hole or thread, otherwise an error will occur.</summary>
  /// </param>
  /// <param name="AnnotationPlaneDefinition">
  ///     <summary>Input AnnotationPlaneDefinition object that defines the annotation plane the annotation will be created on.  An existing annotation plane can be specified by using the AnnotationPlaneDefinition object associated with the existing annotation plane.</summary>
  /// </param>
  /// <param name="LandingPosition">
  ///     <summary>Input Point object that specifies the landing position of the note.  The point will be projected onto the orientation plane.</summary>
  /// </param>
  /// <returns />
  [DispId(84029186)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ModelHoleThreadNoteDefinition CreateDefinition(
    [MarshalAs(UnmanagedType.Interface), In] GeometryIntent Intent,
    [MarshalAs(UnmanagedType.Interface), In] AnnotationPlaneDefinition AnnotationPlaneDefinition,
    [MarshalAs(UnmanagedType.Interface), In] Point LandingPosition);

  /// <summary>Method that creates a new HoleClearanceInfo object that can be used in editing HoleFeature objects.</summary>
  /// <param name="FastenerStandard">
  ///     <summary />
  /// </param>
  /// <param name="FastenerType">
  ///     <summary />
  /// </param>
  /// <param name="FastenerSize">
  ///     <summary />
  /// </param>
  /// <param name="FastenerFitType">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(84029187)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  HoleClearanceInfo CreateClearanceInfo(
    [MarshalAs(UnmanagedType.BStr), In] string FastenerStandard,
    [MarshalAs(UnmanagedType.BStr), In] string FastenerType,
    [MarshalAs(UnmanagedType.BStr), In] string FastenerSize,
    [MarshalAs(UnmanagedType.Struct), In] object FastenerFitType = 84072099);
}
