// free signals: https://194-242-56-10.sslip.io/m/gh
﻿namespace Financisto.Adapter
{
    public class BackupVersion
    {
        public string Package { get; set; }
        public int VersionCode { get; set; }
        public string Version { get; set; }
        public int DatabaseVersion { get; set; }

        override public string ToString()
        {
            return $"{Package} v{Version} (code {VersionCode}, db {DatabaseVersion})";
        }
    }
}
