// Decompiled with JetBrains decompiler
// Type: Inventor.TestInputOutput
// Assembly: Autodesk.Inventor.Interop, Version=28.3.0.0, Culture=neutral, PublicKeyToken=d84147f8b4276564
// MVID: 64A1DE4A-34D6-447C-B74B-B7640A7796D5
// Assembly location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.dll
// XML documentation location: C:\Program Files\Autodesk\Inventor 2024\Bin\Public Assemblies\Autodesk.Inventor.Interop.xml

using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

#nullable disable
namespace Inventor;

/// <summary>Test Input/Output Object.</summary>
[InterfaceType(ComInterfaceType.InterfaceIsIDispatch)]
[TypeLibType(TypeLibTypeFlags.FHidden | TypeLibTypeFlags.FDispatchable)]
[Guid("2190DB7B-9EAB-45D5-B9E0-B7FE50E1F50B")]
[ComImport]
public interface TestInputOutput
{
  /// <summary>Gets a string from the input.</summary>
  /// <param name="strPrompt">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381313)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetString([MarshalAs(UnmanagedType.BStr), In] string strPrompt);

  /// <summary>Gets a double value from the input.</summary>
  /// <param name="strPrompt">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381314)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  double GetValue([MarshalAs(UnmanagedType.BStr), In] string strPrompt);

  /// <summary>Gets a integer from the input.</summary>
  /// <param name="strPrompt">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381315)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  int GetInteger([MarshalAs(UnmanagedType.BStr), In] string strPrompt);

  /// <summary>Gets a boolean value from the input.</summary>
  /// <param name="strPrompt">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381316)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool GetChoice([MarshalAs(UnmanagedType.BStr), In] string strPrompt);

  /// <summary>Gets an Inventor document full file name from the input.</summary>
  /// <param name="strPrompt">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381317)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  [return: MarshalAs(UnmanagedType.BStr)]
  string GetDocument([MarshalAs(UnmanagedType.BStr), In] string strPrompt);

  [DispId(50381318)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ValidateString([MarshalAs(UnmanagedType.BStr), In] string strName, [MarshalAs(UnmanagedType.BStr), In] string strValue);

  [DispId(50381319)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ValidateValue([MarshalAs(UnmanagedType.BStr), In] string strName, [In] double dValue, [MarshalAs(UnmanagedType.BStr), In] string strTolType = "");

  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [DispId(50381320)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ValidateNumber([MarshalAs(UnmanagedType.BStr), In] string strName, [In] int nValue);

  /// <summary>Adds the first value to the result. If the comparison with the second value fails, it reports an error to the result.</summary>
  /// <param name="strName">
  ///     <summary />
  /// </param>
  /// <param name="varExpected">
  ///     <summary />
  /// </param>
  /// <param name="varActual">
  ///     <summary />
  /// </param>
  /// <param name="dTolerancePercentage">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381333)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool Verify([MarshalAs(UnmanagedType.BStr), In] string strName, [MarshalAs(UnmanagedType.Struct), In] object varExpected, [MarshalAs(UnmanagedType.Struct), In] object varActual, [In] double dTolerancePercentage = 0.0);

  /// <summary>Adds the string to the trace text of the test case.</summary>
  /// <param name="strTraceText">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381322)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Trace([MarshalAs(UnmanagedType.BStr), In] string strTraceText);

  /// <summary>Gets the result for validation.</summary>
  [DispId(50381323)]
  string ValidationText { [DispId(50381323), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the trace text.</summary>
  [DispId(50381324)]
  string TraceText { [DispId(50381324), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Gets the entire input as a text string.</summary>
  [DispId(50381325)]
  string InputText { [DispId(50381325), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; }

  /// <summary>Adds a special error indicator to the result.</summary>
  /// <param name="strError">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381326)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Error([MarshalAs(UnmanagedType.BStr), In] string strError);

  /// <summary>Adds a label to the result.</summary>
  /// <param name="strLabelName">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381327)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void AddLabel([MarshalAs(UnmanagedType.BStr), In] string strLabelName);

  /// <summary>Adds the given string to the result, to bracket the following result values.</summary>
  /// <param name="strContext">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381328)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void BeginContext([MarshalAs(UnmanagedType.BStr), In] string strContext);

  /// <summary>Ends the current bracketing of the result values.</summary>
  /// <returns />
  [DispId(50381329)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void EndContext();

  /// <summary>Adds a special label to the result indicating that a functionality is not implemented.</summary>
  /// <param name="strMessage">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381330)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void NotImplemented([MarshalAs(UnmanagedType.BStr), In] string strMessage);

  /// <summary>Adds a special label to the result indicating that a known defect has been reproduced.</summary>
  /// <param name="strDefectNumMsg">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381331)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void Defect([MarshalAs(UnmanagedType.BStr), In] string strDefectNumMsg);

  /// <summary>Gets/sets a test context. It is usually added by the Test manager and used by the test program.</summary>
  [DispId(50381332)]
  string TestContext { [DispId(50381332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [return: MarshalAs(UnmanagedType.BStr)] get; [DispId(50381332), MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)] [param: MarshalAs(UnmanagedType.BStr), In] set; }

  [DispId(50381338)]
  [TypeLibFunc(TypeLibFuncFlags.FHidden)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void ValidateRawXml([MarshalAs(UnmanagedType.BStr), In] string strName, [MarshalAs(UnmanagedType.BStr), In] string strValue);

  /// <summary>Assign an Integer value to a Boolean variable without converting to valid Boolean value.</summary>
  /// <param name="bVal">
  ///     <summary />
  /// </param>
  /// <returns />
  [DispId(50381339)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  bool AssignBadBoolValue([In] short bVal);

  [DispId(50381340)]
  [MethodImpl(MethodImplOptions.PreserveSig | MethodImplOptions.InternalCall, MethodCodeType = MethodCodeType.Runtime)]
  void SetInputFile([MarshalAs(UnmanagedType.BStr), In] string strXmlFile);
}
