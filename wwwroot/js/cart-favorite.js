// Click Limit Function
let click = 0;
function clickLimit(clickCount=10, setTime=60000) {

    if (click >= clickCount) {
        errorAlert("İşlemler kısıtlandı");
        return false;
    }

    if (click === 0) {
        setTimeout(function () {
            click = 0;
        }, setTime);
    }

    click++;

    return true;
}

// Alert Functions (Success & Error Toasts)
function showAlert(message, isSuccess = true) {
    if (!message) return;

    $(".cart-toast").remove();

    const toastClass = isSuccess ? "cart-toast cart-toast--success" : "cart-toast";
    const toast = $(`<div class="${toastClass}">${message}</div>`);
    $("body").append(toast);

    setTimeout(function () {
        toast.addClass("is-visible");
    }, 10);

    setTimeout(function () {
        toast.removeClass("is-visible");
        setTimeout(function () {
            toast.remove();
        }, 300);
    }, 2500);
}

function errorAlert(message) {
    showAlert(message, false);
}

window.showAlert = showAlert;
window.errorAlert = errorAlert;

// Number Animation Function
function animateValue(selector, targetValue) {
    if (!targetValue && targetValue !== 0) return;

    const el = $(selector);
    const isInput = el.is("input");
    const isPrice = typeof targetValue === "string" && targetValue.includes("TL");
    const currentText = isInput ? el.val() : el.text();
    const currentNum = isPrice ? parsePrice(currentText) : (parseInt(currentText) || 0);
    const targetNum = isPrice ? parsePrice(targetValue) : targetValue;

    $({ val: currentNum }).animate({ val: targetNum }, {
        duration: 400,
        step: function () {
            const valFormatted = isPrice 
                ? this.val.toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + " TL"
                : Math.round(this.val);
            if (isInput) el.val(valFormatted); else el.text(valFormatted);
        },
        complete: function () {
            if (isInput) el.val(targetValue); else el.text(targetValue);
        }
    });
}

// Cart Drawer Refresh Function
function refreshCartDrawer() {
    const wasOpen = $("#cartDrawer").hasClass("is-open");

    $.ajax({
        url: "/Cart/GetCartDrawer",
        type: "GET",
        success: function (drawerHtml) {
            const container = $("#cartDrawerContainer");
            container.html(drawerHtml);

            if (wasOpen) {
                openCart();
            }
        }
    });
}

// Favorite Add Button
$(document).on("click", ".btn-wishlist, #btnToggleWishlistDetail", function (event) {

    event.preventDefault();

    const favoriteButton = this;

    if (favoriteButton.disabled) {
        return;
    }

    if (!clickLimit()) {
        return;
    }

    favoriteButton.disabled = true;

    const productId = favoriteButton.getAttribute("data-id");

    $.ajax({
        url: "/Favorite/Add",
        type: "POST",
        data: { productId: productId },
        dataType: "json",

        success: function (response) {
            if (response.success === true) {
                $("#wishlistBadge").text(response.favoriteCount);

                $(favoriteButton).toggleClass(
                    "is-favorited",
                    response.isFavorited === true
                );
            }
        },

        error: function (xhr) {
            errorAlert(xhr.responseJSON?.message ?? "Bir hata oluştu.");
        },

        complete: function () {
            favoriteButton.disabled = false;
        },
        
    });
});

// ProductCard and CartDrawer Cart Add Button
$(document).on("click", function (event) {
    const cartButton = event.target.closest(".btn-cart-add, .btn-add-detail-cart");

    if (cartButton === null) {
        return;
    }

    event.preventDefault();

    cartButton.disabled = true;

    if (!clickLimit(10, 10000)) {
        return;
    }

    const productId = cartButton.getAttribute("data-id");
    let quantity = 1;
    const detailQtyInput = document.getElementById("detailQuantity");
    if (detailQtyInput && cartButton.classList.contains("btn-add-detail-cart")) {
        quantity = parseInt(detailQtyInput.value) || 1;
    }

    $.ajax({
        url: "/Cart/Add",
        type: "POST",
        data: {
            productId: productId,
            quantity: quantity
        },
        dataType: "json",
        success: function (response) {
            if (response.success === true) {
                const $btn = $(cartButton);
                $btn.removeClass("btn-cart-bounce");
                setTimeout(() => $btn.addClass("btn-cart-bounce"), 10);
                setTimeout(() => $btn.removeClass("btn-cart-bounce"), 500);

                $("#cartBadge").removeClass("badge-pop");
                setTimeout(() => $("#cartBadge").addClass("badge-pop"), 10);

                animateValue("#cartBadge", response.cartCount);
                animateValue("#cartDrawerCount", response.cartCount);
                animateValue("#cartDrawerTotal", response.cartTotal);
                animateValue("#cartTotalHeader", response.cartTotal);

                refreshCartDrawer();
                refreshCoupons();
            }
        },
        error: function (xhr) {
            $(cartButton).addClass("btn-shake");
            setTimeout(() => $(cartButton).removeClass("btn-shake"), 400);
            errorAlert(xhr.responseJSON?.message);
        },

        complete: function () {
            cartButton.disabled = false;
        },
    });
});

