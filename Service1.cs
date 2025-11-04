using System;
using System.Net;
using System.ServiceModel.Web;
using System.Xml;

namespace WcfRestDemo
{
    public class Service1 : IService1
    {
        public string getResource()
        {
            try
            {
                
                var path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "resource.xml");

                var doc = new XmlDocument();
                doc.Load(path);

                if (WebOperationContext.Current != null)
                {
                    WebOperationContext.Current.OutgoingResponse.ContentType = "application/xml; charset=utf-8";
                    WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.OK;
                }

                
                return doc.InnerXml;
            }
            catch (Exception ex)
            {
                if (WebOperationContext.Current != null)
                {
                    WebOperationContext.Current.OutgoingResponse.ContentType = "application/xml; charset=utf-8";
                    WebOperationContext.Current.OutgoingResponse.StatusCode = HttpStatusCode.InternalServerError;
                }

                return $"<error>{System.Security.SecurityElement.Escape(ex.Message)}</error>";
            }
        }
    }
}
