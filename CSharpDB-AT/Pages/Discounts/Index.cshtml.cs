using CSharpDB_AT.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace CSharpDB_AT.Pages.Discounts;

public class IndexModel : PageModel
{
    private readonly DiscountService _discountService;

    public IndexModel(DiscountService discountService)
    {
        _discountService = discountService;
    }

    [BindProperty]
    public decimal? Preco { get; set; }

    public decimal? PrecoComDesconto { get; private set; }

    public void OnPost()
    {
        if (!Preco.HasValue || Preco.Value <= 0)
        {
            ModelState.AddModelError(nameof(Preco), "Informe um preço maior que zero.");
            return;
        }

        PrecoComDesconto = _discountService.CalculateDiscount(Preco.Value);
    }
}