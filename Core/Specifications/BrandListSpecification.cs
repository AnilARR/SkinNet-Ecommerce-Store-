
using Core.Entities;
using Core.Specifications;

public class BrandListSpecification : BaseSpecification<Product, string>
{
    public BrandListSpecification()
    {
        AddOrderBy(b => b.Name);
        AddSelect(b => b.Brand);
    }
}