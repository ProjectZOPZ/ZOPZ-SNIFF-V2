using System;
using System.Windows.Markup;

namespace ZOPZSNIFF_WPF.Helpers
{
    public class LocalizedStringExtension : MarkupExtension
    {
        public string Key { get; set; } = string.Empty;

        public LocalizedStringExtension()
        {
        }

        public LocalizedStringExtension(string key)
        {
            Key = key;
        }

        public override object ProvideValue(IServiceProvider serviceProvider)
        {
            return LocalizationHelper.GetLocalizedString(Key);
        }
    }
}

