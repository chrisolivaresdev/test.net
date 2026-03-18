<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Registros.aspx.cs" Inherits="Registros" %>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8" />
    <title>Mantenimiento de Clientes - Prueba Técnica</title>
    <link href="Styles/style.css?v=1" rel="stylesheet" />
    <link rel="stylesheet" href="https://code.jquery.com/ui/1.13.2/themes/base/jquery-ui.css" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="https://code.jquery.com/ui/1.13.2/jquery-ui.min.js"></script>
    <script src="Scripts/app.js?v=1"></script>
</head>
<body>
    <div class="header">
        <h1>Gestión de Clientes</h1>
        <div class="user-info">
            <span id="userName"></span> | <a href="#" onclick="logout()">Cerrar Sesión</a>
        </div>
    </div>
    
    <div class="container">
        <!-- Dashboard de Estadísticas -->
        <div class="stats-dashboard">
            <div class="stat-card">
                <span class="stat-label">Total Clientes</span>
                <span class="stat-value" id="statTotal">-</span>
            </div>
            <div class="stat-card">
                <span class="stat-label">Hombres</span>
                <span class="stat-value" id="statHombres">-</span>
                <small id="percHombres">0%</small>
            </div>
            <div class="stat-card">
                <span class="stat-label">Mujeres</span>
                <span class="stat-value" id="statMujeres">-</span>
                <small id="percMujeres">0%</small>
            </div>
        </div>

        <div class="toolbar">
            <input type="text" id="txtFilter" class="tooltip-elem" title="Ingrese texto para buscar por nombre o identificación" placeholder="Buscar por Nombre o Identificación..." />
            <button class="btn" onclick="loadGrid()">Buscar</button>
            <button class="btn btn-success" onclick="openForm()">Nuevo Cliente</button>
            <button class="btn btn-info" onclick="openReport()">Ver Reporte</button>
        </div>

        <div class="grid-container">
            <table id="tblClientes" class="table">
                <thead>
                    <tr>
                        <th>Cédula</th>
                        <th>Nombre</th>
                        <th>Género</th>
                        <th>Fecha Nac.</th>
                        <th>Estado Civil</th>
                        <th>Acciones</th>
                    </tr>
                </thead>
                <tbody>
                </tbody>
            </table>
        </div>
    </div>

    <div id="modalForm" class="modal" title="Registro de Cliente" style="display:none;">
        <form id="frmCliente" onsubmit="event.preventDefault(); saveCliente();">
            <input type="hidden" id="hdnId" value="0" />
            
            <div class="form-group">
                <label>Cédula:</label>
                <input type="text" id="txtCedula" required class="tooltip-elem" title="Escriba la cédula o DNI del cliente" />
            </div>
            <div class="form-group">
                <label>Nombre Completo:</label>
                <input type="text" id="txtNombre" required class="tooltip-elem" title="Escriba los nombres y apellidos del cliente" />
            </div>
            <div class="form-group">
                <label>Género:</label>
                <select id="ddlGenero" required class="tooltip-elem" title="Seleccione el sexo o género del cliente">
                    <option value="">Seleccione...</option>
                    <option value="M">Masculino</option>
                    <option value="F">Femenino</option>
                </select>
            </div>
            <div class="form-group">
                <label>Fecha de Nacimiento:</label>
                <input type="text" id="txtFechaNac" required readonly="readonly" class="tooltip-elem" title="Seleccione la fecha haciendo clic para abrir el calendario" />
            </div>
            <div class="form-group">
                <label>Estado Civil:</label>
                <select id="ddlEstadoCivil" required class="tooltip-elem" title="Seleccione el estado civil actual">
                </select>
            </div>
            <div class="modal-footer">
                <button type="submit" class="btn btn-success">Guardar</button>
                <button type="button" class="btn btn-danger" onclick="$('#modalForm').dialog('close');">Cancelar</button>
            </div>
        </form>
    </div>
    <div id="confirmDeleteDialog" title="Eliminar Registro" style="display:none;">
        <p><span class="ui-icon ui-icon-alert" style="float:left; margin:12px 12px 20px 0;"></span>¿Está seguro que desea eliminar este cliente permanentemente?</p>
    </div>
    <div id="toast-container" class="toast-container"></div>
    <div id="loader" class="loader-overlay" style="display:none;">
        <div class="spinner"></div>
    </div>
</body>
</html>
