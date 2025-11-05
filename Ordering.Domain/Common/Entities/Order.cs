using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Domain.Common.Entities
{
    public class Order : EntityBase
    {
        [Required]
        public string UserName { get; set; }
        public decimal TotalPrice { get; set; }

        //BillingAddress
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string EmailAddress { get; set; }
        public string AddressLine { get; set; }
        public string Country { get; set; }
        public string State { get; set; }
        public string ZipCode { get; set; }

        //Payment
        public string CardName { get; set; }
        public string CardNumber { get; set; }
        public string Expiration { get; set; }
        public string CVV { get; set; }
        public int PaymentMethod { get; set; }

        /*
        [Foreing key]
        public int idTabla; //Propiedad de navegación
        public List<Producto> { get; set; } //Lista get set
        */

    }
}
