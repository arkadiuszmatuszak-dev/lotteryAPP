using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using LotteryApp.Models;

namespace LotteryApp.Pages;

public class IndexModel : PageModel
{
    private readonly ILogger<IndexModel> _logger;
    private static LotteryModel _lottery = new LotteryModel();

    public IndexModel(ILogger<IndexModel> logger)
    {
        _logger = logger;
    }

    public LotteryModel Lottery => _lottery;

    [BindProperty]
    public int MaxNumber { get; set; }

    public void OnGet()
    {
        MaxNumber = _lottery.MaxNumber;
    }

    public IActionResult OnPostSetMaxNumber()
    {
        _lottery.MaxNumber = MaxNumber;
        _lottery.Reset(); // Zawsze resetuj, niezależnie od wartości
        return RedirectToPage();
    }

    public IActionResult OnPostDrawNumber()
    {
        _lottery.DrawNumber();
        return RedirectToPage();
    }

    public IActionResult OnPostReset()
    {
        _lottery.Reset();
        return RedirectToPage();
    }
}
