using AutoMapper;
using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using BusinessLayer.ValidationRules;
using DocumentFormat.OpenXml.Spreadsheet;
using EntitiyLayer.Entities;
using EntitiyLayer.Enums;
using Humanizer;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using PresentationLayer.Models;
using System.Security.Claims;
namespace PresentationLayer.Controllers
{
    [Authorize]
    [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
    public class DashboardController : Controller
    {
        private readonly ICardService _cardService;
        private readonly ICardApplicationService _cardApplicationService;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public DashboardController(ICardService cardService, IUserService userService, IMapper mapper, ICardApplicationService cardApplicationService)
        {
            _cardService = cardService;
            _userService = userService;
            _mapper = mapper;
            _cardApplicationService = cardApplicationService;
        }
        private string GenerateRandomCardNumber()
        {
            Random random = new Random();
            string cardNumber = "";
            for (int i = 0; i < 4; i++)
            {
                cardNumber += random.Next(1000, 10000).ToString();
            }
            return cardNumber;
        }
        public IActionResult Index()
        {
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var values = _cardService.TGetList().Where(x => x.UserId == Convert.ToInt32(userId) && x.IsActive).ToList();
            var cardDtos = _mapper.Map<List<CardListDto>>(values);
            return View(cardDtos);
        }
        [HttpGet]
        public IActionResult Create()
        {
            var dto = new CardAddDto
            {
                CardNumber = GenerateRandomCardNumber()
            };
            return View(dto);
        }
        [HttpPost]
        public IActionResult Create(CardAddDto dto)
        {
            var validator = new CardCreateValidator();
            var validationResult = validator.Validate(dto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(dto);
            }
            int currentUserId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier));
            int cardCount = _cardService.TGetActiveCardCount(currentUserId);
            if (cardCount >= 8)
            {
                TempData["ErrorMessage"] = "Maksimum 8 kart sınırına ulaştınız. Yeni kart eklemek için mevcut bir kartınızı silmelisiniz.";
                return RedirectToAction("Index");
            }
            var application = new CardApplication
            {
                UserId = currentUserId,
                GeneratedCardNumber = dto.CardNumber, 
                CardName = dto.CardName,
                FirstName = dto.CardHolderName, 
                LastName = dto.CardHolderLastName,
                CardType = dto.Type.ToString(),
                ApplicationDate = DateTime.Now,
                Status = ApplicationStatus.Pending 
            };            
            _cardApplicationService.TAdd(application);           
            TempData["SuccessMessage"] = "Kart basvurunuz alindi. Yonetici onayindan sonra cuzdaniniza eklenecektir.";
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var card = _cardService.TGetByID(id);
            if (card == null) return NotFound();
            _cardService.TDelete(card);
            return RedirectToAction("Index");
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var card = _cardService.TGetCardWithUser(id);
            if (card == null) return Content("Veritabanında böyle bir kayıt yok!");
            var viewmodel = new CardUpdateViewModel
            {
                UpdateDto = _mapper.Map<CardUpdateDto>(card),
                IdentityNumber = card.User.IdentityNumber
            };            
            return View(viewmodel);
        }
        [HttpPost]
        public IActionResult Update(CardUpdateViewModel dto)
        {
            var validator = new CardUpdateValidator();
            var validationResult = validator.Validate(dto.UpdateDto);
            if (!validationResult.IsValid)
            {
                foreach (var error in validationResult.Errors)
                {
                    ModelState.AddModelError(error.PropertyName, error.ErrorMessage);
                }
                return View(dto);
            }
            var cardInDb = _cardService.TGetCardWithUser(dto.UpdateDto.Id);
            cardInDb.CardName = dto.UpdateDto.CardName;
            cardInDb.CardNumber = dto.UpdateDto.CardNumber;
            cardInDb.CardHolderName = dto.UpdateDto.CardHolderName;
            cardInDb.CardHolderLastName = dto.UpdateDto.CardHolderLastName;
            cardInDb.Type = dto.UpdateDto.Type;
            _cardService.TUpdate(cardInDb);
            return RedirectToAction("Index");
        }
        [HttpPost]
        public IActionResult ToggleAutoLoad(int id, bool status) // 'id' ve 'status'
        {
            _cardService.TUpdateAutoLoadStatus(id, status);
            return Json(new { success = true });
        }

    }
}