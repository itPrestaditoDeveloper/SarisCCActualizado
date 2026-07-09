function ShowModalBasicoNormal(Body) {
    CerrarModal();

    $('#CuerpoModalBasicoNormal').empty();//borrar el contenido para que no se este duplicando constantemente 

    $('#CuerpoModalBasicoNormal').append(Body); // Inserta el contenido de la vista parcial
    $('#ModalBasicoNormal').modal('show');    // Muestra el modal
}

function ShowModalBigScroll(data) {
    CerrarModal();

    console.log(`Entro aqui`);
    $("#MyModalContentBig").empty();
    $("#MyModalContentBig").html(data);
    $('#MyModalBig').modal({
        backdrop: 'static', // Evita cerrar haciendo clic fuera
        //keyboard: false     // Evita cerrar con tecla Esc
    });
    $("#MyModalBig").modal("show");
}

function ShowModalFullScren(data) {
    CerrarModal();

    console.log(`entro en la funcion`);
    $("#MyModalContenidoFullScreen").empty();
    $("#MyModalContenidoFullScreen").html(data);
    $("#MyModalFullScreen").modal("show");
}

function ShowModalDerecho(data) {
    CerrarModal();

    $("#ModalDerechaContenido").empty();
    $("#ModalDerechaContenido").html(data);
    $('#MyModalDerecha').modal({
        backdrop: 'static', // Evita cerrar haciendo clic fuera
        //keyboard: false     // Evita cerrar con tecla Esc
    });
    $("#MyModalDerecha").modal("show");
}



function CerrarModal() {
    //$('#ModalBasicoNormal').modal("hide");
    //$('#MyModalBig').modal("hide");


    // 👇 Cierra todos los modales abiertos
    $('.modal').modal('hide');
    $('.modal').removeClass('show');        // fuerza quitar show
    $('.modal-backdrop').remove();          // elimina todos los backdrop
    $('body').removeClass('modal-open');    // quita scroll-lock
    $('body').css('padding-right', '');     // quita inline padding

}