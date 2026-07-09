// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

//esto para evitar que Bootstrap quite el scroll lock del modal padre
$(document).on('shown.bs.modal', '#modalServicios', function () {
    $('body').addClass('modal-open');
});

$(document).on('hidden.bs.modal', '#modalServicios', function () {
    if ($('#MyModalBig').hasClass('show')) {
        $('body').addClass('modal-open');
    }
});

function ActualizarBloqueoScrollModal() {
    var hayModalAbierto = $('.modal.show').length > 0;

    if (hayModalAbierto) {
        $('html, body').addClass('saris-modal-lock');
        $('body').addClass('modal-open');
    } else {
        $('html, body').removeClass('saris-modal-lock');
        $('body').removeClass('modal-open');
    }
}

$(document).on('shown.bs.modal hidden.bs.modal', '#MyModalBig, #modalServicios', function () {
    setTimeout(ActualizarBloqueoScrollModal, 50);
});