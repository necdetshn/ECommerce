using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ECommerce.Entities.Models.Products;

public class ProductEditModel : ProductCreateModel
{
    public Guid Id { get; set; }
}