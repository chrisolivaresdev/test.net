$(document).ready(function () {
    // 1. Tooltips
    if ($.fn.tooltip) {
        $(document).tooltip({
            items: ".tooltip-elem",
            position: { my: "left+15 center", at: "right center" },
            show: { effect: "fade", duration: 250 }
        });
    }

    // 2. Datepicker
    if ($.fn.datepicker && $("#txtFechaNac").length > 0) {
        $("#txtFechaNac").datepicker({
            dateFormat: "dd/mm/yy",
            changeMonth: true,
            changeYear: true,
            yearRange: "-100:+0"
        });
    }

    // 3. Inicialización de Datos
    if ($("#tblClientes").length > 0) {
        loadEstadosCiviles();
        loadGrid();
        loadStats(); // Dashboard Inicial

        let userName = getCookie("UserName");
        if (userName) {
            $("#userName").text("Usuario: " + userName);
        }
    }

    // 4. Validación en Tiempo Real
    $(".form-group input, .form-group select").on("input change", function () {
        if ($(this).val().trim() !== "") {
            $(this).removeClass("invalid");
        }
    });

    // 5. Restricción Numérica para Cédula
    $("#txtCedula").on("keypress", function (e) {
        if (e.which < 48 || e.which > 57) {
            return false;
        }
    });
});

// --- UI HELPERS ---

function showToast(message, type = "success") {
    var toast = $('<div class="toast toast-' + type + '">' + message + '</div>');
    $("#toast-container").append(toast);
    setTimeout(function () {
        toast.fadeOut(500, function () { $(this).remove(); });
    }, 3000);
}

function showLoader(show) {
    if (show) $("#loader").fadeIn(200);
    else $("#loader").fadeOut(200);
}

// --- LOGIC ---

function login() {
    var user = $("#txtUser").val();
    var pwd = $("#txtPwd").val();

    showLoader(true);
    $.ajax({
        type: "POST",
        url: "Default.aspx/Authenticate",
        data: JSON.stringify({ user: user, pwd: pwd }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            showLoader(false);
            if (response.d) {
                window.location.href = "Registros.aspx";
            } else {
                $("#loginError").show();
            }
        },
        error: function () {
            showLoader(false);
            showToast("Error de conexión", "error");
        }
    });
}

function logout() {
    document.cookie = "AuthToken=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
    document.cookie = "UserName=; expires=Thu, 01 Jan 1970 00:00:00 UTC; path=/;";
    window.location.href = "Default.aspx";
}

function loadStats() {
    $.ajax({
        type: "POST",
        url: "Registros.aspx/GetDashboardStats",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var s = response.d;
            if (s) {
                $("#statTotal").text(s.totalClientes);
                $("#statHombres").text(s.totalHombres);
                $("#statMujeres").text(s.totalMujeres);
                $("#percHombres").text(s.hombrePorcentaje);
                $("#percMujeres").text(s.mujerPorcentaje);
            }
        }
    });
}

function loadEstadosCiviles() {
    $.ajax({
        type: "POST",
        url: "Registros.aspx/GetEstadosCiviles",
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            var options = '<option value="">Seleccione...</option>';
            $.each(response.d, function (i, item) {
                options += '<option value="' + item.id_estado + '">' + item.descripcion + '</option>';
            });
            $("#ddlEstadoCivil").html(options);
        }
    });
}

function loadGrid() {
    var filtro = $("#txtFilter").val();
    showLoader(true);
    $.ajax({
        type: "POST",
        url: "Registros.aspx/GetClientes",
        data: JSON.stringify({ filtro: filtro }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            showLoader(false);
            var tbody = "";
            $.each(response.d, function (i, item) {
                var fechaStr = new Date(parseInt(item.fecha_nac.substr(6))).toLocaleDateString('es-ES');
                var genStr = item.genero === 'M' ? 'Masculino' : 'Femenino';

                tbody += '<tr style="display:none;">';
                tbody += '<td>' + item.cedula + '</td>';
                tbody += '<td>' + item.nombre + '</td>';
                tbody += '<td>' + genStr + '</td>';
                tbody += '<td>' + fechaStr + '</td>';
                tbody += '<td>' + item.estado_civil_desc + '</td>';
                tbody += '<td>';
                tbody += '<button class="btn btn-info" onclick="editCliente(' + item.id_clie + ')">Editar</button>';
                tbody += '<button class="btn btn-danger" onclick="deleteCliente(' + item.id_clie + ')">Eliminar</button>';
                tbody += '</td>';
                tbody += '</tr>';
            });
            $("#tblClientes tbody").html(tbody);
            $("#tblClientes tbody tr").fadeIn(300);
        },
        error: function () { showLoader(false); }
    });
}

