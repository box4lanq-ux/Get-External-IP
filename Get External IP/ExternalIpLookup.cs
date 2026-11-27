using System;
using System.Net;

namespace Get_External_IP
{
    /// <summary>
    /// Looks up this machine's external (public) IP address by asking
    /// a few public "what is my IP" services, trying each in turn.
    /// </summary>
    public class ExternalIpLookup
    {
        private static readonly string[] DefaultServices =
        {
            "https://api.ipify.org",
            "https://icanhazip.com",
            "https://ifconfig.me/ip",
            "https://ipinfo.io/ip"
        };

        private readonly string[] services;
        private readonly int timeoutMs;

        public ExternalIpLookup()
            : this(DefaultServices, 5000)
        {
        }

        public ExternalIpLookup(string[] services, int timeoutMs)
        {
            if (services == null || services.Length == 0)
                throw new ArgumentException("At least one service URL is required.", "services");

            this.services = services;
            this.timeoutMs = timeoutMs;

            // Make sure HTTPS works on older Windows versions.
            ServicePointManager.SecurityProtocol |= SecurityProtocolType.Tls12;
        }

        /// <summary>
        /// Returns the external IP address, or throws if no service answered with a valid one.
        /// </summary>
        public IPAddress GetExternalIp()
        {
            Exception lastError = null;

            foreach (string url in services)
            {
                try
                {
                    string text = Download(url).Trim();

                    IPAddress address;
                    if (IPAddress.TryParse(text, out address))
                        return address;

                    lastError = new FormatException("Unexpected response from " + url + ": " + text);
                }
                catch (Exception ex)
                {
                    lastError = ex;
                }
            }

            throw new InvalidOperationException("Could not determine the external IP address.", lastError);
        }

        /// <summary>
        /// Same as GetExternalIp, but returns false instead of throwing when the lookup fails.
        /// </summary>
        public bool TryGetExternalIp(out IPAddress address)
        {
            try
            {
                address = GetExternalIp();
                return true;
            }
            catch (InvalidOperationException)
            {
                address = null;
                return false;
            }
        }

        private string Download(string url)
        {
            using (var client = new TimeoutWebClient(timeoutMs))
            {
                client.Headers[HttpRequestHeader.UserAgent] = "GetExternalIP";
                return client.DownloadString(url);
            }
        }

        // WebClient has no timeout setting, so this adds one.
        private class TimeoutWebClient : WebClient
        {
            private readonly int timeoutMs;

            public TimeoutWebClient(int timeoutMs)
            {
                this.timeoutMs = timeoutMs;
            }

            protected override WebRequest GetWebRequest(Uri address)
            {
                WebRequest request = base.GetWebRequest(address);
                request.Timeout = timeoutMs;
                return request;
            }
        }
    }
}
