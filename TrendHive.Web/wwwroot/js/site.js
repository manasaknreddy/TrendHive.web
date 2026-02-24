$(document).ready(function () {

    $("#hamburger").on("click", function () {
        $(this).toggleClass("active");
        $("#navMenu").toggleClass("active");
    });

    $("#searchIcon").on("click", function (e) {
        e.preventDefault();
        e.stopPropagation();

        $("#searchInput").toggleClass("active").focus();
    });

    $(document).on("click", function (e) {
        if (!$(e.target).closest(".nav-search").length) {
            $("#searchInput").removeClass("active");
        }
    });

});
