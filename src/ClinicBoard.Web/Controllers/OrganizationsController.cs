using ClinicBoard.Application.Abstractions;
using ClinicBoard.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ClinicBoard.Web.Controllers;

[Authorize]
public sealed class OrganizationsController : Controller
{
    private readonly IRepository<Organization> _repository;
    private readonly IUnitOfWork _unitOfWork;

    public OrganizationsController(IRepository<Organization> repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var organizations = await _repository.ListAsync(cancellationToken);
        return View(organizations.OrderBy(x => x.Name).ToList());
    }

    [HttpGet]
    public IActionResult Create() => View(new Organization { Name = "" });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Organization model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        await _repository.AddAsync(model, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(Guid id, CancellationToken cancellationToken)
    {
        var org = await _repository.GetByIdAsync(id, cancellationToken);
        if (org is null)
            return NotFound();
        return View(org);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Guid id, Organization model, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return View(model);

        var existing = await _repository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
            return NotFound();

        existing.Name = model.Name;
        existing.Code = model.Code;
        await _repository.UpdateAsync(existing, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var org = await _repository.GetByIdAsync(id, cancellationToken);
        if (org is null)
            return NotFound();
        return View(org);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(Guid id, CancellationToken cancellationToken)
    {
        var org = await _repository.GetByIdAsync(id, cancellationToken);
        if (org is null)
            return NotFound();

        await _repository.DeleteAsync(org, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}

