function toggleWishlist(element) {
    element.classList.toggle("active");
}

document.addEventListener("click", function (e) {

    let btn = e.target.closest(".add-cart-btn");

    if (btn) {

        let id = btn.getAttribute("data-id");

        let token = document.querySelector('input[name="__RequestVerificationToken"]').value;

        fetch('/Cart/AddToCart', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': token
            },
            body: JSON.stringify({
                ProductId: parseInt(id)
            })
        })
            .then(response => response.json())
            .then(data => {

                if (data === "Success") {
                    showCartOverlay("Product Added To Cart 🛒");

                }
                else {
                    showToast(data);
                }

            })
            .catch(() => {
                showToast("Failed to Add ❌");
            });

    }

});

function showCartOverlay(message) {

    let overlay = document.getElementById("cartOverlay");
    let msg = overlay.querySelector(".cart-message");

    msg.innerText = message;

    overlay.classList.add("show");

    setTimeout(function () {
        overlay.classList.remove("show");
    }, 2000);
}