// CartDarwer X Button
$(document).on("click", function (event) {
    const removeButton = event.target.closest(".btn-item-remove");

    if (removeButton === null) {
        return;
    }

    event.preventDefault();

    const productId = removeButton.getAttribute("data-id");

    $.ajax({
        url: "/Cart/Remove",
        type: "POST",
        data: {
            productId: productId
        },
        dataType: "json",
        success: function (response) {
            if (response.success === true) {
                animateValue("#cartBadge", response.cartCount);
                animateValue("#cartDrawerCount", response.cartCount);
                animateValue("#cartDrawerTotal", response.cartTotal);
                animateValue("#cartTotalHeader", response.cartTotal);

                animateValue("#cartPageCount", response.cartCount);
                animateValue("#cartSubTotal", response.cartTotal);
                animateValue("#cartGrandTotal", response.grandTotal);

                if (response.shippingCost) {
                    $("#cartShippingCost").text(response.shippingCost);
                }

                $(removeButton).closest(".cart-row, .cart-item").remove();

                if (response.cartCount === 0) {
                    $("#cartGrid").remove();
                    $("#cartEmptyState").show();
                }

                refreshCartDrawer();
                refreshCoupons();
            }
        }
    });
});

// CartDarwer and Cart/Index "+" "-" Button
$(document).on("click", function (event) {
    const qtyBtn = event.target.closest(".btn-qty");


    if (qtyBtn === null) {
        return;
    }

    event.preventDefault();

    $(".btn-qty").prop("disabled", true);
    
    if (!clickLimit(10, 3000)) {
        $(".btn-qty").prop("disabled", false);
        return;
    }
    
    const productId = qtyBtn.getAttribute("data-id");
    const change = qtyBtn.classList.contains("btn-qty--plus") ? 1 : -1;

    $.ajax({
        url: "/Cart/UpdateQuantity",
        type: "POST",
        data: {
            productId: productId,
            change: change
        },
        dataType: "json",
        success: function (response) {
            if (response.success === true) {
                animateValue("#cartBadge", response.cartCount);
                animateValue("#cartDrawerCount", response.cartCount);
                animateValue("#cartDrawerTotal", response.cartTotal);
                animateValue("#cartTotalHeader", response.cartTotal);

                animateValue("#cartPageCount", response.cartCount);
                $("#cartSubTotal").text(response.cartTotal);                
                animateValue("#cartGrandTotal", response.grandTotal);

                if (response.shippingCost) {
                    $("#cartShippingCost").text(response.shippingCost);
                    if (response.shippingCost === "Ücretsiz") {
                        $("#cartShippingCost").css("color", "#10b981");
                    } else {
                        $("#cartShippingCost").css("color", "#1e293b");
                    }
                }

                const row = $(qtyBtn).closest(".cart-row, .cart-item");
                const qtyBox = $(qtyBtn).closest(".cart-item__qty-box");
                const qtyContainer = qtyBox.length > 0 ? qtyBox : row;

                if (qtyContainer.length > 0) {
                    animateValue(qtyContainer.find(".cart-item__quantity"), response.itemQuantity);
                    const plusBtn = qtyContainer.find(".btn-qty--plus");
                    if (response.isMaxStock) {
                        plusBtn.css({ opacity: "0.35" }).prop("disabled", true);
                    } else {
                        plusBtn.css({ opacity: "" }).prop("disabled", false);
                    }
                }

                if (row.length > 0) {
                    if (response.itemQuantity > 0) {
                        animateValue(row.find(".cart-item__total"), response.itemTotal);

                        const minusBtn = row.find(".btn-qty--minus");
                        if (response.itemQuantity === 1) {
                            minusBtn.attr("title", "Sepetten Kaldır");
                            minusBtn.html('<svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round"><path d="M3 6h18"></path><path d="M19 6v14c0 1-1 2-2 2H7c-1 0-2-1-2-2V6"></path><path d="M8 6V4c0-1 1-2 2-2h4c1 0 2 1 2 2v2"></path><line x1="10" y1="11" x2="10" y2="17"></line><line x1="14" y1="11" x2="14" y2="17"></line></svg>');
                        } else {
                            minusBtn.attr("title", "Adet Azalt");
                            minusBtn.html('<span>-</span>');
                        }
                    } else {
                        row.remove();
                    }
                }

                if (response.cartCount === 0) {
                    $("#cartGrid").remove();
                    $("#cartEmptyState").show();
                }

                refreshCoupons();
            }
        },
        error: function (xhr) {
            errorAlert(xhr.responseJSON?.message);
        },
        complete: function () {
            $(".btn-qty").prop("disabled", false);
        }
    });
})

