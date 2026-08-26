using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using Moq;
namespace Application.Tests;
public class ProductServiceTests
{
 [Fact] public void Product_Update_Sets_Audit_Fields(){var p=new Product("Old","tester");p.Update("New","editor");Assert.Equal("New",p.ProductName);Assert.Equal("editor",p.ModifiedBy);Assert.NotNull(p.ModifiedOn);}
}
