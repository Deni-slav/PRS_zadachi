using System;
using System.ServiceModel;
using System.ServiceModel.Description;
using System.ServiceModel.Web;

namespace WcfRestDemo
{
    internal static class Program
    {
        static void Main()
        {
            // Базов адрес (можеш да смениш порта)
            var baseAddress = new Uri("http://localhost:9000/");

            using (var host = new WebServiceHost(typeof(Service1), baseAddress))
            {
                // Добавяме крайна точка за REST с webHttp
                var ep = host.AddServiceEndpoint(typeof(IService1), new WebHttpBinding(), "");
                ep.Behaviors.Add(new WebHttpBehavior
                {
                    HelpEnabled = true,
                    DefaultOutgoingResponseFormat = WebMessageFormat.Xml
                });

                // По желание: подробни грешки в dev
                var sb = host.Description.Behaviors.Find<ServiceDebugBehavior>();
                if (sb == null)
                {
                    host.Description.Behaviors.Add(new ServiceDebugBehavior { IncludeExceptionDetailInFaults = true });
                }
                else
                {
                    sb.IncludeExceptionDetailInFaults = true;
                }

                host.Open();
                Console.WriteLine("WCF REST host started at " + baseAddress);
                Console.WriteLine("GET " + new Uri(baseAddress, "getResource"));
                Console.WriteLine("Press ENTER to stop...");
                Console.ReadLine();
                host.Close();
            }
        }
    }
}
