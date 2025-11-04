
using System.ServiceModel;
using System.ServiceModel.Web;

namespace WcfRestDemo
{
    [ServiceContract]
    public interface IService1
    {
        [OperationContract]
        [WebInvoke(
            UriTemplate = "getResource",
            Method = "GET",
            BodyStyle = WebMessageBodyStyle.WrappedRequest,
            ResponseFormat = WebMessageFormat.Xml)]
        string getResource();
    }
}
