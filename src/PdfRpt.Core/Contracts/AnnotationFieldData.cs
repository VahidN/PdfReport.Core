namespace PdfRpt.Core.Contracts;

/// <summary>
///     Defines a PdfAnnotation data.
/// </summary>
public class AnnotationFieldData
{
    /// <summary>
    ///     The icon that should be used.
    /// </summary>
    public AnnotationIcon Icon { get; set; }

    /// <summary>
    ///     A title for the annotations.
    /// </summary>
    public required string Title { get; set; }

    /// <summary>
    ///     The content of the text annotation.
    /// </summary>
    public required string Text { get; set; }
}