// Cart/Index Clear Button
$(document).on("click", function (event) {
    const clearBtn = event.target.closest(".clear");

    if (clearBtn === null) {
        return;
    }

    event.preventDefault();

    $.ajax({
        url: "/Cart/Clear",
        type: "POST",
        dataType: "json",
        success: function (response) {
            if (response.success === true) {
                animateValue("#cartBadge", 0);
                animateValue("#cartDrawerCount", 0);
                animateValue("#cartDrawerTotal", "0,00 TL");
                animateValue("#cartTotalHeader", "0,00 TL");

                animateValue("#cartPageCount", 0);
                $("#cartGrid").remove();
                $("#cartEmptyState").show();

                refreshCartDrawer();
                refreshCoupons();
            }
        },
        error: function (xhr) {
            errorAlert(xhr.responseJSON?.message ?? "Bir hata oluştu.");
        }
    });
});

function applyCoupon(id) {
    const couponCard = $(`.cart-coupon-ticket[data-id="${id}"]`);
    const couponBtn = couponCard.find(".cart-coupon-ticket-btn, .cart-coupon-btn");

    $.ajax({
        url: "/Cart/GetMyCoupons",
        type: "GET",
        dataType: "json",
        success: function (validCoupons) {
            const matchedCoupon = validCoupons.find(c => (c.id || c.Id) == id);

            if (!matchedCoupon) {
                errorAlert("Bu kupon sepetinizdeki ürünler veya minimum sepet tutarı için geçerli değildir!");
                return; 
            }

            const isCombinable = (matchedCoupon.isCombinable ?? matchedCoupon.IsCombinable) === true;
            const isCurrentlyApplied = $(`#applied-badge-${id}`).length > 0;
            const isApplying = !isCurrentlyApplied;

            const totalCouponLine = $("#couponDiscountLine");
            const couponDiscountText = $("#cartCouponDiscount");
            const couponUse = $("#appliedCouponsContainer");

            if (isApplying) {
                const existingBadges = couponUse.find("[id^='applied-badge-']");

                if (existingBadges.length > 0) {
                    if (!isCombinable) {
                        // Yeni kupon tek kullanımlık ise, diğer uygulanan tüm kuponları temizle
                        $(".cart-coupon-ticket").css("opacity", 1).find(".cart-coupon-ticket-btn").html("Uygula");
                        couponUse.empty();
                        showAlert(`'${matchedCoupon.code}' diğer kuponlarla birleştirilemez. Önceki kuponlar kaldırıldı.`);
                    } else {
                        // Yeni kupon birleşebilir; peki sepette tek kullanımlık kupon var mı?
                        let hasNonCombinable = false;
                        existingBadges.each(function () {
                            if ($(this).attr("data-combinable") === "false") {
                                hasNonCombinable = true;
                            }
                        });

                        if (hasNonCombinable) {
                            errorAlert("Sepetinizde tek başına kullanılabilen bir kupon bulunuyor! Bu kuponu eklemek için önce onu kaldırmalısınız.");
                            return;
                        }
                    }
                }

                // Kupon kartını işaretle
                couponCard.css("opacity", 0.4);
                couponBtn.html("Uygulandı");

                // İndirim tutarını hesapla
                const subTotal = parseFloat($("#cartSubTotal").text().replace("TL", "").replace(/\./g, "").replace(",", ".").trim()) || 0;
                let discountAmount = 0;

                if (matchedCoupon.discountType === "Percentage") {
                    discountAmount = (subTotal * matchedCoupon.discountValue) / 100;
                } else {
                    discountAmount = Math.min(subTotal, matchedCoupon.discountValue);
                }

                // Rozeti ekle
                couponUse.append(`
                    <div id="applied-badge-${id}" data-id="${id}" data-combinable="${isCombinable}" data-discount="${discountAmount}" style="display: flex; justify-content: space-between; align-items: center; background: #ecfdf5; border: 1px solid #a7f3d0; border-radius: 6px; padding: 0.35rem 0.6rem; font-size: 0.76rem; color: #065f46; margin-top: 0.3rem;">
                        <span>✓ <strong>${matchedCoupon.code}</strong> (${discountAmount.toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 })} TL İndirim) ${isCombinable ? '<small style="color:#059669; font-weight:600;">(Birleşebilir)</small>' : '<small style="color:#6b7280;">(Tek Kupon)</small>'}</span>
                        <button type="button" onclick="applyCoupon('${id}')" style="background: none; border: none; color: #ef4444; font-size: 1.1rem; cursor: pointer; line-height: 1; padding: 0 0.2rem;" title="Kaldır">&times;</button>
                    </div>
                `);

                showAlert(`'${matchedCoupon.code}' kuponu başarıyla uygulandı!`);
            } else {
                // Kuponu kaldır
                couponCard.css("opacity", 1);
                couponBtn.html("Uygula");
                $(`#applied-badge-${id}`).remove();
                showAlert(`'${matchedCoupon.code}' kuponu kaldırıldı.`);
            }

            // Toplam kupon indirimini hesapla
            let totalCouponDiscount = 0;
            couponUse.find("[id^='applied-badge-']").each(function () {
                totalCouponDiscount += parseFloat($(this).attr("data-discount")) || 0;
            });

            if (totalCouponDiscount > 0) {
                couponDiscountText.text("-" + totalCouponDiscount.toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + " TL");
                totalCouponLine.css("display", "flex");
                couponUse.css("display", "flex");
            } else {
                couponDiscountText.text("-0,00 TL");
                totalCouponLine.hide();
                couponUse.hide();
            }

            // Genel toplamı ve ödeme butonunu anında güncelle
            if (typeof updateGrandTotalDisplay === "function") {
                updateGrandTotalDisplay();
            }
        },
        error: function () {
            errorAlert("Kupon kontrol edilirken bir hata oluştu.");
        }
    });
}

