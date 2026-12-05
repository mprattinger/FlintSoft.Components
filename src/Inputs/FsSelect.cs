using System.Globalization;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace FlintSoft.Components;

public class FsSelect<TValue> : FsInputBase<TValue>
{
    [Parameter] public RenderFragment? ChildContent { get; set; }
    protected override bool AlwaysFloat => true;

    protected override void RenderControl(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "select");
        AddControlAttributes(builder);
        builder.AddAttribute(38, "disabled", Disabled || ReadOnly);
        AddTextBinding(builder);
        builder.AddContent(60, ChildContent);
        CaptureControlElement(builder, 61);
        builder.CloseElement();
    }

    protected override bool TryParse(string? value, out TValue result,
        [System.Diagnostics.CodeAnalysis.NotNullWhen(false)] out string? validationErrorMessage)
    {
        try
        {
            if (BindConverter.TryConvertTo(value, CultureInfo.CurrentCulture, out result!))
            {
                validationErrorMessage = null;
                return true;
            }
        }
        catch (InvalidOperationException)
        {
            result = default!;
            validationErrorMessage =
                $"The {DisplayName ?? Label} field uses '{typeof(TValue).Name}', which cannot be selected from a string option value. " +
                "Bind to a scalar key type (for example Guid or string), add a TypeConverter, or use FsAutocomplete for object selection.";
            return false;
        }

        validationErrorMessage = $"The {DisplayName ?? Label} field contains an invalid selection.";
        return false;
    }
}
