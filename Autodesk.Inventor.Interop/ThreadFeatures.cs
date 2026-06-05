// Decompiled with JetBrains decompiler
// Type: Inventor.ThreadFeatures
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

/// <summary>The ThreadFeatures object provides access to all of the objects in a component definition and provides methods to create additional ThreadFeature objects.</summary>
[TypeLibType(TypeLibTypeFlags.FDispatchable)]
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[Guid("D0786DD9-AD8A-431B-B2A9-388211ABD7DD")]
[ComImport]
public interface ThreadFeatures : IEnumerable
{
  /// <summary>Returns an ObjectTypeEnum indicating this object's type.</summary>
  [DispId(2130706435 /*0x7F000003*/)]
  ObjectTypeEnum Type { [DispId(2130706435 /*0x7F000003*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  /// <summary>Returns the top-level parent application object.  When used the context of Inventor, an Application object is returned.  When used in the context of Apprentice, an ApprenticeServer object is returned.</summary>
  [DispId(2130706433 /*0x7F000001*/)]
  object Application { [DispId(2130706433 /*0x7F000001*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.IDispatch)] get; }

  [DispId(0)]
  ThreadFeature this[[MarshalAs(UnmanagedType.Struct), In] object Index] { [DispId(0), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.Interface)] get; }

  /// <summary>Property that returns the number of items in this collection.</summary>
  [DispId(2130706438 /*0x7F000006*/)]
  int Count { [DispId(2130706438 /*0x7F000006*/), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] get; }

  [DispId(-4)]
  [TypeLibFunc(TypeLibFuncFlags.FRestricted)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.CustomMarshaler, MarshalTypeRef = typeof (EnumeratorToEnumVariantMarshaler))]
  new IEnumerator GetEnumerator();

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(83917057)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  StandardThreadInfo _CreateStandardThreadInfo(
    [In] bool Metric,
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string NominalSizeDescription,
    [MarshalAs(UnmanagedType.BStr), In] string PitchDesignation,
    [MarshalAs(UnmanagedType.BStr), In] string Class,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MajorDiameterMin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MajorDiameterMax,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MinorDiameterMin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object MinorDiameterMax,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PitchDiameterMin,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object PitchDiameterMax);

  [DispId(83917058)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TaperedThreadInfo _CreateTaperedThreadInfo(
    [In] bool Metric,
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string NominalSizeDescription,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadsPerInch,
    [In] double Pitch,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType = "",
    [MarshalAs(UnmanagedType.Struct), In, Optional] object OutsidePipeDiameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ExternalPitchDiameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EngagementLength,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EngagementDiameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EffectiveLength,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object EffectiveDiameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object WrenchMakeupLength,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object WrenchMakeupDiameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object VanishThread,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object OverallExternalLength,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object NominalExternalLength,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object NominalExternalDiameter,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ThreadHeight,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object BasicMinorDiameter);

  /// <summary>Method that creates a new ThreadFeature. The new ThreadFeature object is returned.</summary>
  /// <param name="Face">
  ///     <summary>Input Face object that defines which face the thread feature is to be applied to. The face must be either a cylinder or cone.</summary>
  /// </param>
  /// <param name="StartEdge">
  ///     <summary>Input Edge object that defines the start of the thread. The edge must be an edge of the input face.</summary>
  /// </param>
  /// <param name="ThreadInfo">
  ///     <summary>Input ThreadInfo object that defines the thread attributes. This must be a StandardThreadInfo in the case where the input face is a cylinder and a TaperedThreadInfo in the case where the input face is a cone.</summary>
  /// </param>
  /// <param name="DirectionReversed">
  ///     <summary>Optional input Boolean that specifies which direction from the start along the cone or cylinder the thread goes in.</summary>
  /// </param>
  /// <param name="FullDepth">
  ///     <summary>Optional input Boolean that specifies if the thread go the full length of the cylinder or cone. A value of True indicates it goes the full the length. If False, the ThreadDepth argument needs to be supplies.</summary>
  /// </param>
  /// <param name="ThreadDepth">
  ///     <summary>Input Variant that defines the depth of the thread. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <param name="ThreadOffset">
  ///     <summary>Optional input Variant that defines the offset of the start of the thread from the start edge. This can be either a numeric value or a string. A parameter for this value will be created and the supplied string or value is assigned to the parameter. If a value is input, the units are centimeters. If a string is input, the units can be specified as part of the string or it will default to the current length units of the document.</summary>
  /// </param>
  /// <returns />
  [DispId(83917059)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ThreadFeature Add(
    [MarshalAs(UnmanagedType.Interface), In] Face Face,
    [MarshalAs(UnmanagedType.Interface), In] Edge StartEdge,
    [MarshalAs(UnmanagedType.Interface), In] ThreadInfo ThreadInfo,
    [In] bool DirectionReversed = false,
    [In] bool FullDepth = true,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ThreadDepth,
    [MarshalAs(UnmanagedType.Struct), In, Optional] object ThreadOffset);

  [DispId(83917062)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  ThreadInfo CreateThreadInfo(
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation,
    [MarshalAs(UnmanagedType.BStr), In] string Class = "");

  /// <summary>Method that creates a new HoleTapInfo object that can be used in creating threads for Hole features. See the Thread.xls \file that is delivered with Autodesk Inventor for examples of valid input for these arguments. Internal \Input Boolean that indicates if the thread is an internal or external thread. A value of True indicates an Internal thread. RightHanded : Input Boolean that indicates if the thread is right or left-handed thread. A value of True indicates a right-handed thread. ThreadType : Input String that specifies the sheet in the Thread.xls that this thread information should be validated within. Each sheet within the Excel document is typically used for different thread types. The string is the name of the sheet. For example "ANSI Unified Screw Threads" or "ANSI Metric M Profile" are valid for English versions of Autodesk Inventor. ThreadDesignation : Input String that contains the thread designation. This is input as the full thread designation that will be used in a drawing for the thread callout. The nominal size and pitch information are extracted from the designation. For example valid inch thread designations are '10-24 UNC' and '7/16-20 UNF'. Examples of valid metric designations are 'M16x1.5' and 'M55x1.5'. Class : Input String that defines the thread class. For \example a valid class for an inch internal thread is 2B. A valid class for a metric external thread is 6g.</summary>
  /// <param name="Internal">
  ///     <summary />
  /// </param>
  /// <param name="RightHanded">
  ///     <summary />
  /// </param>
  /// <param name="ThreadType">
  ///     <summary />
  /// </param>
  /// <param name="ThreadDesignation">
  ///     <summary />
  /// </param>
  /// <param name="Class">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(83917060)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  StandardThreadInfo CreateStandardThreadInfo(
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation,
    [MarshalAs(UnmanagedType.BStr), In] string Class);

  /// <summary>Method that creates a new TaperedThreadInfo object that can be used in creating Hole and ThreadFeature objects. See the Thread.xls file that is delivered with Autodesk Inventor for examples of valid input for these arguments. The spreadsheet columns match one for one with these arguments.</summary>
  /// <param name="Internal">
  ///     <summary>Input Boolean that indicates if the thread is an internal or external thread. A value of True indicates an Internal thread.</summary>
  /// </param>
  /// <param name="RightHanded">
  ///     <summary>Input Boolean that indicates if the thread is right or left-handed thread. A value of True indicates a right-handed thread.</summary>
  /// </param>
  /// <param name="ThreadType">
  ///     <summary>Input String that specifies the sheet in the Thread.xls that this thread information should be validated within. Each sheet within the Excel document is typically used for different thread types. The string is the name of the sheet. For example "NPT" or "JIS Taper" are valid for English versions of Autodesk Inventor.</summary>
  /// </param>
  /// <param name="ThreadDesignation">
  ///     <summary>Input String that contains the thread designation. This is input as the full thread designation that will be used in a drawing for the thread callout. The nominal size information is extracted from the designation.</summary>
  /// </param>
  /// <returns />
  [DispId(83917061)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.Interface)]
  TaperedThreadInfo CreateTaperedThreadInfo(
    [In] bool Internal,
    [In] bool RightHanded,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadType,
    [MarshalAs(UnmanagedType.BStr), In] string ThreadDesignation);
}
