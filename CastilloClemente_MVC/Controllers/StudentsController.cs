using CastilloClemente_MVC.Models;
using CastilloClemente_MVC.Services;
using CastilloClemente_MVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace CastilloClemente_MVC.Controllers;

public class StudentsController : Controller
{
    private readonly IStudentStore _store;

    public StudentsController(IStudentStore store)
        => _store = store;

    public IActionResult Index()
        => View(_store.GetAll());

    public IActionResult Details(int id)
    {
        var student = _store.Find(id);
        if (student is null) return NotFound();
        return View(student);
    }

    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(StudentCreateVm input)
    {
        if (!ModelState.IsValid) return View(input);

        _store.Add(new Student
        {
            Name = input.Name,
            Email = input.Email,
            Course = input.Course
        });

        return RedirectToAction(nameof(Index));
    }
}