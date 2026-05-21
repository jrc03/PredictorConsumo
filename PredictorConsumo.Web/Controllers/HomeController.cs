using System.Diagnostics;
using System.Globalization;
using Microsoft.AspNetCore.Mvc;
using PredictorConsumo.Core;
using PredictorConsumo.Core.DTOs;
using PredictorConsumo.Core.Enums;
using PredictorConsumo.Core.Interfaces;
using PredictorConsumo.Web.Models;
using PredictorConsumo.Web.ViewModels;

namespace PredictorConsumo.Web.Controllers;

public class HomeController : Controller
{
    private readonly IEnumerable<IPredictionAlgorithm> _algorithms;
    private readonly IAppStateService _appStateService;

    public HomeController(IEnumerable<IPredictionAlgorithm> algorithms, IAppStateService appStateService)
    {
        AlgorithmTest.RunTests(); // Run algorithm tests at startup to ensure correctness
        _algorithms = algorithms;
        _appStateService = appStateService;
    }

    [HttpGet]
    public IActionResult Index()
    {
        var viewModel = new HomeIndexViewModel
        {
            ActiveModeDisplay = GetModeDisplayName(_appStateService.CurrentMode)
        };
        return View(viewModel);
    }

    [HttpPost]
    public IActionResult Index(HomeIndexViewModel model)
    {
        model.ActiveModeDisplay = GetModeDisplayName(_appStateService.CurrentMode);

        if (!ModelState.IsValid)
            return View(model);

        var requestDto = new PredictionRequestDto();

        for (int i = 0; i < 12; i++)
        {
            requestDto.MonthlyConsumptions[i] = decimal.Parse(model.MonthlyConsumption[i], CultureInfo.InvariantCulture);
        }

        var activeAlgorithm = _algorithms.FirstOrDefault(a => a.Mode == _appStateService.CurrentMode);

        if (activeAlgorithm == null)
        {
            ModelState.AddModelError(string.Empty, "No prediction algorithm found for the selected mode.");
            return View(model);
        }

        PredictionResultDto result = activeAlgorithm.Predict(requestDto);

        model.Result = result;
        return View(model);
    }

    //Helper 
    private string GetModeDisplayName(PredictionMode mode)
    {
        return mode switch
        {
            PredictionMode.SimpleMovingAverage => "Simple Moving Average",
            PredictionMode.LinearRegression => "Linear Regression",
            PredictionMode.PercentageVariation => "Percentage Variation",
            PredictionMode.TrendDetection => "Trend Detection",
            _ => "Unknown Mode"
        };
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }

    [HttpGet]
    public IActionResult Modes()
    {
        var model = new ModesViewModel
        {
            SelectedMode = _appStateService.CurrentMode
        };
        return View(model);
    }

    [HttpPost]
    public IActionResult Modes(ModesViewModel model)
    {
        if(!ModelState.IsValid)
        return View(model);
        
        _appStateService.CurrentMode = model.SelectedMode;
        return RedirectToAction("Index");
    }

}
