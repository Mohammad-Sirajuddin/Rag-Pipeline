// Decompiled with JetBrains decompiler
// Type: Inventor.FeatureControlFrameRows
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

/// <summary>The FeatureControlFrameRows object provides access to all rows of a feature control frame.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[Guid("4A558EB0-274A-4EF6-90A0-222A720A778E")]
[ComImport]
public interface FeatureControlFrameRows : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  FeatureControlFrameRow this[[In] int Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in the collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [DispId(-4)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  /// <summary>Method that adds a row to the feature control frame.</summary>
  /// <param name="GeometricCharacteristic">
  ///     <summary>Input GeometricCharacteristicEnum that specifies the geometric characteristic symbol for the row.</summary>
  /// </param>
  /// <param name="Tolerance">
  ///     <summary>Input String that specifies the tolerance associated with this geometric characteristic. The string can contain symbols specified using the StyleOverride tag. Input String that specifies the tolerance associated with this geometric characteristic. The string can contain symbols specified using the StyleOverride tag. For example, use "&lt;StyleOverride Font='AIGDT'\&gt;m&lt;/StyleOverride&gt;" to specify .</summary>
  /// </param>
  /// <param name="LowerTolerance">
  ///     <summary>Optional input String that specifies the lower tolerance associated with this geometric characteristic. Applies to ANSI standard only. The string can contain symbols specified using the StyleOverride tag. For example, use "&lt;StyleOverride Font='AIGDT'\&gt;m&lt;/StyleOverride&gt;" to specify .</summary>
  /// </param>
  /// <param name="DatumOne">
  ///     <summary>Optional input String that specifies the first datum that affects the tolerance. The string can contain symbols specified using the StyleOverride tag. For example, use "&lt;StyleOverride Font='AIGDT'\&gt;m&lt;/StyleOverride&gt;" to specify .</summary>
  /// </param>
  /// <param name="DatumTwo">
  ///     <summary>Optional input String that specifies the second datum that affects the tolerance. The string can contain symbols specified using the StyleOverride tag. For example, use "&lt;StyleOverride Font='AIGDT'\&gt;m&lt;/StyleOverride&gt;" to specify .</summary>
  /// </param>
  /// <param name="DatumThree">
  ///     <summary>Optional input String that specifies the third datum that affects the tolerance. The string can contain symbols specified using the StyleOverride tag. For example, use "&lt;StyleOverride Font='AIGDT'\&gt;m&lt;/StyleOverride&gt;" to specify .</summary>
  /// </param>
  /// <returns />
  [DispId(117483265)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  FeatureControlFrameRow Add(
    [In] GeometricCharacteristicEnum GeometricCharacteristic,
    [MarshalAs(UnmanagedType.BStr), In] string Tolerance,
    [MarshalAs(UnmanagedType.BStr), In] string LowerTolerance = "",
    [MarshalAs(UnmanagedType.BStr), In] string DatumOne = "",
    [MarshalAs(UnmanagedType.BStr), In] string DatumTwo = "",
    [MarshalAs(UnmanagedType.BStr), In] string DatumThree = "");
}