// Coupon Refresh Function
function refreshCoupons() {
    $.ajax({
        url: "/Cart/GetMyCoupons",
        type: "GET",
        dataType: "json",
        success: function (validCoupons) {
            if (!Array.isArray(validCoupons)) return;

            const validIds = validCoupons.map(c => parseInt(c.id || c.Id));

            $(".cart-coupon-ticket").each(function () {
                const ticketId = parseInt($(this).data("id") || $(this).attr("data-id"));

                if (validIds.includes(ticketId)) {
                    $(this).show();
                    $(this).closest(".seller-coupons-bar").show();
                } else {
                    $(this).hide();
                }
            });

            $(".seller-coupons-bar").each(function () {
                const visibleCount = $(this).find(".cart-coupon-ticket:visible").length;
                if (visibleCount === 0) {
                    $(this).hide();
                } else {
                    $(this).show();
                }
            });

            // Sepet değiştiğinde şartını kaybeden kuponları kaldır
            $("#appliedCouponsContainer [id^='applied-badge-']").each(function () {
                const appliedId = parseInt(this.id.replace("applied-badge-", ""));
                if (!validIds.includes(appliedId)) {
                    $(this).remove();
                    $(`.cart-coupon-ticket[data-id="${appliedId}"]`).css("opacity", 1).find(".cart-coupon-ticket-btn").html("Uygula");
                    errorAlert("Sepet tutarınız değiştiği için uygulanan kupon kaldırıldı.");
                }
            });

            // Kalan kuponların toplam indirimini güncelle
            let totalCouponDiscount = 0;
            $("#appliedCouponsContainer").find("[id^='applied-badge-']").each(function () {
                totalCouponDiscount += parseFloat($(this).attr("data-discount")) || 0;
            });

            if (totalCouponDiscount > 0) {
                $("#cartCouponDiscount").text("-" + totalCouponDiscount.toLocaleString("tr-TR", { minimumFractionDigits: 2, maximumFractionDigits: 2 }) + " TL");
                $("#couponDiscountLine").css("display", "flex");
                $("#appliedCouponsContainer").css("display", "flex");
            } else {
                $("#cartCouponDiscount").text("-0,00 TL");
                $("#couponDiscountLine").hide();
                $("#appliedCouponsContainer").hide();
            }

            if (typeof updateGrandTotalDisplay === "function") {
                updateGrandTotalDisplay();
            }
        },
        error: function (xhr) {
            console.error("Kuponlar yenilenirken hata oluştu:", xhr.status, xhr.responseText);
        }
    });
}