using AutoMapper;
using BusinessLayer.Abstract;
using BusinessLayer.DTOs;
using EntitiyLayer.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PresentationLayer.Models;

namespace PresentationLayer.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class UserCardController : Controller
    {

        private readonly ICardService _cardService;
        private readonly IMapper _mapper;
        private readonly IUserService _userService;

        public UserCardController(ICardService cardService, IMapper mapper, IUserService userService)
        {
            _cardService = cardService;
            _mapper = mapper;
            _userService = userService;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult Create(int userId)
        {
            ViewBag.UserId = userId;
            return View();
        }

        [HttpPost]
        public IActionResult Create(CardAddDto dto)
        {
            var card = _mapper.Map<Card>(dto);
            _cardService.TAdd(card);
            return RedirectToAction("Update", "UserTransaction", new { id = dto.UserId });
        }

        [HttpPost]
        public IActionResult Delete(int id, int userId)
        {
            var card = _cardService.TGetByID(id);
            if (card == null) return NotFound();
            card.IsActive = false;
            _cardService.TUpdate(card);
            return RedirectToAction("Update", "UserTransaction", new { id = userId });
        }
        [HttpPost]
        public IActionResult Update(CardUpdateViewModel viewModel)
        {
            if (!ModelState.IsValid)
            {
                return View(viewModel);
            }
            var originalCard = _cardService.TGetByID(viewModel.UpdateDto.Id);
            if (originalCard == null) return NotFound();
            originalCard.CardName = viewModel.UpdateDto.CardName;
            originalCard.CardNumber = viewModel.UpdateDto.CardNumber;
            originalCard.CardHolderName = viewModel.UpdateDto.CardHolderName;
            originalCard.CardHolderLastName = viewModel.UpdateDto.CardHolderLastName;
            originalCard.Type = viewModel.UpdateDto.Type;
            _cardService.TUpdate(originalCard);
            return RedirectToAction("Update", "UserTransaction", new { id = originalCard.UserId });
        }
        [HttpGet]
        public IActionResult Update(int id)
        {
            var card = _cardService.TGetByID(id);
            if (card == null) return NotFound("Güncellenecek kart bulunamadı.");
            var cardUpdateDto = _mapper.Map<CardUpdateDto>(card);
            var user = _userService.TGetByID(card.UserId);
            var viewModel = new CardUpdateViewModel
            {
                UpdateDto = cardUpdateDto,
                IdentityNumber = user.IdentityNumber // Kimlik numarasını da pakete koyduk
            };
            return View(viewModel);
        }
    }
}
