function openCart() {
    $("#cartDrawer").addClass("is-open");
    $("#drawerOverlay").addClass("is-active");
    $("body").css("overflow", "hidden");
}

function closeCart() {
    $("#cartDrawer").removeClass("is-open");
    $("#drawerOverlay").removeClass("is-active");
    $("body").css("overflow", "");
}

window.openCart = openCart;
window.closeCart = closeCart;

$(document).on("click", "#btnOpenCart", function (e) {
    e.preventDefault();
    openCart();
});

$(document).on("click", "#btnCloseCart, #drawerOverlay", function (e) {
    e.preventDefault();
    closeCart();
});

$(document).on("keydown", function (e) {
    if (e.key === "Escape" && $("#cartDrawer").hasClass("is-open")) {
        closeCart();
    }
});

function parsePrice(priceText) {
    const cleanStr = priceText
        .replace("TL", "")
        .replace(/\./g, "")
        .replace(",", ".")
        .trim();
    return parseFloat(cleanStr) || 0;
}

function formatPrice(amount) {
    return amount.toLocaleString("tr-TR", {
        minimumFractionDigits: 2,
        maximumFractionDigits: 2
    }) + " TL";
}

function updateCartTotals() {
    const items = $(".cart-item");
    if (!items.length) return;

    let totalCount = 0;
    let totalPrice = 0;

    items.each(function () {
        const qty = parseInt($(this).find(".cart-item__quantity").text(), 10) || 0;
        const price = parsePrice($(this).find(".cart-item__price").text());

        totalCount += qty;
        totalPrice += price * qty;
    });

    const formattedTotal = formatPrice(totalPrice);

    $("#cartDrawerCount").text(totalCount);
    $("#cartTotalHeader").text(formattedTotal);
    $("#cartDrawerTotal").text(formattedTotal);
}

$(function () {
    updateCartTotals();
});

$(function () {
    const $accountMenu = $("#accountMenu");
    const $accountDropdown = $("#accountDropdown");
    const $btnAccount = $("#btnAccount");

    if (!$accountMenu.length || !$accountDropdown.length) return;

    let closeTimer = null;

    const openDropdown = () => {
        clearTimeout(closeTimer);
        $accountDropdown.addClass("is-open");
        $btnAccount.attr("aria-expanded", "true");
    };

    const closeDropdown = () => {
        closeTimer = setTimeout(() => {
            $accountDropdown.removeClass("is-open");
            $btnAccount.attr("aria-expanded", "false");
        }, 200);
    };

    $accountMenu.on("mouseenter focusin", openDropdown);
    $accountMenu.on("mouseleave", closeDropdown);
    $accountMenu.on("focusout", function (e) {
        if (!$accountMenu.has(e.relatedTarget).length) {
            $accountDropdown.removeClass("is-open");
            $btnAccount.attr("aria-expanded", "false");
        }
    });
});