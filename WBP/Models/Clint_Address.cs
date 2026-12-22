using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations.Schema;
using WBP.Models;

namespace WBP.Models
{

    [PrimaryKey(nameof(ClientID), nameof(AddressCompany))]
    public class Client_Address
    {

        public int ClientID { get; set; }
        public string AddressCompany { get; set; } = null!;

        [ForeignKey("ClientID")]
        public Client? Client { get; set; }
    }
}