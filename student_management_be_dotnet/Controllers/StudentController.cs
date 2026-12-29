using System.Reflection.Metadata.Ecma335;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Org.BouncyCastle.Asn1.Cmp;
using student_management_be_dotnet.Data;
using student_management_be_dotnet.Models;
using student_management_be_dotnet.ViewModels.Classes;
using student_management_be_dotnet.ViewModels.Student;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace student_management_be_dotnet.Controllers;

public class StudentController(AppDbContext appDbContext) : Controller
{
    //Lấy data ra
    [HttpGet("sinh-vien/danh-sach")]
    public async Task<IActionResult> Index([FromQuery(Name = "studentFilter")] StudentFilter filter)
    {
        var query = appDbContext
            .Students
            .Include(student => student.Class)
            .AsQueryable();

        if (filter.Search is not null)
        {
            query = query.Where(student => student.FirstName.Contains(filter.Search) || student.LastName.Contains(filter.Search));
        }

        if (filter.ClassId is not null)
        {
            query = query.Where(student => student.ClassId == filter.ClassId);
        }
        return View(new StudentIndexViewModel
        {
            Students = await query.ToListAsync(),
        });
    }
    //Màn hình
    [HttpGet("sinh-vien/tao-sinh-vien")]
    public async Task<IActionResult> Create()
    {

        return View();
    }
    //Đưa data vào
    [HttpPost("sinh-vien/tao-sinh-vien")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(StudentCreateViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var student = appDbContext.Students.Add(new Models.Student
        {
            ClassId = model.ClassId,
            LastName = model.LastName,
            DateOfBirth = model.DateOfBirth,
            FirstName = model.FirstName,
            Code = model.Code,
            Email = model.Email,
            IdentificationNumber = model.IdentificationNumber,
            PhoneNumber = model.PhoneNumber,
            Address = model.Address,
            gender = model.gender,
        });
        await appDbContext.SaveChangesAsync();

        TempData["Success"] = "Đã thêm sinh viên";
        return RedirectToAction(nameof(Index));

    }

        [HttpGet("sinh-vien/{id:long}/chinh-sua")]
    public async Task<IActionResult> Edit(long id)
    {
        var entity = await appDbContext.Students.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        // Chuẩn hóa giá trị gender nếu dữ liệu cũ lưu chữ "Nam"/"Nữ"/"Khác"
        var normalizedGender = entity.gender switch
        {
            "Nam" => "1",
            "Nữ" => "2",
            "Khác" => "3",
            _ => entity.gender,
        };

        return View(new StudentEditViewModel
        {
            Id = entity.Id,
            Code = entity.Code,
            LastName = entity.LastName,
            FirstName = entity.FirstName,
            DateOfBirth = entity.DateOfBirth,
            gender = normalizedGender,
            PhoneNumber = entity.PhoneNumber,
            IdentificationNumber = entity.IdentificationNumber,
            Email = entity.Email,
            Address = entity.Address,
            ClassId = entity.ClassId,
            ClassOptions = await GetClassOptionsAsync(),
        });
    }

    [HttpPost("sinh-vien/{id:long}/chinh-sua")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(long id, StudentEditViewModel model)
    {
        var entity = await appDbContext.Students.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }

        var code = model.Code.Trim();
        var email = model.Email.Trim();

        if (await appDbContext.Students.AnyAsync(s => s.Code == code && s.Id != id))
        {
            ModelState.AddModelError(nameof(model.Code), "Mã sinh viên đã tồn tại");
        }

        if (await appDbContext.Students.AnyAsync(s => s.Email == email && s.Id != id))
        {
            ModelState.AddModelError(nameof(model.Email), "Email đã tồn tại");
        }

        if (model.ClassId is not null && !await appDbContext.Classes.AnyAsync(c => c.Id == model.ClassId))
        {
            ModelState.AddModelError(nameof(model.ClassId), "Lớp không tồn tại");
        }

        if (!ModelState.IsValid)
        {
            model.Id = id;
            model.ClassOptions = await GetClassOptionsAsync();
            return View(model);
        }

        entity.Code = code;
        entity.LastName = model.LastName.Trim();
        entity.FirstName = model.FirstName.Trim();
        entity.Name = $"{entity.LastName} {entity.FirstName}";
        entity.DateOfBirth = model.DateOfBirth;
        entity.gender = model.gender;
        entity.PhoneNumber = model.PhoneNumber;
        entity.IdentificationNumber = model.IdentificationNumber?.Trim() ?? string.Empty;
        entity.Email = email;
        entity.Address = model.Address?.Trim();
        entity.ClassId = model.ClassId;
        entity.UpdatedAt = DateTime.UtcNow;

        await appDbContext.SaveChangesAsync();

        TempData["Success"] = "Đã cập nhật sinh viên";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost("{id:long}/delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(long id)
    {
        var entity = await appDbContext.Students.FindAsync(id);
        if (entity is null)
        {
            return NotFound();
        }
        appDbContext.Students.Remove(entity);
        await appDbContext.SaveChangesAsync();

        TempData["Success"] = "Đã xóa sinh viên";
        return RedirectToAction(nameof(Index));
    }

        [HttpGet("sinh-vien/{id:long}/chi-tiet")]
    public async Task<IActionResult> Detail(long id)
    {
        var student = await appDbContext.Students
            .Include(s => s.Class)
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        if (student is null)
        {
            return NotFound();
        }

        return View(student);
    }
    private async Task<List<SelectListItem>> GetClassOptionsAsync() =>
        await appDbContext.Classes
            .OrderBy(c => c.Name)
            .Select(c => new SelectListItem(c.Name, c.Id.ToString()))
            .ToListAsync();
}

