document.getElementById("imageInput").addEventListener("change", function (event) {

    var file = event.target.files[0];

    if (file) {
        var reader = new FileReader();

        reader.onload = function (e) {
            document.getElementById("previewImage").src = e.target.result;
        }

        reader.readAsDataURL(file);
    }

});