using ProjectLibray.IRepo;
using ProjectLibray.Repository;
using Microsoft.AspNetCore.Mvc;
using ABCEvent.Models;

namespace ABCEvent.Controllers
{
    public class UserController : Controller
    {
        public readonly IUserDetails _userDetails;
        public UserController(IUserDetails userDetails)
        {
            _userDetails = userDetails;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var res = await _userDetails.GetUsersList();
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(User data)
        {
            var res = new ProjectLibray.Models.UserDetails
            {
                FirstName = data.FirstName,
                LastName = data.LastName,
                EmailId = data.EmailId,
                Password = data.Password,
                IsActive = data.IsActive,
            };
            await _userDetails.AddUser(res);
            return View(res);
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int Id)
        {
            var result = await _userDetails.GetUser(Id);
            var res = new User
            {
                Id = Id,
                FirstName = result.FirstName,
                LastName = result.LastName,
                EmailId = result.EmailId,
                Password = result.Password,
                IsActive = result.IsActive,
            };
            return View(res);
        }
        [HttpPost]
        public async Task<IActionResult> Edit(User data)
        {
            var result = new ProjectLibray.Models.UserDetails
            {
                Id = data.Id,
                FirstName = data.FirstName,
                LastName = data.LastName,
                EmailId = data.EmailId,
                Password = data.Password,
                IsActive = data.IsActive,
            };
            await _userDetails.EditUser(result);
            return RedirectToAction("Index");
        }
    }
}
