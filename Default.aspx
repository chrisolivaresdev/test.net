<%@ Page Language="C#" AutoEventWireup="true" CodeFile="Default.aspx.cs" Inherits="_Default" %>
<!DOCTYPE html>
<html lang="es">
<head>
    <meta charset="utf-8" />
    <title>Login - Prueba Técnica</title>
    <link href="Styles/style.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.6.0.min.js"></script>
    <script src="Scripts/app.js"></script>
</head>
<body>
    <div class="login-container">
        <h2>Inicio de Sesión</h2>
        <div id="loginError" class="error-msg" style="display:none;">Usuario o clave incorrectos</div>
        <form id="loginForm" onsubmit="event.preventDefault(); return login();">
            <div class="form-group">
                <label for="txtUser">Usuario:</label>
                <input type="text" id="txtUser" name="user" required title="Ingrese su nombre de usuario asignado" class="tooltip-elem" />
            </div>
            <div class="form-group">
                <label for="txtPwd">Contraseña:</label>
                <input type="password" id="txtPwd" name="pwd" required title="Ingrese la clave de acceso a su cuenta" class="tooltip-elem" />
            </div>
            <button type="submit" class="btn">Ingresar</button>
        </form>
    </div>
</body>
</html>
