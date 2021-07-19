function icono(e) {

    if (e.rowType === "data" && e.column.command === "edit") {

        var $links = e.cellElement.find(".dx-link");

        $links.text("");

        $links.filter(".dx-link-edit").addClass("dx-icon-edit");
        $links.filter(".dx-link-delete").addClass("dx-icon-trash");

    }

    if (e.rowType == 'header') {
        e.cellElement.css("backgroundColor", "#1c3faa");
        e.cellElement.css("color", "#fff");
    }

}

function fondo(e) {
    if (e.rowType == 'header') {
        e.cellElement.css("backgroundColor", "#1c3faa");
        e.cellElement.css("color", "#fff");
    }
}

// Funciones para el boton de inicio
function nuevoUsuario() {
    $('#gridUsuario').dxDataGrid("instance").addRow();
}

function nuevaCategoria() {
    $('#gridCategoria').dxDataGrid("instance").addRow();
}

function nuevoPersonal() {
    $('#gridPersonal').dxDataGrid("instance").addRow();
}

function nuevoPuesto() {
    $('#gridPuesto').dxDataGrid("instance").addRow();
}

