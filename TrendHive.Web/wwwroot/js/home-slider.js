document.addEventListener("DOMContentLoaded", function () {

    const slides = document.querySelectorAll(".slide");
    let current = 0;
    const intervalTime = 5000;
    let slideInterval;

    if (!slides.length) return;

    function typeWriter(el, speed = 80) {
        const text = el.getAttribute("data-fulltext");
        el.textContent = "";
        let i = 0;

        const timer = setInterval(() => {
            if (i < text.length) {
                el.textContent += text[i] === " " ? "\u00A0" : text[i];
                i++;
            } else {
                clearInterval(timer);
            }
        }, speed);
    }

    slides.forEach((slide, i) => {
        slide.style.opacity = i === 0 ? "1" : "0";
        const video = slide.querySelector("video");
        if (video && i !== 0) video.pause();
    });

    function showSlide(index) {
        slides.forEach((slide, i) => {
            const video = slide.querySelector("video");
            const title = slide.querySelector("h2");

            if (i === index) {
                slide.style.opacity = "1";
                if (video) video.play();
                if (title) typeWriter(title);
            } else {
                slide.style.opacity = "0";
                if (video) video.pause();
            }
        });
    }

    slideInterval = setInterval(() => {
        current = (current + 1) % slides.length;
        showSlide(current);
    }, intervalTime);

});


document.addEventListener("mousemove", function (e) {
    const cursor = document.querySelector(".custom-cursor");
    if (!cursor) return;

    // Move main cursor
    cursor.style.left = e.clientX + "px";
    cursor.style.top = e.clientY + "px";

    // Create trail
    const trail = document.createElement("div");
    trail.className = "cursor-trail";
    trail.style.left = e.clientX + "px";
    trail.style.top = e.clientY + "px";

    document.body.appendChild(trail);

    // Remove trail after animation
    setTimeout(() => {
        trail.remove();
    }, 600);
});

const devImg = document.querySelector(".developer-img");

if (devImg) {

    const original = devImg.src;
    const hover = devImg.getAttribute("data-hover");

    devImg.parentElement.addEventListener("mouseenter", () => {
        devImg.src = hover;
    });

    devImg.parentElement.addEventListener("mouseleave", () => {
        devImg.src = original;
    });

}


//to scroll the cards dynamically 

