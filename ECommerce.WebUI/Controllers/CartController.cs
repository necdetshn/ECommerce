using System.ComponentModel;
using System.Security.Claims;
using System.Text.Json;
using ECommerce.Business.Integrations.Payments;
using ECommerce.Contracts.Carts;
using ECommerce.DataAccess.Context;
using ECommerce.Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.WebUI.Controllers;

public class CartController : BaseController
{
    private readonly IyzicoPaymentService _iyzicoPaymentService;

    public CartController(DataContext context, IyzicoPaymentService iyzicoPaymentService) : base(context)
    {
        _iyzicoPaymentService = iyzicoPaymentService;
    }

    [HttpGet]
    public List<CouponEntity> GetMyCoupons()
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return new List<CouponEntity>();
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var cart = _context.Carts
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Category)
                .Include(c => c.Product)
                    .ThenInclude(p => p!.User)
                .Where(c => c.UserId == userId)
                .ToList();

        var coupons = _context.Coupons.Where(c => !c.IsDeleted && c.IsActive && (c.Quantity == null || c.Quantity > 0)
                                                    && (c.Reuse || !_context.CouponUsages.Any(r => r.CouponId == c.Id && r.UserId == userId))
                                                    && c.StartDate <= DateTime.Now
                                                    && (c.EndDate == null || c.EndDate >= DateTime.Now))
                                        .OrderByDescending(c => c.CreatedAt)
                                        .ToList();

        var cIds = coupons.Select(x => x.Id).ToList();

        var rules = _context.CouponRules.Where(x => cIds.Contains(x.CouponId)).ToList();

        var cartTotal = cart.Sum(s => (decimal)((s.Product?.Price ?? 0) * s.Quantity));

        foreach (var item in coupons.ToList())
        {   
            var couponRules = rules.Where(x => x.CouponId == item.Id).ToList();
            var minimumOrderAmount = (decimal)(item.MinimumOrderAmount ?? 0);

            foreach (var cr in couponRules)
            {
                if (cr.CouponTypeId == 1)
                {
                    var isAny = cart.Any(x => x.Product!.CategoryId == cr.TargetId);
                    if (!isAny)
                    {
                        coupons.Remove(item);
                        break;
                    }
                    else
                    {
                        var cTotal = cart.Where(x => x.Product!.CategoryId == cr.TargetId)
                                                .Sum(x => (decimal)x.Product!.Price * x.Quantity);

                        if (cTotal < minimumOrderAmount)
                        {
                            coupons.Remove(item);
                            break;
                        }
                    }
                }

                if (cr.CouponTypeId == 2)
                {
                    var isAny = cart.Any(x => x.Product!.SellerId == cr.TargetId);
                    if (!isAny)
                    {
                        coupons.Remove(item);
                        break;
                    }
                    else
                    {
                        var sTotal = cart.Where(x => x.Product!.SellerId == cr.TargetId)
                                                .Sum(x => (decimal)x.Product!.Price * x.Quantity);

                        if (sTotal < minimumOrderAmount)
                        {
                            coupons.Remove(item);
                            break;
                        }
                    }
                }

                if (cr.CouponTypeId == 3)
                {
                    if (userId != cr.TargetId)
                    {
                        coupons.Remove(item);
                        break;
                    }
                    else
                    {
                        if (cartTotal < minimumOrderAmount)
                        {
                            coupons.Remove(item);
                            break;
                        }
                    }
                }

                if (cr.CouponTypeId == 4)
                {
                    var isAny = cart.Any(x => x.Product!.Id == cr.TargetId);
                    if (!isAny)
                    {
                        coupons.Remove(item);
                        break;
                    }
                    else
                    {
                        var pTotal = cart.Where(x => x.Product!.Id == cr.TargetId)
                                                .Sum(x => (decimal)(x.Product?.Price ?? 0) * x.Quantity);
                        
                        if (pTotal < minimumOrderAmount)
                        {
                            coupons.Remove(item);
                            break;
                        }
                    }
                }
            }

            if (!couponRules.Any() && item.UserId == 1)
            {
                if (cartTotal < minimumOrderAmount)
                {
                    coupons.Remove(item);
                }
            }
        }
        return coupons;

    }

    [HttpGet]
    public IActionResult GetCartDrawer()
    {
        return ViewComponent("CartDrawer");
    }

    private List<SessionCart> GetSessionCart()
    {
        var cartJson = HttpContext.Session.GetString("Cart");

        if (string.IsNullOrEmpty(cartJson))
        {
            return new List<SessionCart>();
        }
        return JsonSerializer.Deserialize<List<SessionCart>>(cartJson) ?? new List<SessionCart>();
    }

    private string SaveSessionCart(ProductEntity product, int quantity = 1)
    {
        if (product.Stock <= 0)
        {
            return "Ürün stokta bulunmuyor.";
        }
        var cart = GetSessionCart();
        var cartItem = cart.FirstOrDefault(c => c.ProductId == product.Id);
        if (cartItem != null)
        {
            if (cartItem.Quantity + quantity > product.Stock)
            {
                return "Yeterli stok bulunmuyor.";
            }
            cartItem.Quantity += quantity;
        }
        else
        {
            cart.Add(new SessionCart
            {
                ProductId = product.Id,
                Quantity = quantity
            });
        }

        var json = JsonSerializer.Serialize(cart);
        HttpContext.Session.SetString("Cart", json);

        return "Ok";
    }

    public IActionResult GetCartCount()
    {
        var cart = GetSessionCart();

        var count = cart.Sum(c => c.Quantity);

        return Json(new
        {
            cartCount = count
        });
    }

    [HttpGet]
    public IActionResult Index()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cart = _context.Carts
                .Include(c => c.Product)
                    .ThenInclude(p => p!.Category)
                .Include(c => c.Product)
                    .ThenInclude(p => p!.User)
                .Where(c => c.UserId == userId)
                .ToList();

            ViewBag.myCoupons = GetMyCoupons();

            return View(cart);
        }
        else
        {
            var sessionCart = GetSessionCart();

            var cart = sessionCart.Select(s => new CartEntity
            {
                ProductId = s.ProductId,
                Quantity = s.Quantity,
                Product = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.User)
                    .FirstOrDefault(p => p.Id == s.ProductId)
            }).ToList();

            return View(cart);
        }
    }

    [HttpPost]
    public IActionResult Add(int productId, int quantity = 1)
    {
        if (quantity < 1)
        {
            quantity = 1;
        }
        var product = _context.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
            return NotFound();
        }

        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cartItem = _context.Carts.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
            if (cartItem != null)
            {
                if (cartItem.Quantity + quantity > product.Stock)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Yeterli stok bulunmuyor."
                    });
                }
                cartItem.Quantity += quantity;
            }
            else
            {
                if (product.Stock <= 0 || quantity > product.Stock)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Yeterli stok bulunmuyor."
                    });
                }

                _context.Carts.Add(new CartEntity
                {
                    UserId = userId,
                    ProductId = productId,
                    Quantity = quantity
                });
            }

            _context.SaveChanges();

            var userCarts = _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToList();

            var totalCount = userCarts.Sum(c => c.Quantity);
            var totalPrice = userCarts.Sum(c => c.Quantity * (c.Product?.Price ?? 0));

            var currentItem = userCarts.FirstOrDefault(c => c.ProductId == productId);

            return Json(new
            {
                success = true,
                cartCount = totalCount,
                cartTotal = totalPrice.ToString("N2") + " TL",
                itemQuantity = currentItem?.Quantity ?? 1
            });
        }
        else
        {
            var result = SaveSessionCart(product, quantity);
            if (result != "Ok")
            {
                return BadRequest(new
                {
                    success = false,
                    message = result
                });
            }

            var cart = GetSessionCart();
            var productIds = cart.Select(s => s.ProductId).ToList();
            var products = _context.Products.Where(p => productIds.Contains(p.Id)).ToList();
            var totalPrice = cart.Sum(s => s.Quantity * (products.FirstOrDefault(p => p.Id == s.ProductId)?.Price ?? 0));

            var currentItem = cart.FirstOrDefault(c => c.ProductId == productId);

            return Json(new
            {
                success = true,
                cartCount = cart.Sum(c => c.Quantity),
                cartTotal = totalPrice.ToString("N2") + " TL",
                itemQuantity = currentItem?.Quantity ?? 1
            });
        }
    }

    [HttpPost]
    public IActionResult Remove(int productId)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cartItem = _context.Carts.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);
            if (cartItem != null)
            {
                _context.Carts.Remove(cartItem);
                _context.SaveChanges();
            }

            var userCarts = _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToList();

            var totalCount = userCarts.Sum(c => c.Quantity);
            var totalPrice = userCarts.Sum(c => c.Quantity * (c.Product?.Price ?? 0));
            var shippingCost = totalPrice >= 500 || totalPrice == 0 ? 0.0 : 49.90;
            var grandTotal = (totalPrice + shippingCost).ToString("N2") + " TL";
            var shippingText = shippingCost == 0 ? "Ücretsiz" : shippingCost.ToString("N2") + " TL";

            if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            {
                return RedirectToAction("Index");
            }

            return Json(new
            {
                success = true,
                cartCount = totalCount,
                cartTotal = totalPrice.ToString("N2") + " TL",
                grandTotal = grandTotal,
                shippingCost = shippingText
            });
        }
        else
        {
            var cart = GetSessionCart();
            cart.RemoveAll(c => c.ProductId == productId);

            var json = JsonSerializer.Serialize(cart);
            HttpContext.Session.SetString("Cart", json);

            var productIds = cart.Select(s => s.ProductId).ToList();
            var products = _context.Products.Where(p => productIds.Contains(p.Id)).ToList();
            var totalPrice = cart.Sum(s => s.Quantity * (products.FirstOrDefault(p => p.Id == s.ProductId)?.Price ?? 0));
            var shippingCost = totalPrice >= 500 || totalPrice == 0 ? 0.0 : 49.90;
            var grandTotal = (totalPrice + shippingCost).ToString("N2") + " TL";
            var shippingText = shippingCost == 0 ? "Ücretsiz" : shippingCost.ToString("N2") + " TL";

            if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            {
                return RedirectToAction("Index");
            }

            return Json(new
            {
                success = true,
                cartCount = cart.Sum(c => c.Quantity),
                cartTotal = totalPrice.ToString("N2") + " TL",
                grandTotal = grandTotal,
                shippingCost = shippingText
            });
        }
    }

    [HttpPost]
    public IActionResult UpdateQuantity(int productId, int change)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var cartItem = _context.Carts.FirstOrDefault(c => c.UserId == userId && c.ProductId == productId);

            if (cartItem != null)
            {
                if (change > 0)
                {
                    var product = _context.Products.FirstOrDefault(p => p.Id == productId);
                    if (product != null && cartItem.Quantity >= product.Stock)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Yeterli stok bulunmuyor."
                        });
                    }
                    cartItem.Quantity++;
                }
                else
                {
                    if (cartItem.Quantity > 1)
                    {
                        cartItem.Quantity--;
                    }
                    else
                    {
                        _context.Carts.Remove(cartItem);
                    }
                }

                _context.SaveChanges();
            }
            else if (change > 0)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    if (product.Stock <= 0)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Ürün stokta bulunmuyor."
                        });
                    }

                    _context.Carts.Add(new CartEntity
                    {
                        UserId = userId,
                        ProductId = productId,
                        Quantity = 1
                    });
                    _context.SaveChanges();
                }
            }

            var userCarts = _context.Carts
                .Include(c => c.Product)
                .Where(c => c.UserId == userId)
                .ToList();

            var totalCount = userCarts.Sum(c => c.Quantity);
            var totalPrice = userCarts.Sum(c => c.Quantity * (c.Product?.Price ?? 0));
            var updatedItem = userCarts.FirstOrDefault(c => c.ProductId == productId);
            var itemQuantity = updatedItem?.Quantity ?? 0;
            var itemTotal = (itemQuantity * (updatedItem?.Product?.Price ?? 0)).ToString("N2") + " TL";
            var isMaxStock = itemQuantity >= (updatedItem?.Product?.Stock ?? 0);

            var shippingCost = totalPrice >= 500 || totalPrice == 0 ? 0.0 : 49.90;
            var grandTotal = (totalPrice + shippingCost).ToString("N2") + " TL";
            var shippingText = shippingCost == 0 ? "Ücretsiz" : shippingCost.ToString("N2") + " TL";

            if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            {
                return RedirectToAction("Index");
            }

            return Json(new
            {
                success = true,
                cartCount = totalCount,
                cartTotal = totalPrice.ToString("N2") + " TL",
                grandTotal = grandTotal,
                shippingCost = shippingText,
                itemQuantity = itemQuantity,
                itemTotal = itemTotal,
                isMaxStock = isMaxStock
            });
        }
        else
        {
            var cart = GetSessionCart();
            var cartItem = cart.FirstOrDefault(c => c.ProductId == productId);

            if (cartItem != null)
            {
                if (change > 0)
                {
                    var product = _context.Products.FirstOrDefault(p => p.Id == productId);
                    if (product != null && cartItem.Quantity >= product.Stock)
                    {
                        if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
                        {
                            return RedirectToAction("Index");
                        }

                        return BadRequest(new
                        {
                            success = false,
                            message = "Yeterli stok bulunmuyor."
                        });
                    }
                    cartItem.Quantity++;
                }
                else
                {
                    if (cartItem.Quantity > 1)
                    {
                        cartItem.Quantity--;
                    }
                    else
                    {
                        cart.Remove(cartItem);
                    }
                }

                var json = JsonSerializer.Serialize(cart);
                HttpContext.Session.SetString("Cart", json);
            }
            else if (change > 0)
            {
                var product = _context.Products.FirstOrDefault(p => p.Id == productId);
                if (product != null)
                {
                    if (product.Stock <= 0)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Ürün stokta bulunmuyor."
                        });
                    }

                    cart.Add(new SessionCart
                    {
                        ProductId = productId,
                        Quantity = 1
                    });
                    var json = JsonSerializer.Serialize(cart);
                    HttpContext.Session.SetString("Cart", json);
                }
            }

            var productIds = cart.Select(s => s.ProductId).ToList();
            var products = _context.Products.Where(p => productIds.Contains(p.Id)).ToList();
            var totalPrice = cart.Sum(s => s.Quantity * (products.FirstOrDefault(p => p.Id == s.ProductId)?.Price ?? 0));
            var updatedItem = cart.FirstOrDefault(c => c.ProductId == productId);
            var productObj = products.FirstOrDefault(p => p.Id == productId);
            var itemQuantity = updatedItem?.Quantity ?? 0;
            var itemTotal = (itemQuantity * (productObj?.Price ?? 0)).ToString("N2") + " TL";
            var isMaxStock = itemQuantity >= (productObj?.Stock ?? 0);

            var shippingCost = totalPrice >= 500 || totalPrice == 0 ? 0.0 : 49.90;
            var grandTotal = (totalPrice + shippingCost).ToString("N2") + " TL";
            var shippingText = shippingCost == 0 ? "Ücretsiz" : shippingCost.ToString("N2") + " TL";

            if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
            {
                return RedirectToAction("Index");
            }

            return Json(new
            {
                success = true,
                cartCount = cart.Sum(c => c.Quantity),
                cartTotal = totalPrice.ToString("N2") + " TL",
                grandTotal = grandTotal,
                shippingCost = shippingText,
                itemQuantity = itemQuantity,
                itemTotal = itemTotal,
                isMaxStock = isMaxStock
            });
        }
    }

    [HttpPost]
    public IActionResult Clear()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var userCartItems = _context.Carts.Where(c => c.UserId == userId);
            _context.Carts.RemoveRange(userCartItems);
            _context.SaveChanges();
        }
        else
        {
            HttpContext.Session.Remove("Cart");
        }

        if (Request.Headers["X-Requested-With"] != "XMLHttpRequest")
        {
            return RedirectToAction("Index");
        }

        return Json(new
        {
            success = true,
            cartCount = 0,
            cartTotal = "0,00 TL",
            grandTotal = "0,00 TL",
            shippingCost = "0,00 TL"
        });
    }

    [HttpGet]
    public IActionResult Checkout(decimal walletUsed = 0, string? couponIds = null)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return RedirectToAction("Login", "Account");
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
        var cart = _context.Carts.Where(x => x.UserId == userId).Include(p => p.Product).ToList();

        if (!cart.Any())
        {
            return RedirectToAction("Index");
        }

        var subTotal = (decimal)cart.Sum(c => (c.Product?.Price ?? 0) * c.Quantity);
        var shippingCost = (subTotal >= 500 || subTotal == 0) ? 0m : 49.90m;
        var grandTotal = subTotal + shippingCost;

        var appliedCoupons = new List<CouponEntity>();
        decimal couponDiscount = 0;

        if (!string.IsNullOrWhiteSpace(couponIds))
        {
            var idList = couponIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(s => int.TryParse(s.Trim(), out var parsed) ? parsed : 0)
                                  .Where(id => id > 0)
                                  .Distinct()
                                  .ToList();

            if (idList.Any())
            {
                var validCoupons = GetMyCoupons().Where(c => idList.Contains(c.Id)).ToList();
                foreach (var coupon in validCoupons)
                {
                    decimal discount = 0;
                    if (coupon.DiscountType == "Percentage")
                    {
                        discount = (subTotal * (coupon.DiscountValue ?? 0)) / 100m;
                    }
                    else
                    {
                        discount = Math.Min(subTotal, (decimal)(coupon.DiscountValue ?? 0));
                    }

                    couponDiscount += discount;
                    appliedCoupons.Add(coupon);
                }

                couponDiscount = Math.Min(couponDiscount, grandTotal);
            }
        }

        ViewBag.SubTotal = (double)subTotal;
        ViewBag.ShippingCost = (double)shippingCost;
        ViewBag.WalletUsed = (double)walletUsed;
        ViewBag.CouponDiscount = (double)couponDiscount;
        ViewBag.AppliedCoupons = appliedCoupons;
        ViewBag.CouponIds = couponIds ?? "";

        return View(cart);
    }

    [HttpPost]
    public async Task<IActionResult> Checkout(
        int paymentMethodId,
        string? walletUsed,
        string? couponIds,
        [FromForm, Bind("CardNumber,CardHolder,CardExpire,CardCvv,Use3DSecure")] SavedCardEntity card)
    {
        if (User.Identity?.IsAuthenticated != true)
        {
            return Json(new
            {
                success = false,
                message = "Lütfen önce giriş yapın."
            });
        }

        var userId = int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var cartItems = _context.Carts
            .Include(c => c.Product)
            .Where(c => c.UserId == userId)
            .ToList();

        if (!cartItems.Any())
        {
            return Json(new
            {
                success = false,
                message = "Sepetinizde ürün bulunmuyor."
            });
        }

        if (paymentMethodId <= 0)
        {
            paymentMethodId = 3;
        }

        var subTotal = (decimal)cartItems.Sum(c => (c.Product?.Price ?? 0) * c.Quantity);
        var shippingCost = (subTotal >= 500 || subTotal == 0) ? 0m : 49.90m;
        var grandTotal = subTotal + shippingCost;

        var appliedCouponsList = new List<(CouponEntity Coupon, decimal Discount)>();
        decimal totalCouponDiscount = 0;

        if (!string.IsNullOrWhiteSpace(couponIds))
        {
            var idList = couponIds.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                  .Select(s => int.TryParse(s.Trim(), out var parsed) ? parsed : 0)
                                  .Where(id => id > 0)
                                  .Distinct()
                                  .ToList();

            if (idList.Any())
            {
                var validCoupons = GetMyCoupons().Where(c => idList.Contains(c.Id)).ToList();
                foreach (var coupon in validCoupons)
                {
                    decimal discount = 0;
                    if (coupon.DiscountType == "Percentage")
                    {
                        discount = (subTotal * (coupon.DiscountValue ?? 0)) / 100m;
                    }
                    else
                    {
                        discount = Math.Min(subTotal, (decimal)(coupon.DiscountValue ?? 0));
                    }

                    appliedCouponsList.Add((coupon, discount));
                    totalCouponDiscount += discount;
                }

                totalCouponDiscount = Math.Min(totalCouponDiscount, grandTotal);
            }
        }

        var remainingToPay = Math.Max(0m, grandTotal - totalCouponDiscount);

        decimal usedWalletAmount = 0;
        if (!string.IsNullOrWhiteSpace(walletUsed))
        {
            var normalized = walletUsed.Replace(",", ".");
            decimal.TryParse(normalized, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out usedWalletAmount);
        }

        var user = _context.Users.FirstOrDefault(u => u.Id == userId);

        if (usedWalletAmount > 0 && user != null)
        {
            usedWalletAmount = Math.Min(usedWalletAmount, Math.Min(user.Wallet, remainingToPay));
            remainingToPay -=  usedWalletAmount;
        }
        else
        {
            usedWalletAmount = 0;
        }
        
        #region "Iyzico API"
        int? iyzicoPaymentId = null;
        bool isSuccessful = false;
        if (paymentMethodId == 1 && remainingToPay > 0m)
        {
            if (!ModelState.IsValid)
            {
                return Json(new
                {
                    success = false,
                    message = "Kart bilgilerinizi kontrol ediniz."
                });
            }

            if (card.Use3DSecure)
            {
                return Json(new
                {
                    success = false,
                    message = "3D Secure ödeme henüz bağlanmadı."
                });
            }
            else
            {
                var paymentJson = await _iyzicoPaymentService.CreatePaymentAsync(card, remainingToPay);
                using var payment = JsonDocument.Parse(paymentJson);

                if (payment.RootElement.GetProperty("status").GetString() != "success")
                {
                    return Json(new { 
                        success = false, 
                        message = "Ödeme başarısız." 
                    });
                }

                isSuccessful = true;

                if (payment.RootElement.TryGetProperty("paymentId", out var paymentId) && paymentId.ValueKind == JsonValueKind.String)
                {
                    iyzicoPaymentId = int.Parse(paymentId.GetString()!);
                }
            }
        }
        
        #endregion

        user!.Wallet -= usedWalletAmount;

        var order = new OrderEntity
        {
            UserId = userId,
            PaymentMethodId = paymentMethodId,
            OrderStatuId = 1,
            IyzicoPaymentId = iyzicoPaymentId,
        };
        

        _context.Orders.Add(order);
        _context.SaveChanges();

        if(paymentMethodId == 1)
        {
            var cardInformation = new SavedCardEntity
            {
                CardNumber = card.CardNumber,
                CardHolder = card.CardHolder,
                CardExpire = card.CardExpire,
                CardCvv = card.CardCvv,
                Use3DSecure = card.Use3DSecure,
                OrderId = order.Id,
                IsSuccessful = isSuccessful,
                AmountWithdrawn = remainingToPay
            };
            _context.CheckoutCardInformation.Add(cardInformation);
        }

        var orderStatuHistory = new OrderStatuHistory
        {
            OrderId = order.Id,
            OrderStatuId = 1,
        };
        _context.OrderStatuHistories.Add(orderStatuHistory);

        foreach (var item in cartItems)
        {
            var orderItem = new OrderItemEntity
            {
                OrderId = order.Id,
                ProductId = item.ProductId,
                ProductName = item.Product?.Name ?? "Ürün",
                ProductPrice = item.Product?.Price ?? 0,
                Quantity = item.Quantity
            };
            _context.OrderItems.Add(orderItem);

            if (item.Product != null)
            {
                item.Product.Stock = item.Product.Stock - item.Quantity;
            }
        }

        if (usedWalletAmount > 0)
        {
            var walletTransaction = new WalletTransactionEntity
            {
                UserId = userId,
                OrderId = order.Id,
                Amount = -usedWalletAmount,
                Description = $"{order.Id} Numaralı Sipariş bakiye kullanımı.",
            };
            _context.WalletTransactions.Add(walletTransaction);
        }

        foreach (var (coupon, discount) in appliedCouponsList)
        {
            var couponUsage = new CouponUsageEntity
            {
                CouponId = coupon.Id,
                UserId = userId,
                OrderId = order.Id,
                DiscountAmount = discount,
                CreatedAt = DateTime.Now
            };
            _context.CouponUsages.Add(couponUsage);

            if (coupon.Quantity.HasValue && coupon.Quantity.Value > 0)
            {
                coupon.Quantity = coupon.Quantity.Value - 1;
            }
        }

        _context.Carts.RemoveRange(cartItems);
        HttpContext.Session.Remove("Cart");
        _context.SaveChanges();

        return Json(new
        {
            success = true,
            orderId = order.Id
        });
    }
}
