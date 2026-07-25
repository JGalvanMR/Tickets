<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Usuario.aspx.cs" Inherits="Tickets2.Usuario" %>

<DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta http-equiv="Content-Type" content="text/html; charset=utf-8" />
    <title>Dashboard - Tickets de Soporte</title>
    <meta name="viewport" content="width=device-width, initial-scale=1" />

    <!-- Bootstrap 5.3 -->
    <link href="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/css/bootstrap.min.css" rel="stylesheet">
    <script src="https://cdn.jsdelivr.net/npm/bootstrap@5.3.3/dist/js/bootstrap.bundle.min.js"></script>

    <!-- Google Material Icons -->
    <link href="https://fonts.googleapis.com/icon?family=Material+Icons" rel="stylesheet">

    <!-- Google Fonts (Material Design) -->
    <link href="https://fonts.googleapis.com/css2?family=Roboto:wght@300;400;500&display=swap" rel="stylesheet">

    <script src="https://ajax.googleapis.com/ajax/libs/jquery/3.7.1/jquery.min.js"></script>
    <script src="https://cdn.jsdelivr.net/npm/sweetalert2@11"></script>

    <!-- Flatpickr -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/flatpickr.min.css">

    <!-- Tema Material -->
    <link rel="stylesheet" href="https://cdn.jsdelivr.net/npm/flatpickr/dist/themes/material_blue.css">

    <!-- Flatpickr JS -->
    <script src="https://cdn.jsdelivr.net/npm/flatpickr"></script>

    <!-- Español -->
    <script src="https://cdn.jsdelivr.net/npm/flatpickr/dist/l10n/es.js"></script>


    <style>
        body {
            min-height: 100vh;
            font-family: 'Roboto', sans-serif;
            background-color: #f4f6f9;
        }

        /* SIDEBAR */
        .sidebar {
            width: 260px;
            height: 100vh;
            background: #1e1e2f;
            transition: width .3s ease;
            overflow: hidden;
        }

            .sidebar.collapsed {
                width: 80px;
            }

        /* LOGO */
        .sidebar-logo {
            border-bottom: 1px solid rgba(255,255,255,.1);
        }

        .logo-img {
            height: 36px;
        }

        /* LINKS */
        .sidebar a {
            color: #cfd2dc;
            text-decoration: none;
            border-radius: 8px;
            padding: 10px 14px;
            display: flex;
            align-items: center;
            gap: 12px;
            white-space: nowrap;
        }

            .sidebar a:hover {
                background-color: rgba(255,255,255,.08);
                color: #fff;
            }

        /* TEXTO OCULTO CUANDO COLAPSA */
        .sidebar.collapsed .link-text,
        .sidebar.collapsed .brand-text {
            display: none;
        }

        .sidebar.collapsed a {
            justify-content: center;
        }

        /* BOTÓN */
        .btn-toggle {
            background: transparent;
            border: none;
        }

        /* HEADER */
        header {
            background: #ffffff;
            border-bottom: 1px solid #e0e0e0;
        }

        .logo {
            height: 42px;
        }

        /* CARDS */
        .card {
            border: none;
            border-radius: 16px;
            box-shadow: 0 4px 12px rgba(0,0,0,.08);
        }

        /* TABLE */
        .table thead {
            background: #f1f3f6;
        }

        .table a {
            font-weight: 500;
            text-decoration: none;
        }

        /* BUTTONS */
        .btn-primary {
            background-color: #3f51b5;
            border: none;
            border-radius: 8px;
        }

            .btn-primary:hover {
                background-color: #303f9f;
            }

        /* MODAL */
        .modal-content {
            border-radius: 16px;
            border: none;
        }

        .form-control, .form-select {
            border-radius: 8px;
        }

        .page-link {
            border-radius: 8px;
            margin: 0 4px;
            color: #3f51b5;
        }

        .page-item.active .page-link {
            background-color: #3f51b5;
            border-color: #3f51b5;
        }

        .required {
            color: #f44336; /* Rojo Material */
            font-weight: 500;
            margin-left: 4px;
        }

        .flatpickr-input {
            border-radius: 8px;
        }

        .form-control:disabled,
        .form-select:disabled {
            background-color: #f5f5f5;
            color: #9e9e9e;
            cursor: not-allowed;
        }

        .textarea-sm {
            font-size: 0.65rem;
            line-height: 1.4;
        }

            .textarea-sm::placeholder {
                font-size: 0.65rem;
                color: #9e9e9e;
            }

        .chat-container {
            max-height: 360px;
            overflow-y: auto;
            padding: 12px;
            background-color: #f5f5f5;
            border-radius: 12px;
        }

        /* Mensaje base */
        .chat-message {
            margin-bottom: 12px;
            display: flex;
            flex-direction: column;
        }

            /* Sistema */
            .chat-message.system {
                text-align: center;
                color: #757575;
                font-size: 0.8rem;
            }

            /* Usuario */
            .chat-message.user .chat-bubble {
                align-self: flex-end;
                background-color: #3f51b5;
                color: #fff;
            }

            /* Soporte */
            .chat-message.support .chat-bubble {
                align-self: flex-start;
                background-color: #e0e0e0;
                color: #333;
            }

        /* Burbuja */
        .chat-bubble {
            padding: 10px 14px;
            border-radius: 16px;
            max-width: 75%;
            font-size: 0.85rem;
        }

        /* Metadata */
        /*.chat-meta {
      font-size: 0.7rem;
      color: #757575;
      margin-top: 2px;
    }*/

        .chat-message.user .chat-meta {
            font-size: 0.7rem;
            color: #757575;
            margin-top: 2px;
            text-align: right;
        }

        .chat-message.support .chat-meta {
            font-size: 0.7rem;
            color: #757575;
            margin-top: 2px;
            text-align: left;
        }

        .textarea-sm2 {
            font-size: 0.85rem;
            resize: none;
        }
    </style>
