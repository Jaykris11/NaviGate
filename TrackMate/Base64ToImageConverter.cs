using System.Globalization;

namespace TrackMate
{
    public class Base64ToImageConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            // 1. Get the string
            string base64String = value as string;

            // 2. If empty, return null (UI will show the placeholder instead)
            if (string.IsNullOrEmpty(base64String))
                return null;

            try
            {
                // 3. Remove the "data:image/jpeg;base64," prefix if it exists
                if (base64String.Contains(","))
                    base64String = base64String.Substring(base64String.IndexOf(",") + 1);

                // 4. Convert text characters back to raw image bytes
                byte[] imageBytes = System.Convert.FromBase64String(base64String);

                // 5. Create an Image Source for MAUI
                return ImageSource.FromStream(() => new MemoryStream(imageBytes));
            }
            catch
            {
                return null; // If data is corrupted, show placeholder
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }
}