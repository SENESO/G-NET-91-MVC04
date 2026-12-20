using GymManagement.Services;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public IActionResult Index()
        {
            var trainers = _trainerService.GetAllTrainers();
            return View(trainers);
        }

        public IActionResult Details(int id)
        {
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CreateTrainerViewModel model)
        {
            if (model.DateOfBirth > DateTime.Today)
                ModelState.AddModelError(nameof(model.DateOfBirth), "Date of birth cannot be in the future.");

            if (!ModelState.IsValid)
                return View(model);

            var result = _trainerService.CreateTrainer(model);
            if (result == TrainerResult.EmailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Email is already used by another trainer.");
                return View(model);
            }
            if (result == TrainerResult.PhoneExists)
            {
                ModelState.AddModelError(nameof(model.Phone), "Phone is already used by another trainer.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer created successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Edit(int id)
        {
            var trainer = _trainerService.GetTrainerForUpdate(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, UpdateTrainerViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var result = _trainerService.UpdateTrainer(id, model);
            if (result == TrainerResult.NotFound)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            if (result == TrainerResult.EmailExists)
            {
                ModelState.AddModelError(nameof(model.Email), "Email is already used by another trainer.");
                return View(model);
            }
            if (result == TrainerResult.PhoneExists)
            {
                ModelState.AddModelError(nameof(model.Phone), "Phone is already used by another trainer.");
                return View(model);
            }

            TempData["SuccessMessage"] = "Trainer updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Delete(int id)
        {
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }

            return View(trainer);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var result = _trainerService.DeleteTrainer(id);
            if (result == TrainerResult.NotFound)
                TempData["ErrorMessage"] = "Trainer not found.";
            else if (result == TrainerResult.HasFutureSessions)
                TempData["ErrorMessage"] = "Trainer cannot be deleted because he has future sessions.";
            else if (result == TrainerResult.HasSessions)
                TempData["ErrorMessage"] = "Trainer cannot be deleted because he has sessions.";
            else
                TempData["SuccessMessage"] = "Trainer deleted successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}