</head>
<body>
    <div class="d-flex">

        <!-- SIDEBAR -->
        <aside id="sidebar" class="sidebar d-flex flex-column text-white">

            <!-- LOGO + BOTÓN -->
            <div class="sidebar-logo d-flex align-items-center justify-content-between px-3 py-3">
                <div class="d-flex align-items-center gap-2 sidebar-brand">
                    <!-- img src="https://via.placeholder.com/40"
           alt="Logo"
           class="logo-img" -->
                    <span class="brand-text fw-medium">Soporte TI</span>
                </div>

                <button class="btn btn-sm btn-toggle text-white" onclick="toggleSidebar()">
                    <span class="material-icons">menu</span>
                </button>
            </div>

            <!-- MENÚ -->
            <ul class="nav flex-column gap-2 px-2 mt-3">
                <li>
                    <a href="PaginaLogin.aspx">
                        <span class="material-icons">home</span>
                        <span class="link-text">Inicio</span>
                    </a>
                </li>
                <li>
                    <a href="#" id="Solicitados">
                        <span class="material-icons">confirmation_number</span>
                        <span class="link-text">Tickets: (<span id="countSoli"></span>)</span>
                    </a>
                </li>
                <li>
                    <a href="#" id="Asignados">
                        <span class="material-icons">assignment_turned_in</span>
                        <span class="link-text">Asignados: (<span id="countAsig"></span>)</span>
                    </a>
                </li>
                <li>
                    <a href="#" id="Finalizados">
                        <span class="material-icons">done_all</span>
                        <span class="link-text">Finalizados</span>
                    </a>
                </li>
            </ul>

        </aside>

        <!-- CONTENT -->
        <div class="flex-grow-1">

            <!-- HEADER -->
            <header class="d-flex justify-content-between align-items-center  px-4 py-3">
                <h4 class="mb-0 fw-medium">Tickets de Soporte</h4>
                <%--<h6 class="mb-0 fw-medium">Solicitados: </div></h6>
      <h6 class="mb-0 fw-medium">Asignados: </div></h6>--%>
                <img src="imagenes/logo.png" class="logo" alt="Logo">
            </header>
            <input type="hidden" id="perId">
            <input type="hidden" id="perAdm">
            <!-- MAIN  onclick="NuevoTicket()"-->
            <main class="p-4">
                <div class="card">
                    <div class="card-header bg-white d-flex justify-content-between align-items-center">
                        <span class="fw-medium">Tickets</span>
                        <button class="btn btn-primary btn-sm" id="refrescar">
                            <span class="material-icons fs-6 me-1">refresh</span>Recargar
                        </button>
                        <button class="btn btn-primary btn-sm" data-bs-toggle="modal" data-bs-target="#ticketModal">
                            <span class="material-icons fs-6 me-1">add</span> Nuevo Ticket
                        </button>
                    </div>
                    <div class="card-body">
                        <div class="input-group mb-3">
                            <span class="input-group-text">
                                <span class="material-icons">search</span>
                            </span>
                            <input
                                type="text"
                                id="txtBuscar"
                                class="form-control"
                                placeholder="Buscar por folio, categoria, servicio, atiende, levanto, estatus o incidente">
                        </div>
                        <div class="table-responsive">
                            <table class="table align-middle" id="tablaTickets">
                                <thead>
                                    <tr>
                                        <th><small>Folio</small></th>
                                        <th><small>Fecha</small></th>
                                        <th><small>Incidente</small></th>
                                        <th><small>Categoria</small></th>
                                        <th><small>Servicio</small></th>
                                        <th><small>Atiende</small></th>
                                        <th><small>Estimada</small></th>
                                        <th><small>Levanto</small></th>
                                        <th><small>Estatus</small></th>
                                        <th><small>FechaFin</small></th>
                                        <th><small>Duracion</small></th>
                                        <th><small>Coment</small></th>
                                    </tr>
                                </thead>
                                <tbody></tbody>
                                <!--tbody>
                <tr>
                  <td><a href="#" data-bs-toggle="modal" data-bs-target="#detalleModal">TCK-0001</a></td>
                  <td>Error en sistema</td>
                  <td>18/12/2025</td>
                  <td><span class="badge bg-warning">Abierto</span></td>
                </tr>
                <tr>
                  <td><a href="#" data-bs-toggle="modal" data-bs-target="#detalleModal">TCK-0002</a></td>
                  <td>Solicitud de acceso</td>
                  <td>17/12/2025</td>
                  <td><span class="badge bg-success">Finalizado</span></td>
                </tr>
              </tbody-->
                            </table>
                            <ul class="pagination justify-content-end" id="pagination"></ul>
                        </div>
                    </div>
                </div>
            </main>
        </div>
    </div>

    <!-- MODAL -->
    <div class="modal fade" id="ticketModal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title fw-medium">Captura de Ticket</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <form>
                        <div class="row g-3">
                            <div class="col-md-6">
                                <label class="form-label" for="cmbServicio">Categoria:</label>
                                <select class="form-select" id="cmbServicio" onchange="CargarCategorias()">
                                    <!-- option value="0">Seleccionar opcion...</*option>
                <option value="1">Soporte Tecnico</option>
                <option value="2">Programacion</option>
                <option value="3">Ajustes</option -->
                                </select>
                                <span class="required" id="errorCategoria">* Campo requerido </span>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="cmbCategoria">Tipo servicio:</label>
                                <select class="form-select" id="cmbCategoria">
                                </select>
                                <span class="required" id="errorServicio">* Campo requerido </span>
                            </div>
                            <div class="col-12">
                                <label class="form-label">Descripción</label>
                                <textarea class="form-control textarea-sm" rows="8" placeholder="Describe el problema" id="txtDescripcion"></textarea>
                                <span class="required" id="errorDescripcion">* Campo requerido </span>
                            </div>
                            <div class="col-12">
                                <label class="form-label" for="fileEvidencia">
                                    Evidencia (imagen)
                                </label>
                                <input class="form-control"
                                    type="file"
                                    id="fileEvidencia"
                                    accept="image/*">
                                <div class="form-text">
                                    Formatos permitidos: JPG, PNG. Tamaño máx. 5MB
                                </div>
                                <span class="required" id="errorImagen">* Seleccione una imagen </span>
                                <span class="required" id="errorExtension">* Extension de archivo no permitido </span>
                                <span class="required" id="errorSize">* Tamaño me imagen superior al permitido </span>
                            </div>
                        </div>
                    </form>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cancelar</button>
                    <button type="button" class="btn btn-primary" onclick="GuardarTicket()">Guardar Ticket</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="detalleModal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title fw-medium">Detalle de Ticket</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <form>

                        <div class="row g-3">
                            <div class="col-12">
                                <label class="form-label" for="txtDescripcionC">Descripción</label>
                                <textarea class="form-control textarea-sm" rows="8" placeholder="Describe el problema" id="txtDescripcionC"></textarea>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtAsignadoC">Asignado A:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtAsignadoC">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtFechaC">Fecha Ticket:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtFechaC">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtFechaEstimadaC">Fecha Estimada:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtFechaEstimadaC">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtFechaFinC">Fecha Finalizado:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtFechaFinC">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtDuracionC">Duracion:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtDuracionC">
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="btnVerImagen">Imagen:</label><input type="text" id="ImagePath">
                                <button type="button" class="form-control btn btn-success" id="btnVerImagen" onclick="abrirImagen()">Ver imagen</button>
                            </div>
                            <!-- div class="col-12">
              <label class="form-label" for="fileEvidencia">
                Evidencia (imagen)
              </label>
              <input class="form-control"
                     type="file"
                     id="fileEvidencia"
                     accept="image/*">
              <div class="form-text">
                Formatos permitidos: JPG, PNG. Tamaño máx. 5MB
              </div>
            </div-->
                        </div>
                    </form>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                    <!--button type="button" class="btn btn-primary">Guardar Ticket</button-->
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="adminModal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title fw-medium">Asignacion / Finalizacion de Ticket</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <form>
                        <div class="row g-3">
                            <input type="hidden" id="txtEstado" value="" />
                            <div class="col-md-6">
                                <label class="form-label" for="txtFolioTicket">Folio:</label>
                                <input type="text" class="form-control" placeholder="Folio ticket" id="txtFolioTicket" readonly>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtLevantoTicket">Levanto:</label>
                                <input type="text" class="form-control" placeholder="Folio ticket" id="txtLevantoTicket" readonly>
                            </div>
                            <div class="col-12">
                                <label class="form-label" for="txtDescripcionAdm">Descripción</label>
                                <textarea class="form-control textarea-sm" rows="8" placeholder="Describe el problema" id="txtDescripcionAdm" readonly></textarea>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="cmbAdministrador">Asignar a:</label>
                                <select class="form-select" id="cmbAdministrador">
                                </select>
                                <span class="required" id="errorAdmin">* Campo requerido </span>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtFechaAdm">Fecha Ticket:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtFechaAdm" readonly>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtFechaEstimadaAdm">Fecha Estimada:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtFechaEstimadaAdm" readonly>
                                <span class="required" id="errorEstimada">* Campo requerido </span>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtFechaFinAdm">Fecha Finalizado:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtFechaFinAdm" readonly>
                                <span class="required" id="errorFin">* Campo requerido </span>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="txtDuracionAdm">Duracion:</label>
                                <input class="form-control"
                                    type="text"
                                    id="txtDuracionAdm" readonly>
                            </div>
                            <div class="col-md-6">
                                <label class="form-label" for="btnVerImagenAdm">Imagen:</label><input type="text" id="ImagePathAdm">
                                <button type="button" class="form-control btn btn-success" id="btnVerImagenAdm" onclick="abrirImagenAdm()">Ver imagen</button>
                            </div>
                        </div>
                    </form>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
                    <button type="button" class="btn btn-primary" onclick="GuardarEstatus()" id="btnGuardarAsig">Guardar Ticket</button>
                    <button type="button" class="btn btn-primary" onclick="GuardarEstatus()" id="btnGuardarFin">Finalizar Ticket</button>
                </div>
            </div>
        </div>
    </div>

    <div class="modal fade" id="comentModal" tabindex="-1">
        <div class="modal-dialog modal-lg modal-dialog-centered">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title fw-medium">Comentarios</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                </div>
                <div class="modal-body">
                    <form>
                        <div class="col-12">
                            <label class="form-label" for="txtFolioT">Folio:</label>
                            <input type="text" class="form-control" placeholder="Folio ticket" id="txtFolioT" readonly>
                        </div>
                        <div class="col-12">
                            <label class="form-label" for="txtLevantoT">Folio:</label>
                            <input type="text" class="form-control" placeholder="Folio ticket" id="txtLevantoT" readonly>
                        </div>
                        <div class="col-12">
                            <label class="form-label" for="txtFechaTick">Fecha:</label>
                            <input class="form-control" type="text" id="txtFechaTick" readonly>
                        </div>
                        <!-- CHAT -->
                        <div class="mt-3">

                            <div class="chat-container" id="chatContainer">

                                <!-- Mensaje sistema -->
                                <div class="chat-message system">
                                    <span class="material-icons">info</span>
                                    Comentarios
                                </div>

                                <!-- Mensaje usuario -->
                                <!--div class="chat-message user">
                  <div class="chat-bubble">
                    Buen día, el sistema no me permite ingresar desde ayer.
                  </div>
                  <small class="chat-meta">Juan Pérez · 18/12/2025 10:16</small>
                </div-->

                                <!-- Mensaje soporte -->
                                <!--div class="chat-message support">
                  <div class="chat-bubble">
                    Hola Juan, estamos revisando el problema. ¿Podrías indicarnos qué navegador utilizas?
                  </div>
                  <small class="chat-meta">Soporte TI · 18/12/2025 10:20</small>
                </div-->

                                <!-- Mensaje usuario -->
                                <!--div class="chat-message user">
                  <div class="chat-bubble">
                    Uso Google Chrome versión actual.
                  </div>
                  <small class="chat-meta">Juan Pérez · 18/12/2025 10:22</small>
                </div-->

                                <!-- Mensaje soporte -->
                                <!-- div class="chat-message support">
                  <div class="chat-bubble">
                    Perfecto, en unos momentos te confirmamos la solución.
                  </div>
                  <small class="chat-meta">Soporte TI · 18/12/2025 10:25</small>
                </ -->

                            </div>
                            <div class="input-group mt-2">
                                <textarea
                                    id="txtNuevoComentario"
                                    class="form-control textarea-sm2"
                                    rows="2"
                                    placeholder="Escribe un comentario...">
                </textarea>
                                <button
                                    class="btn btn-primary"
                                    type="button"
                                    id="btnEnviarComentario">
                                    <span class="material-icons">send</span>
                                </button>
                            </div>
                        </div>
                    </form>
                </div>
                <!--div class="modal-footer">
        <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Cerrar</button>
        <button type="button" class="btn btn-primary" onclick="GuardarEstatus()" id="btnGuardarConmet">Enviar</button>
      </div-->
            </div>
        </div>
    </div>

    <script>
        function toggleSidebar() {
            document.getElementById('sidebar').classList.toggle('collapsed');
        }


        flatpickr("#txtFechaEstimadaAdm", {
            enableTime: true,
            time_24hr: true,
            dateFormat: "d/m/Y H:i",//"Y-m-d H:i",
            locale: "es",
            allowInput: false
        });

        /*flatpickr("#txtFechaFinAdm", {
            enableTime: true,
            time_24hr: true,
            dateFormat: "d/m/Y H:i",//"Y-m-d H:i",
            locale: "es",
            allowInput: false
        });*/

        /*const datos = {
          1: ["Conexion","Hardware","Software"],
          2: ["SIPGAB","SISEMP","SISMAN","SISAGUI","SISEMPAGUI","Calidad","Embarques"],
          3: ["Produccion","Ventas","Almacen","Compras","Embarques","Quejas"]
        };
        
        const servicio = document.getElementById("cmbServicio");
        const categoria = document.getElementById("cmbCategoria");
        
        servicio.addEventListener("change", function(){
          categoria.innerHTML = "";
          const catego = this.value;
          if(catego && datos[catego]){
              const option2 = document.createElement("option");
              option2.textContent = "Seleccionar opcion...";
              categoria.appendChild(option2);
              datos[catego].forEach(item => {
                  const option = document.createElement("option");
                  option.value = item.toLowerCase();
                  option.textContent = item;
                  categoria.appendChild(option);
              });
          } else {
              const option = document.createElement("option");
              option.textContent = "Seleccionar opcion...";
              categoria.appendChild(option);
          }
        });*/

        function CargarServicios() {
            var pageUrl = "procesos.asmx/CargarServicios";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({}),
                dataType: 'json',
                success: function (data) {
                    let items = data.d;
                    let combo = $('#cmbServicio');
                    combo.empty();
                    $.each(items, function (index, item) {
                        combo.append($('<option>', {
                            value: item.Id,
                            text: item.Nombre
                        }));
                    });
                },
                error: function (data, success, error) {
                    console.error(data.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        function CargarCategorias() {
            var pageUrl = "procesos.asmx/CargarCategorias";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ id: $("#cmbServicio").val() }),
                dataType: 'json',
                success: function (data) {
                    let items = data.d;
                    let combo = $('#cmbCategoria');
                    combo.empty();
                    $.each(items, function (index, item) {
                        combo.append($('<option>', {
                            value: item.Id,
                            text: item.Nombre
                        }));
                    });
                },
                error: function (data, success, error) {
                    console.error(data.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        function ListadoTicketsUsuario() {
            let idPer = $("#perId").val();
            let admin = $("#perAdm").val();
            var pageUrl = "procesos.asmx/ListadoTicketsUsuario";
            if (admin === "Administrador")
                idPer = 0;
            //console.log(admin);
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ id: idPer }),
                dataType: 'json',
                success: function (dataL) {
                    let items = dataL.d;
                    console.log(items);
                    let tbody = $("#tablaTickets tbody");
                    tbody.empty();
                    $.each(items, function (index, item) {

                        let estado = item.Estatus;
                        console.log(estado);
                        var td = "";
                        /*if (estado === "Finalizado")
                            td = '<span class="badge bg-success">Finalizado</span>';
                        if (estado === "Asignado")
                            td = '<span class="badge bg-warning">Asignado</span>';
                        if (estado === "Solicitado")
                            td = '<span class="badge bg-success">Pendiente</span>';*/
                        if (t.Estado === "Finalizado") {
                            if ($("#perAdm").val() === "Administrador") {
                                td = '<a href="#" data-bs-toggle="modal" data-bs-target="#adminModal" data-folioid="' + item.Id + '" data-estado="finalizado"><span class="badge bg-success">Finalizado</span></a>';
                            } else {
                                td = '<span class="badge bg-success">Finalizado</span>';
                            }
                        }
                        if (t.Estado === "Asignado") {
                            if ($("#perAdm").val() === "Administrador") {
                                td = '<a href="#" data-bs-toggle="modal" data-bs-target="#adminModal" data-folioid="' + item.Id + '" data-estado="asignado" ><span class="badge bg-warning">Asignado</span></a>';
                            } else {
                                td = '<span class="badge bg-warning">Asignado</span>';
                            }
                        }
                        if (t.Estado === "Solicitado") {
                            if ($("#perAdm").val() === "Administrador") {
                                td = '<a href="#" data-bs-toggle="modal" data-bs-target="#adminModal" data-folioid="' + item.Id + '" data-estado="solicitado"><span class="badge bg-primary">Solicitado</span></a>';
                            } else {
                                td = '<span class="badge bg-primary">Solicitado</span>';
                            }
                        }

                        let row = '<tr>' +
                            '<td><a href="#" class="seleccionar" data-bs-toggle="modal" data-bs-target="#detalleModal" data-folio="' + item.Id + '">' + item.Id + '</a></td>' +
                            '<td>' + item.Fecha + '</td>' +
                            '<td>' + item.Categoria + '</td>' +
                            '<td>' + item.Servicio + '</td>' +
                            '<td>' + item.Atiende + '</td>' +
                            '<td>' + item.Estimada + '</td>' +
                            '<td>' + item.Levanto + '</td>' +
                            '<td>' + td + '</td>' +
                            '<td><a href="#" data-bs-toggle="modal" data-bs-target="comentModal" data-foliocom="' + item.Id + '" data-com="comentario" data-fchtick="' + item.Fecha + '" title="Ver comentarios"><span class="material-icons text-primary">mark_unread_chat_alt</span></a></td>';
                        '</tr>';
                        tbody.append(row);
                    });
                },
                error: function (dataL, success, error) {
                    console.error(dataL.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        let page = 1;
        let pageSize = 10;
        function cargarTickets(p = 1, t) {
            let idPer = $("#perId").val();
            //console.log("dto:" + $("#perId").val());
            page = p;
            if (t == 3)
                pageSize = 6;
            else
                pageSize = 10;
            fetch('procesos.asmx/ObtenerListadoTickets', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json; charset=utf-8' },
                body: JSON.stringify({ id: idPer, page: page, pageSize: pageSize, filtro: document.getElementById("txtBuscar").value, tipo: t })
            })
                .then(r => r.json())
                .then(r => {
                    const res = r.d;
                    const tbody = document.querySelector("#tablaTickets tbody");
                    tbody.innerHTML = '';

                    res.Data.forEach(t => {
                        var td = "";
                        if (t.Estado === "Finalizado") {
                            if ($("#perAdm").val() === "Administrador") {
                                td = '<a href="#" data-bs-toggle="modal" data-bs-target="#adminModal" data-folioid="' + t.Id + '" data-estado="finalizado" data-levanto="' + t.Levanto + '"><span class="badge bg-success">Finalizado</span></a>';
                            } else {
                                td = '<span class="badge bg-success">Finalizado</span>';
                            }
                        }
                        if (t.Estado === "Asignado") {
                            if ($("#perAdm").val() === "Administrador") {
                                td = '<a href="#" data-bs-toggle="modal" data-bs-target="#adminModal" data-folioid="' + t.Id + '" data-estado="asignado" data-levanto="' + t.Levanto + '"><span class="badge bg-warning">Asignado</span></a>';
                            } else {
                                td = '<span class="badge bg-warning">Asignado</span>';
                            }
                        }
                        if (t.Estado === "Solicitado") {
                            if ($("#perAdm").val() === "Administrador") {
                                td = '<a href="#" data-bs-toggle="modal" data-bs-target="#adminModal" data-folioid="' + t.Id + '" data-estado="solicitado" data-levanto="' + t.Levanto + '"><span class="badge bg-primary">Solicitado</span></a>';
                            } else {
                                td = '<span class="badge bg-primary">Solicitado</span>';
                            }
                        }

                        var td2 = "";
                        console.log("tipo: " + t.Tipo);
                        if (t.Tipo === "NVO") {
                            td2 = td2 = '<a href="#" data-bs-toggle="modal" data-bs-target="#comentModal" data-foliocom="' + t.Id + '" data-com="comentario" data-fchtick="' + t.Fecha + '" data-levanto="' + t.Levanto + '" title="Ver comentarios"><span class="material-icons text-primary">add_comment</span></a>'
                        }
                        else {
                            if (t.Tipo === "ADM") {
                                if ($("#perAdm").val() === "Administrador") {
                                    td2 = '<a href="#" data-bs-toggle="modal" data-bs-target="#comentModal" data-foliocom="' + t.Id + '" data-com="comentario" data-fchtick="' + t.Fecha + '" data-levanto="' + t.Levanto + '" title="Ver comentarios"><span class="material-icons text-primary">chat</span></a>'
                                } else {
                                    td2 = '<a href="#" data-bs-toggle="modal" data-bs-target="#comentModal" data-foliocom="' + t.Id + '" data-com="comentario" data-fchtick="' + t.Fecha + '" data-levanto="' + t.Levanto + '" title="Ver comentarios"><span class="material-icons text-primary">mark_unread_chat_alt</span></a>'
                                }
                            }
                            else {
                                if ($("#perAdm").val() === "Administrador") {
                                    td2 = '<a href="#" data-bs-toggle="modal" data-bs-target="#comentModal" data-foliocom="' + t.Id + '" data-com="comentario" data-fchtick="' + t.Fecha + '" data-levanto="' + t.Levanto + '" title="Ver comentarios"><span class="material-icons text-primary">mark_unread_chat_alt</span></a>'
                                } else {
                                    td2 = '<a href="#" data-bs-toggle="modal" data-bs-target="#comentModal" data-foliocom="' + t.Id + '" data-com="comentario" data-fchtick="' + t.Fecha + '" data-levanto="' + t.Levanto + '" title="Ver comentarios"><span class="material-icons text-primary">chat</span></a>'
                                }
                            }
                        }



                        tbody.innerHTML += '<tr>' +
                            '<td><small><a href="#" data-bs-toggle="modal" data-bs-target="#detalleModal" data-folio="' + t.Id + '">' + t.Id + '</a></small></td>' +
                            '<td><small>' + t.Fecha + '</small></td>' +
                            '<td style="width:800px"><small>' + t.Incidente + '</small></td>' +
                            '<td><small>' + t.Categoria + '</small></td>' +
                            '<td><small>' + t.Servicio + '</small></td>' +
                            '<td><small>' + t.Atiende + '</small></td>' +
                            '<td><small>' + t.Estimada + '</small></td>' +
                            '<td><small>' + t.Levanto + '</small></td>' +
                            '<td><small>' + td + '</small></td>' +
                            '<td><small>' + t.FechaFin + '</small></td>' +
                            '<td><small>' + t.Duracion + '</small></td>' +
                            '<td><small>' + td2 + '</small></td>' +
                            '</tr>';
                    });
                    renderPagination(res.Total);

                    if (t == 3) {
                        $("#tablaTickets th:nth-child(3), #tablaTickets td:nth-child(3)").show();
                        $("#tablaTickets th:nth-child(4), #tablaTickets td:nth-child(4)").hide();
                        $("#tablaTickets th:nth-child(5), #tablaTickets td:nth-child(5)").hide();
                        $("#tablaTickets th:nth-child(7), #tablaTickets td:nth-child(7)").hide();
                        $("#tablaTickets th:nth-child(9), #tablaTickets td:nth-child(9)").hide();
                        $("#tablaTickets th:nth-child(10), #tablaTickets td:nth-child(10)").show();
                        $("#tablaTickets th:nth-child(11), #tablaTickets td:nth-child(11)").show();
                    }
                    else {
                        $("#tablaTickets th:nth-child(3), #tablaTickets td:nth-child(3)").hide();
                        $("#tablaTickets th:nth-child(4), #tablaTickets td:nth-child(4)").show();
                        $("#tablaTickets th:nth-child(5), #tablaTickets td:nth-child(5)").show();
                        $("#tablaTickets th:nth-child(7), #tablaTickets td:nth-child(7)").show();
                        $("#tablaTickets th:nth-child(9), #tablaTickets td:nth-child(9)").show();
                        $("#tablaTickets th:nth-child(10), #tablaTickets td:nth-child(10)").hide();
                        $("#tablaTickets th:nth-child(11), #tablaTickets td:nth-child(11)").hide();
                    }


                });
        }

        /*function renderPagination(total) { data-bs-target="#detalleModal"
            const totalPages = Math.ceil(total / pageSize);
            const pag = document.getElementById('pagination');
            pag.innerHTML = '';
    
            for (let i = 1; i <= totalPages; i++) {
                pag.innerHTML += `
                  <li class=\"page-item ${i === page ? 'active' : ''}\">
                    <a class=\"page-link\" href=\"#\" onclick=\"cargarTickets(${i})\">${i}</a>
                  </li>`;
            }
        }*/

        function renderPagination(total) {
            const totalPages = Math.ceil(total / pageSize);
            const pag = document.getElementById('pagination');
            const tip = document.getElementById('Tipo').value;
            console.log("Tipo: " + tip);
            pag.innerHTML = '';

            // PRIMERO
            pag.innerHTML += `
            <li class="page-item ${page === 1 ? 'disabled' : ''}">
              <a class="page-link" href="#" onclick="cargarTickets(1, ${tip})"><span class="material-icons">first_page</span></a>
            </li>`;

            // ANTERIOR
            pag.innerHTML += `
            <li class="page-item ${page === 1 ? 'disabled' : ''}">
              <a class="page-link" href="#" onclick="cargarTickets(${page - 1}, ${tip})"><span class="material-icons">chevron_left</span></a>
            </li>`;

            // PÁGINAS
            /*for (let i = 1; i <= totalPages; i++) {
                pag.innerHTML += `
          <li class="page-item ${i === page ? 'active' : ''}">
            <a class="page-link" href="#" onclick="cargarTickets(${i})">${i}</a>
          </li>`;
            }*/

            // SIGUIENTE
            pag.innerHTML += `
            <li class="page-item ${page === totalPages ? 'disabled' : ''}">
              <a class="page-link" href="#" onclick="cargarTickets(${page + 1}, ${tip})"><span class="material-icons">chevron_right</span></a>
            </li>`;

            // ÚLTIMO
            pag.innerHTML += `
            <li class="page-item ${page === totalPages ? 'disabled' : ''}">
              <a class="page-link" href="#" onclick="cargarTickets(${totalPages}, ${tip})"><span class="material-icons">last_page</span></a>
            </li>`;
        }

        window.onload = function () {
            CargarServicios();
            var perId = sessionStorage.getItem("perId");
            $("#perId").val(perId);
            //ListadoTicketsUsuario();
            UsuariosAdministrador();
            CargarAdministradores();
            cargarTickets(1, 1);
            $("#errorCategoria").hide();
            $("#errorServicio").hide();
            $("#errorDescripcion").hide();
            $("#errorImagen").hide();
            $("#errorExtension").hide();
            $("#errorSize").hide();
            $("#errorAdmin").hide();
            $("#errorEstimada").hide();
            $("#errorFin").hide();
            $("#Tipo").val("1");
            //ConteoAsignados();
            //ConteoSolicitados();


        }

        function ValidaControlesNuevoTicket() {
            let i = 0;
            let perID = $("#perId").val();
            let catS = $("#cmbServicio").val();
            let catC = $("#cmbCategoria").val();
            let serInc = $("#txtDescripcion").val();
            if (perID === "") {
                i++;
            }
            if (catS === "") {
                i++;
                $("#errorCategoria").show();
            } else {
                $("#errorCategoria").hide();
            }
            if (catC === "") {
                i++;
                $("#errorServicio").show();
            } else {
                $("#errorServicio").hide();
            }
            if (serInc === "") {
                i++;
                $("#errorDescripcion").show();
            } else {
                $("#errorDescripcion").hide();
            }

            let archivo = $("#fileEvidencia").get(0).files;
            const extPermitidas = ['.jpg', '.jpeg', '.png', '.pdf'];
            let maxSizeBytes = 4 * 1024 * 1024;

            if (archivo.length > 0) {

                $("#errorImagen").hide();

                let nombreFile = archivo[0].name.toLowerCase();
                let extencion = nombreFile.substring(nombreFile.lastIndexOf('.'));
                if (!extPermitidas.includes(extencion)) {
                    i++;
                    $("#errorExtension").show();
                } else {
                    $("#errorExtension").hide();
                }
                if (archivo[0].size > maxSizeBytes) {
                    i++;
                    $("#errorSize").show();
                } else {
                    $("#errorSize").hide();
                }
            }
        }

        /*function NuevoTicket(event) {
            const modalEl = document.getElementById('ticketModal');
            const modal = new bootstrap.Modal(modalEl);
            modal.show();
        }*/

        function GuardarTicket() {

            if (parseFloat(ValidaControlesNuevoTicket()) > 0) {
                Swal.fire({
                    title: "Tickets",
                    text: "Faltan campos requeridos",
                    icon: "error"
                });
                return;
            } else {
                let sereID = "1";
                let perID = $("#perId").val();
                let serInc = $("#txtDescripcion").val();
                let catS = $("#cmbServicio").val();
                let catC = $("#cmbCategoria").val();

                let archivo = $("#fileEvidencia").get(0).files;

                var pageUrl = "procesos.asmx/GuardarTicket";
                $.ajax({
                    type: 'POST',
                    contentType: 'application/json; charset=utf-8',
                    url: pageUrl,
                    data: JSON.stringify({ sereID: sereID, perID: perID, serInc: serInc, catS: catS, catC: catC }),
                    dataType: 'json',
                    success: function (dataG) {
                        if (dataG.d > 0) {
                            SubirEvidencia(dataG.d);
                            Swal.fire({
                                title: "Tickets",
                                text: "Datos guardados",
                                icon: "success"
                            }).then(() => {
                                cargarTickets(1, $("#Tipo").val());
                                const modalEl = document.getElementById('ticketModal');
                                const modal = bootstrap.Modal.getOrCreateInstance(modalEl).hide();
                                $("#cmbServicio").val('');
                                $("#cmbCategoria").val('');
                                $("#txtDescripcion").val('');
                                $('#fileEvidencia').val('');
                            });
                        }
                    },
                    error: function (dataG, success, error) {
                        console.error(dataG.responseText);
                        alert("Error: " + error);
                    }
                });
            }
            return false;
        }

        function SubirEvidencia(folio) {
            let archivo = $("#fileEvidencia")[0].files[0];
            let formData = new FormData();
            let archivoExt = $("#fileEvidencia").get(0).files;

            if (archivo) {
                let archivo1new = "";
                let Name1 = archivoExt[0].name.toLowerCase();
                let Ext1 = Name1.substring(Name1.lastIndexOf('.'));
                if (Ext1 === ".png")
                    archivo1new = folio + ".png";
                else if (Ext1 === ".jpg")
                    archivo1new = folio + ".jpg";
                else if (Ext1 === ".jpeg")
                    archivo1new = folio + ".jpeg";
                formData.append("archivo1", archivo, archivo1new);
            }

            $.ajax({
                url: "SubirArchivos.ashx",
                type: "POST",
                data: formData,
                contentType: false,
                processData: false,
                success: function (resp) {
                    /*Swal.fire({
                        title: "Quejas",
                        text: "Archivos subidos",
                        icon: "success"
                    });*/
                },
                error: function (xhr, status, error) {
                    console.error(xhr.responseText);
                    alert("Error al subir imagenes");
                }
            })
        }

        document.querySelectorAll("input[type=number]").forEach(input => {
            input.addEventListener("keydown", function (e) {
                if (e.key === "Enter") {
                    e.preventDefault();
                }
            });
        });

        document.querySelectorAll("input[type=text]").forEach(input => {
            input.addEventListener("keydown", function (e) {
                if (e.key === "Enter") {
                    e.preventDefault();
                }
            });
        });

        $(document).on("keydown", "input[type=number]", function (e) {
            if (e.key === "Enter") {
                e.preventDefault();
            }
        });

        $('#detalleModal').on('show.bs.modal', function (event) {

            var link = $(event.relatedTarget);
            var folio = link.data('folio');
            //console.log("Folio recibido:", folio);

            var pageUrl = "procesos.asmx/ListadoTicketsSelectJson";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ folio: folio }),
                dataType: 'json',
                success: function (dataX) {
                    let items = dataX.d;
                    console.log(items);
                    $.each(items, function (index, item) {
                        $("#txtDescripcionC").val(item.Descripcion);
                        $("#txtAsignadoC").val(item.Asignado);
                        $("#txtFechaC").val(item.FechaTicket);
                        $("#txtFechaEstimadaC").val(item.FechaEstimada);
                        $("#txtFechaFinC").val(item.FechaFin);
                        $("#txtDuracionC").val(item.Duracion);
                    });

                    ImagenPath(folio);
                },
                error: function (dataX, success, error) {
                    console.error(dataX.responseText);
                    alert("Error: " + error);
                }
            });
            //return false;

        });

        function UsuariosAdministrador() {
            let perID = $("#perId").val();
            var pageUrl = "procesos.asmx/UsuariosAdministrador";
            console.log("entra");
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ id: perID }),
                dataType: 'json',
                success: function (dataAdm) {
                    let items = dataAdm.d;
                    $.each(items, function (index, item) {
                        $("#perAdm").val(item.Admin);
                        ConteoAsignados();
                        ConteoSolicitados();
                        console.log(item.Admin);
                    });
                },
                error: function (dataAdm, success, error) {
                    console.error(dataAdm.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        $('#adminModal').on('show.bs.modal', function (event) {

            var link = $(event.relatedTarget);
            var folioAdm = link.data('folioid');
            var estadoAdm = link.data('estado');
            var levantoAdm = link.data('levanto');
            $("#txtEstado").val(estadoAdm);
            $("#txtFolioTicket").val(folioAdm);
            $("#btnGuardarAsig").show();
            $("#btnGuardarFin").show();
            if (estadoAdm == "solicitado") {
                $("#btnGuardarFin").hide();
            }
            else if (estadoAdm == "asignado") {
                $("#btnGuardarAsig").hide();
            }
            else if (estadoAdm == "finalizado") {
                $("#btnGuardarAsig").hide();
                $("#btnGuardarFin").hide();
            }
            $("#txtLevantoTicket").val(levantoAdm);
            console.log(folioAdm);
            var pageUrl = "procesos.asmx/ListadoTicketsSelectJsonAdm";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ folio: folioAdm }),
                dataType: 'json',
                success: function (dataY) {
                    let items = dataY.d;
                    console.log(items);
                    $.each(items, function (index, item) {
                        $("#txtDescripcionAdm").val(item.Descripcion);
                        $("#cmbAdministrador").val(item.Asignado);
                        $("#txtFechaAdm").val(item.FechaTicket);
                        $("#txtFechaEstimadaAdm").val(item.FechaEstimada);
                        $("#txtFechaFinAdm").val(item.FechaFin);
                        $("#txtDuracionAdm").val(item.Duracion);
                    });
                    ImagenPathAdm(folioAdm);
                },
                error: function (dataY, success, error) {
                    console.error(dataY.responseText);
                    alert("Error: " + error);
                }
            });
            //return false;
        });

        function CargarAdministradores() {
            var pageUrl = "procesos.asmx/CargarAdministradores";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({}),
                dataType: 'json',
                success: function (dataA) {
                    let items = dataA.d;
                    let combo = $('#cmbAdministrador');
                    combo.empty();
                    $.each(items, function (index, item) {
                        combo.append($('<option>', {
                            value: item.NombreAdm,
                            text: item.NombreAdm
                        }));
                    });
                },
                error: function (dataA, success, error) {
                    console.error(dataA.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        function GuardarEstatus() {

            if ($("#txtEstado").val() == "finalizado") {
                return;
            }
            else {
                if (parseFloat(ValidarEstatus()) > 0) {
                    Swal.fire({
                        title: "Tickets",
                        text: "Faltan campos requeridos",
                        icon: "error"
                    });
                    return;
                } else {

                    let serID = $("#txtFolioTicket").val();
                    //let perID = $("#perId").val();
                    let asignado = $("#cmbAdministrador").val();
                    let estado = $("#txtEstado").val();
                    let fecha = "";
                    if (estado === "solicitado")
                        fecha = $("#txtFechaEstimadaAdm").val();
                    if (estado === "asignado")
                        fecha = $("#txtFechaFinAdm").val();


                    var pageUrl = "procesos.asmx/GuardarAsignacion";
                    $.ajax({
                        type: 'POST',
                        contentType: 'application/json; charset=utf-8',
                        url: pageUrl,
                        data: JSON.stringify({ serID: serID, asignado: asignado, fecha: fecha, estado: estado }),
                        dataType: 'json',
                        success: function (dataH) {
                            if (dataH.d > 0) {
                                if (estado === "solicitado") {
                                    Swal.fire({
                                        title: "Tickets",
                                        text: "Asignado correctamente",
                                        icon: "success"
                                    }).then(() => {
                                        const modalEl = document.getElementById('adminModal');
                                        const modal = bootstrap.Modal.getOrCreateInstance(modalEl).hide();
                                    });
                                }
                                if (estado === "asignado") {
                                    Swal.fire({
                                        title: "Tickets",
                                        text: "Finalizado correctamente",
                                        icon: "success"
                                    }).then(() => {
                                        const modalEl = document.getElementById('adminModal');
                                        const modal = bootstrap.Modal.getOrCreateInstance(modalEl).hide();
                                    });
                                }

                                cargarTickets(1, $("#Tipo").val());
                            }
                        },
                        error: function (dataH, success, error) {
                            console.error(dataH.responseText);
                            alert("Error: " + error);
                        }
                    });
                }
            }



        }

        function ValidarEstatus() {

            let perID = $("#cmbAdministrador").val();
            let fchEst = $("#txtFechaEstimadaAdm").val();
            let fchFin = $("#txtFechaFinAdm").val();
            let i = 0;
            if ($("#txtEstado").val() === "Solicitado") {
                if (perID === "") {
                    i++;
                    $("#errorAdmin").show();
                } else {
                    $("#errorAdmin").hide();
                }
                if (fchEst === "") {
                    i++;
                    $("#errorEstimada").show();
                } else {
                    $("#errorEstimada").hide();
                }
            }
            else if ($("#txtEstado").val() === "Asignado") {
                if (fchFin === "") {
                    i++;
                    $("#errorFin").show();
                } else {
                    $("#errorFin").hide();
                }
            }
        }

        function ImagenPath(folio) {
            var pageUrl = "procesos.asmx/ImagenPath";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ folio: folio }),
                dataType: 'json',
                success: function (dataImg) {
                    var resultado = dataImg.d;
                    console.log(resultado);
                    $("#ImagePath").val(resultado);
                },
                error: function (dataImg, success, error) {
                    console.error(dataImg.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        function abrirImagen() {
            var ruta = document.getElementById("ImagePath").value;
            if (ruta != "no_imagen") {
                console.log('entra a imagen');
                window.open(ruta, "_blank"); // abre la imagen en nueva pestaña
            } else {
                Swal.fire({
                    title: "Tickets",
                    text: "Sin fotos cargadas",
                    icon: "error"
                });
            }
        }

        function ImagenPathAdm(folio) {
            var pageUrl = "procesos.asmx/ImagenPath";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ folio: folio }),
                dataType: 'json',
                success: function (dataImgAdm) {
                    var resultado = dataImgAdm.d;
                    console.log(resultado);
                    $("#ImagePathAdm").val(resultado);
                },
                error: function (dataImgAdm, success, error) {
                    console.error(dataImgAdm.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        function abrirImagenAdm() {
            var ruta = document.getElementById("ImagePathAdm").value;
            if (ruta != "no_imagen") {
                console.log('entra a imagen');
                window.open(ruta, "_blank"); // abre la imagen en nueva pestaña
            } else {
                Swal.fire({
                    title: "Tickets",
                    text: "Sin fotos cargadas",
                    icon: "error"
                });
            }
        }

        document.getElementById("btnEnviarComentario").addEventListener("click", () => {
            const txt = document.getElementById("txtNuevoComentario");
            console.log("dato: " + txt.value.trim());
            if (txt.value.trim() === "") return;

            const chat = document.getElementById("chatContainer");

            let folio = $("#txtFolioT").val();
            let registro = $("#perId").val();
            let tipo = $("#perAdm").val();
            if (tipo === "") {
                tipo = "USR";
            }
            else {
                tipo = "ADM";
            }
            //console.log(folio + ' ' + txt + ' ' + registro + ' ' + tipo);
            var pageUrl = "procesos.asmx/GuardarComentario";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ folio: folio, comentario: txt.value.trim(), registro: registro, tipo: tipo }),
                dataType: 'json',
                success: function (dataCo) {
                    console.log(tipo);
                    Swal.fire({
                        title: "Tickets",
                        text: "Comentario enviado",
                        icon: "success"
                    });
                    if (tipo === "USR") {
                        chat.innerHTML += '<div class="chat-message user">' +
                            '<div class="chat-bubble">' + txt.value + '</div>' +
                            '<small class="chat-meta"> ' + dataCo.d + ' · ahora</small> ' +
                            '</div>';
                    }
                    else {
                        chat.innerHTML += '<div class="chat-message support">' +
                            '<div class="chat-bubble">' + txt.value + '</div>' +
                            '<small class="chat-meta"> ' + dataCo.d + ' · ahora</small> ' +
                            '</div>';
                    }
                    txt.value = "";
                    $('#txtNuevoComentario').val('');
                    chat.scrollTop = chat.scrollHeight;
                },
                error: function (dataCo, success, error) {
                    console.error(dataCo.responseText);
                    alert("Error: " + error);
                }
            });





        });

        $('#comentModal').on('show.bs.modal', function (event) {

            var link = $(event.relatedTarget);
            var folio = link.data('foliocom');
            var fechaT = link.data('fchtick');
            var levanto = link.data('levanto');
            $("#txtFolioT").val(folio);
            $("#txtFechaTick").val(fechaT);
            $("#txtLevantoT").val(levanto);
            //console.log("Folio recibido:", folio);

            var pageUrl = "procesos.asmx/CargarComentarios";
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ folio: folio }),
                dataType: 'json',
                success: function (dataCom) {
                    let items = dataCom.d;
                    console.log(items);
                    const chat2 = document.getElementById("chatContainer");
                    chat2.innerHTML = '';
                    $.each(items, function (index, item) {
                        const chat = document.getElementById("chatContainer");
                        if (item.Tipo == "ADM") {
                            chat.innerHTML += '<div class="chat-message support">' +
                                '<div class="chat-bubble">' + item.Comentario + '</div>' +
                                '<small class="chat-meta">' + item.Nombre + ' ' + item.Fecha + '</small> ' +
                                '</div>';
                        }
                        if (item.Tipo == "USR") {
                            chat.innerHTML += '<div class="chat-message user">' +
                                '<div class="chat-bubble">' + item.Comentario + '</div>' +
                                '<small class="chat-meta">' + item.Nombre + ' ' + item.Fecha + '</small> ' +
                                '</div>';
                        }
                        chat.scrollTop = chat.scrollHeight;
                    });

                },
                error: function (dataCom, success, error) {
                    console.error(dataCom.responseText);
                    alert("Error: " + error);
                }
            });
            //return false;

        });

        let searchTimeout;
        document.getElementById("txtBuscar").addEventListener("keyup", function () {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                page = 1;
                cargarTickets(1, $("#Tipo").val());
            }, 400);
        });

        document.getElementById("refrescar").addEventListener("click", () => {
            location.reload();
        });

        document.getElementById("Solicitados").addEventListener("click", () => {
            event.preventDefault();
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                page = 1;
                cargarTickets(1, 1);
                $("#Tipo").val("1");
            }, 400);
            console.log("pasa");
        });

        document.getElementById("Asignados").addEventListener("click", () => {
            event.preventDefault();
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                page = 1;
                cargarTickets(1, 2);
                $("#Tipo").val("2");
            }, 400);
            //console.log("pasa");
        });

        document.getElementById("Finalizados").addEventListener("click", () => {
            clearTimeout(searchTimeout);
            searchTimeout = setTimeout(() => {
                page = 1;
                cargarTickets(1, 3);
                $("#Tipo").val("3");

            }, 400);
            $("#tablaTickets th:nth-child(3), #tablaTickets td:nth-child(3)").show();
            $("#tablaTickets th:nth-child(4), #tablaTickets td:nth-child(4)").hide();
            $("#tablaTickets th:nth-child(5), #tablaTickets td:nth-child(5)").hide();
            $("#tablaTickets th:nth-child(7), #tablaTickets td:nth-child(7)").show();
            $("#tablaTickets th:nth-child(9), #tablaTickets td:nth-child(9)").hide();
            $("#tablaTickets th:nth-child(10), #tablaTickets td:nth-child(10)").show();
            $("#tablaTickets th:nth-child(11), #tablaTickets td:nth-child(11)").show();
            toggleSidebar();
        });

        function ConteoAsignados() {
            var pageUrl = "procesos.asmx/ConteoAsignadosSolicitados";
            let per = $("#perId").val();
            let adm = $("#perAdm").val();
            console.log("adm CA:" + adm);
            let depto = 1;
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ tipo: 2, per: per, adm: adm, depto: depto }),
                dataType: 'json',
                success: function (dataA) {
                    let items = dataA.d;
                    $("#countAsig").text(items)
                },
                error: function (dataA, success, error) {
                    console.error(dataA.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }

        function ConteoSolicitados() {
            var pageUrl = "procesos.asmx/ConteoAsignadosSolicitados";
            let per = $("#perId").val();
            let adm = $("#perAdm").val();
            let depto = 1;
            $.ajax({
                type: 'POST',
                contentType: 'application/json; charset=utf-8',
                url: pageUrl,
                data: JSON.stringify({ tipo: 1, per: per, adm: adm, depto: depto }),
                dataType: 'json',
                success: function (dataA) {
                    let items = dataA.d;
                    $("#countSoli").text(items)
                },
                error: function (dataA, success, error) {
                    console.error(dataA.responseText);
                    alert("Error: " + error);
                }
            });
            return false;
        }
    </script>
    <input type="hidden" id="Tipo" />
</body>
</html>
