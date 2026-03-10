using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BankingManagementsystem01.Controllers
{
    [Authorize(Roles = "Admin")]
    public class RoleController : Controller
    {
        private readonly RoleManager<IdentityRole> _roleManager;

        public RoleController(RoleManager<IdentityRole> roleManager)
        {
            _roleManager = roleManager;
        }

        public async Task<IActionResult> List()
        {
            var roles = await _roleManager.Roles.ToListAsync();
            return View(roles);
        }

        public IActionResult Create()
        {
            return View();
        }
        //[HttpPost]
        // public async Task<IActionResult> Create(string roleName)
        // {
        //   if (roleName == null)
        /// <summary>
        /// /  {
        /// </summary>
        //      BadRequest("No roles is found!");
        //  }
        //  bool isExisits = await _roleManager.RoleExistsAsync(roleName);
        // if(isExisits)
        // {
        //      return View();
        // }
        // IdentityRole role = new IdentityRole
        //  {
        //      Name = roleName,
        //    NormalizedName = roleName.ToUpper()
        //  };
        //  var result = await _roleManager.CreateAsync(role);
        //  if (result.Succeeded)
        //  {
        //    return RedirectToAction(nameof(List));
        //  }
        // return BadRequest();

        //}
        [HttpPost]
        public async Task<IActionResult> Create(String roleName)
        {
            if (!ModelState.IsValid)
                return View();

            if (await _roleManager.RoleExistsAsync(roleName))
            {
                ModelState.AddModelError("", "Role already exists.");
                return View();
            }

            var result = await _roleManager.CreateAsync(new IdentityRole(roleName));

            if (result.Succeeded)
                return RedirectToAction(nameof(List));

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View();
        }

        // GET: Edit
        public async Task<IActionResult> Edit(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return NotFound();

            return View(role);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(string id, string roleName)
        {
            if (string.IsNullOrWhiteSpace(roleName))
            {
                ModelState.AddModelError("", "Role name is required.");
                return View();
            }

            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return NotFound();

            role.Name = roleName;

            var result = await _roleManager.UpdateAsync(role);

            if (result.Succeeded)
                return RedirectToAction(nameof(List));

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(role);
        }



        // GET: Delete
        public async Task<IActionResult> Delete(string id)
        {
            if (string.IsNullOrEmpty(id))
                return NotFound();

            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return NotFound();

            return View(role);
        }
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(string id)
        {
            var role = await _roleManager.FindByIdAsync(id);

            if (role == null)
                return NotFound();

            var result = await _roleManager.DeleteAsync(role);

            if (result.Succeeded)
                return RedirectToAction(nameof(List));

            foreach (var error in result.Errors)
                ModelState.AddModelError("", error.Description);

            return View(role);
        }






    }
}
