<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="PaginaLogin.aspx.cs" Inherits="Tickets2.PaginaLogin" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
<!-- Bootstrap 5.3 -->
  <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
  <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

  <!-- Material Icons -->
  <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet">

  <!-- Roboto -->
  <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@300;400;500&display=swap" rel="stylesheet">
  <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
  <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>
<style>
    body {
      min-height: 100vh;
      font-family: 'Roboto', sans-serif;
      background: linear-gradient(135deg, #1e1e2f, #3f51b5);
      display: flex;
      align-items: center;
      justify-content: center;
    }

    .login-card {
      width: 100%;
      max-width: 420px;
      border-radius: 20px;
      box-shadow: 0 10px 30px rgba(0,0,0,.25);
      border: none;
    }

    .login-header {
      text-align: center;
      padding: 30px 20px 10px;
    }

    .login-header img {
      height: 200px;
      margin-bottom: 10px;
    }

    .login-header h4 {
      font-weight: 500;
      margin-bottom: 0;
    }

    .form-control {
      border-radius: 10px;
      padding-left: 40px;
    }

    .input-icon {
      position: absolute;
      top: 50%;
      left: 12px;
      transform: translateY(-50%);
      color: #6c757d;
    }

    .btn-primary {
      background-color: #3f51b5;
      border: none;
      border-radius: 10px;
      padding: 10px;
    }

    .btn-primary:hover {
      background-color: #303f9f;
    }

    .login-footer {
      text-align: center;
      font-size: 0.9rem;
    }
  </style>
<title></title>
</head>
<body>
    <div class="card login-card">

    <div class="login-header">
      <img src="imagenes/tickets.png" alt="Logo">
      <h4>Tickets de Servicio</h4>
      <p class="text-muted">Acceso al sistema</p>
    </div>

    <div class="card-body px-4 pb-4">
      <form>
        <div class="mb-3 position-relative">
          <span class="material-icons input-icon">person</span>
          <input type="text" class="form-control" placeholder="Usuario" id="txtUsuario">
        </div>

        <div class="mb-4 position-relative">
          <span class="material-icons input-icon">lock</span>
          <input type="password" class="form-control" placeholder="Contraseña" id="txtPassword">
        </div>

        <div class="d-grid mb-3">
            <select class="form-select" id="cmbTipo">
                <option value="0">Seleccionar...</option>
                <option value="1">Sistemas</option>
                <option value="5">Mantenimiento</option>
            </select>
        </div>

        <div class="d-grid mb-3">
          <button type="button" class="btn btn-primary" onclick="ValidaUsuario()">
            Iniciar Sesión
          </button>
        </div>

        

        <!--div class="login-footer">
          <a href="#" class="text-decoration-none">¿Olvidaste tu contraseña?</a>
        </div -->

      </form>
    </div>

  </div>
    <script>
        function ValidaUsuario() {
            var usr = $("#txtUsuario").val();
            var pas = $("#txtPassword").val();
            var tip = $("#cmbTipo").val();
            if ($.trim(usr) === "" || $.trim(pas) === "" || tip === "0") {
                const Toast = Swal.mixin({
                    toast: true,
                    position: "top-end",
                    showConfirmButton: false,
                    timer: 3000,
                    timerProgressBar: true,
                    didOpen: (toast) => {
                        toast.onmouseenter = Swal.stopTimer;
                        toast.onmouseleave = Swal.resumeTimer;
                    }
                });
                Toast.fire({
                    icon: "error",
                    title: "Favor de llenar todos los campos"
                });
                return;
            }

            var pageUrl = "procesos.asmx/ValidaUsuario";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ pass: $("#txtUsuario").val(), usu: $("#txtPassword").val(), depto: $("#cmbTipo").val() }),
                dataType: 'json',
                success: function (data) {
                    let val = data.d;
                    if (val > 0) {
                        if (tip === "1") {
                            sessionStorage.setItem("perId", val);
                            window.location.href = "Usuario.aspx";
                        } else {
                            sessionStorage.setItem("perId", val);
                            window.location.href = "Mantenimiento.aspx";
                        }


                    }
                    else {
                        const Toast = Swal.mixin({
                            toast: true,
                            position: "top-end",
                            showConfirmButton: false,
                            timer: 3000,
                            timerProgressBar: true,
                            didOpen: (toast) => {
                                toast.onmouseenter = Swal.stopTimer;
                                toast.onmouseleave = Swal.resumeTimer;
                            }
                        });
                        Toast.fire({
                            icon: "error",
                            title: "Usuario no valido"
                        });
                    }
                },
                error: function (data, success, error) {
                    console.error(data.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }
    </script>
</body>
</html>
