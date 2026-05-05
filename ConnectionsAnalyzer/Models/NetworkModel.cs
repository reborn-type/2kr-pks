using System;
using System.Collections.Generic;
using System.Text;

namespace ConnectionsAnalyzer.Models
{
    internal class NetworkModel
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public string IpAddress { get; set; }
        public string SubnetMask { get; set; }
        public string MacAddress { get; set; }
        public string Status { get; set; }
        public string Speed { get; set; }
        public string Type { get; set; }

        public string ToString()
        {
            return $"IP: {IpAddress}\nMask: {SubnetMask}\nMAC: {MacAddress}\nStatus: {Status}\nSpeed: {Speed}\nType: {Type}";
        }
    }
}
