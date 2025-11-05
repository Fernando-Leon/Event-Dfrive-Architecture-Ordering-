using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ordering.Aplication.Features.Orders.Queries.GetOrderList
{
    //Es solo datos que van a lavista
    //No tiene que ver nada con la base de datos
    //No tiene que ver nada con la logica de negocio
    public class OrderVM
    {
        public int Id { get; set; }
        
        [Required]
        public string UserName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }

        //BillingAddress
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string AddressLine { get; set; } = string.Empty;
        public string Country { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string ZipCode { get; set; } = string.Empty;

        //Payment
        //seria mejor separar el metodo de pago y referenciarlo aquí
        public string CardName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Expiration { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;
        public int PaymentMethod { get; set; }

    }
}
