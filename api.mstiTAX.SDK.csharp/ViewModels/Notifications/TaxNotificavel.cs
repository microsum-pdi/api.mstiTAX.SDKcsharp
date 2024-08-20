using Flunt.Notifications;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace api.mstiTAX.SDK.csharp.ViewModels.Notifications
{
    [JsonObject(MemberSerialization = MemberSerialization.OptOut)]
    public class TaxNotificavel : Notifiable<Notification>
    {
        [IgnoreDataMember]
        [JsonIgnore]
        public bool Invalid { get { return this.Notifications.Count > 0; } }        

        /// <summary>
        /// Retorna a lista de falhas de validação (propriedade "Notifications"), em uma lista de string
        /// </summary>
        /// <returns></returns>
        public List<string> NotificationsToList()
        {
            List<string> lista = new List<string>();

            lista.Clear();
            foreach (var item in Notifications)
            {
                lista.Add(item.Key + ": " + item.Message);
            }
            return Notifications.Select(n => $"{n.Key}: {n.Message}").ToList();
        }
    }
}