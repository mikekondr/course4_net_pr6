using System.Runtime.Serialization;
using System.ServiceModel;

namespace WcfServiceLibrary
{
    [ServiceContract]
    public interface IService
    {
        [OperationContract]
        int Add(int a, int b);

        [OperationContract]
        UserProfile GetUserAccess(string username);
    }

    [DataContract]
    public class UserProfile
    {
        [DataMember]
        public string Username { get; set; }

        [DataMember]
        public int AccessLevel { get; set; }
    }

}
