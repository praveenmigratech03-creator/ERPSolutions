function showLoader() {
    var loader = document.getElementById("preloader");
    if (loader) {
        loader.style.display = "flex";
    }
}

function hideLoader() {
    var loader = document.getElementById("preloader");
    if (loader) {
        loader.style.display = "none";
    }
}
