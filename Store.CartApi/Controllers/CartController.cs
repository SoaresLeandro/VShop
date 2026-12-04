using Microsoft.AspNetCore.Mvc;
using Store.CartApi.DTOs;
using Store.CartApi.Repositories.Interfaces;

namespace Store.CartApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartRepository _cartRepository;

        public CartController(ICartRepository cartRepository)
        {
            _cartRepository = cartRepository;
        }

        [HttpPost("checkout")]
        public async Task<ActionResult<CheckoutHeaderDTO>> Checkout(CheckoutHeaderDTO checkoutHeaderDTO)
        {
            var cart = await _cartRepository.GetCartByUserIdAsync(checkoutHeaderDTO.UserId);

            if (cart is null) return NotFound($"Cart Not Found for {checkoutHeaderDTO.UserId}");

            checkoutHeaderDTO.CartItems = cart.CartItems;
            checkoutHeaderDTO.DateTime = DateTime.UtcNow;

            return Ok(checkoutHeaderDTO);
        }

        [HttpGet("getcart/{userId}")]
        public async Task<ActionResult<CartDTO>> GetByUserId(string userId)
        {
            CartDTO cartDTO = await _cartRepository.GetCartByUserIdAsync(userId);

            if (cartDTO is null) return NotFound();

            return Ok(cartDTO);
        }

        [HttpPost("addcart")]
        public async Task<ActionResult<CartDTO>> AddCart(CartDTO cartDTO) 
        {
            CartDTO cartDTOAdd = await _cartRepository.UpdateCartAsync(cartDTO);

            if (cartDTOAdd is null) return BadRequest();

            return Ok(cartDTOAdd);
        }

        [HttpPut("updatecart")]
        public async Task<ActionResult<CartDTO>> UpdateCart(CartDTO cartDTO)
        {
            CartDTO cartDTOAdd = await _cartRepository.UpdateCartAsync(cartDTO);

            if (cartDTOAdd is null) return BadRequest();

            return Ok(cartDTOAdd);
        }

        [HttpDelete("deletecart/{cartId}")]
        public async Task<ActionResult<bool>> DeleteCart(int cartId)
        {
            bool removed = await _cartRepository.DeleteItemCartAsync(cartId);

            if (!removed) return BadRequest();

            return Ok();
        }

        [HttpPost("applycoupon")]
        public async Task<ActionResult<CartDTO>> ApplyCoupon(CartDTO cartDTO)
        {
            var result = await _cartRepository.ApplyCuponAsync(cartDTO.CartHeader.UserId,
                                                               cartDTO.CartHeader.CuponCode);

            if (!result) return NotFound($"CartHeader not found for userId = {cartDTO.CartHeader.UserId}");

            return Ok(result);
        }

        [HttpDelete("deletecoupon/{userId}")]
        public async Task<ActionResult<CartDTO>> DeleteCoupon(string userId)
        {
            var result = await _cartRepository.DeleteCuponAsync(userId);

            if (!result) return NotFound($"Discount Coupon not found for userId = {userId}");

            return Ok(result);
        }
    }
}