using Microsoft.AspNetCore.Mvc;
using GymManagementSystem.BLL.DTOs;
using GymManagementSystem.BLL.Interfaces;
using GymManagementSystem.Presentation.ViewModels;

namespace GymManagementSystem.Presentation.Controllers;

public class MembersController : Controller
{
    private readonly IMemberService _memberService;

    public MembersController(IMemberService memberService)
    {
        _memberService = memberService;
    }

    public async Task<IActionResult> Index()
    {
        var members = await _memberService.GetAllMembersAsync();
        return View(members);
    }

    public IActionResult Create()
    {
        return View(new CreateMemberViewModel
        {
            HealthRecordViewModel = new HealthRecordViewModel()
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateMemberViewModel model)
    {
        if (!ModelState.IsValid)
        {
            TempData["ErrorMessage"] = "Member Failed To Create";
            return View(model);
        }

        var dto = new CreateMemberDto
        {
            Name = model.Name,
            Email = model.Email,
            Phone = model.Phone,
            DateOfBirth = model.DateOfBirth,
            Gender = model.Gender,
            BuildingNumber = model.BuildingNumber,
            City = model.City,
            Street = model.Street,
            Height = model.HealthRecordViewModel.Height,
            Weight = model.HealthRecordViewModel.Weight,
            BloodType = model.HealthRecordViewModel.BloodType,
            Note = model.HealthRecordViewModel.Note
        };

        await _memberService.CreateMemberAsync(dto);
        TempData["SuccessMessage"] = "Member Created Successfully";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> MemberDetails(int id)
    {
        var member = await _memberService.GetMemberDetailsAsync(id);
        if (member == null) return NotFound();
        return View(member);
    }

    public async Task<IActionResult> HealthRecordDetails(int id)
    {
        var healthRecord = await _memberService.GetHealthRecordAsync(id);
        if (healthRecord == null) return NotFound();
        return View(healthRecord);
    }

    public async Task<IActionResult> EditMember(int id)
    {
        var member = await _memberService.GetMemberDetailsAsync(id);
        if (member == null) return NotFound();

        var viewModel = new MemberToUpdateViewModel
        {
            Id = id,
            Name = member.Name,
            Email = member.Email,
            Phone = member.Phone,
            BuildingNumber = member.BuildingNumber,
            City = member.City,
            Street = member.Street
        };

        return View(viewModel);
    }

    [HttpPost]
    public async Task<IActionResult> EditMember(MemberToUpdateViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        var dto = new UpdateMemberDto
        {
            Id = model.Id,
            Name = model.Name,
            Photo = model.Photo,
            Email = model.Email,
            Phone = model.Phone,
            BuildingNumber = model.BuildingNumber,
            City = model.City,
            Street = model.Street
        };

        await _memberService.UpdateMemberAsync(dto);
        TempData["SuccessMessage"] = "Member Updated Successfully";
        return RedirectToAction(nameof(Index));
    }

    public IActionResult Delete(int id)
    {
        ViewBag.MemberId = id;
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await _memberService.DeleteMemberAsync(id);
        TempData["SuccessMessage"] = "Member Deleted Successfully";
        return RedirectToAction(nameof(Index));
    }
}
