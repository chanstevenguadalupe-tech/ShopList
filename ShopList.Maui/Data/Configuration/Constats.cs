using System;
using System.Collections.Generic;
using System.Text;

namespace ShopList.Maui.Data.Configuration
{
    public static class Constants
    {
        public const string DataBaseFilename = "ShopList.db3";
        public static string DataBasePath => Path.Combine(FileSystem.AppDataDirectory, DataBaseFilename);
    }
}