function openForm() {
    $("#hdnId").val("0");
    $("#frmCliente")[0].reset();
    $(".invalid").removeClass("invalid");
    $("#modalForm").dialog({
        width: 400,
        modal: true,
        resizable: false
    });
}

function validateForm() {
    var isValid = true;
    $("#frmCliente [required]").each(function () {
        var val = $(this).val();
        if (val === null || val.trim() === "") {
            $(this).addClass("invalid");
            isValid = false;
        } else {
            $(this).removeClass("invalid");
        }
    });
    if (!isValid) {
        showToast("Por favor complete los campos obligatorios", "error");
    }
    return isValid;
}

function saveCliente() {
    if (!validateForm()) return;

    var data = {
        id: parseInt($("#hdnId").val()),
        cedula: $("#txtCedula").val(),
        nombre: $("#txtNombre").val(),
        genero: $("#ddlGenero").val(),
        fecha_nac: $("#txtFechaNac").val(),
        id_estado_civil: parseInt($("#ddlEstadoCivil").val())
    };

    showLoader(true);
    $.ajax({
        type: "POST",
        url: "Registros.aspx/SaveCliente",
        data: JSON.stringify(data),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            showLoader(false);
            if (response.d) {
                showToast("¡Registro guardado con éxito!");
                $("#modalForm").dialog("close");
                loadGrid();
                loadStats();
            } else {
                showToast("Error al guardar el registro", "error");
            }
        },
        error: function () { showLoader(false); }
    });
}

function editCliente(id) {
    showLoader(true);
    $.ajax({
        type: "POST",
        url: "Registros.aspx/GetCliente",
        data: JSON.stringify({ id: id }),
        contentType: "application/json; charset=utf-8",
        dataType: "json",
        success: function (response) {
            showLoader(false);
            var item = response.d;
            if (item) {
                $("#hdnId").val(item.id_clie);
                $("#txtCedula").val(item.cedula);
                $("#txtNombre").val(item.nombre);
                $("#ddlGenero").val(item.genero);

                var fecha = new Date(parseInt(item.fecha_nac.substr(6)));
                var day = ("0" + fecha.getDate()).slice(-2);
                var month = ("0" + (fecha.getMonth() + 1)).slice(-2);
                $("#txtFechaNac").val(day + "/" + month + "/" + fecha.getFullYear());

                $("#ddlEstadoCivil").val(item.id_estado_civil);

                $("#modalForm").dialog({ width: 400, modal: true, resizable: false });
            }
        },
        error: function () { showLoader(false); }
    });
}

function deleteCliente(id) {
    $("#confirmDeleteDialog").dialog({
        resizable: false,
        height: "auto",
        width: 400,
        modal: true,
        buttons: {
            "Eliminar": function () {
                var dialog = $(this);
                showLoader(true);
                $.ajax({
                    type: "POST",
                    url: "Registros.aspx/DeleteCliente",
                    data: JSON.stringify({ id: id }),
                    contentType: "application/json; charset=utf-8",
                    dataType: "json",
                    success: function (response) {
                        showLoader(false);
                        dialog.dialog("close");
                        if (response.d) {
                            showToast("Registro eliminado");
                            loadGrid();
                            loadStats();
                        } else {
                            showToast("Error al eliminar", "error");
                        }
                    },
                    error: function () { showLoader(false); dialog.dialog("close"); }
                });
            },
            "Cancelar": function () {
                $(this).dialog("close");
            }
        }
    });
}

function getCookie(name) {
    var match = document.cookie.match(new RegExp('(^| )' + name + '=([^;]+)'));
    if (match) return match[2];
}

function openReport() {
    var filter = $("#txtFilter").val();
    window.open("Reporte.aspx?filtro=" + encodeURIComponent(filter), "_blank");
}
