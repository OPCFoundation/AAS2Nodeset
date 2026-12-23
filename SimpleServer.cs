
namespace AdminShell
{
    using Opc.Ua;
    using Opc.Ua.Server;

    public class SimpleServer : StandardServer
    {
        public SimpleServer(ITelemetryContext telemetry)
        : base(telemetry)
        {
            AddNodeManager(new I4AASNodeManagerFactory());
        }

        protected override ServerProperties LoadServerProperties()
        {
            ServerProperties properties = new ServerProperties
            {
                ManufacturerName = "OPC Foundation",
                ProductName = "AAS2Nodeset",
                ProductUri = "",
                SoftwareVersion = Utils.GetAssemblySoftwareVersion(),
                BuildNumber = Utils.GetAssemblyBuildNumber(),
                BuildDate = Utils.GetAssemblyTimestamp()
            };

            return properties;
        }
    }
}
