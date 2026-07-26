var userDataTable;

$(document).ready(function () {
    userDataTable = $('#tblData').DataTable({
        ajax: '/admin/user/getall',
        columns: [
            { data: 'applicationUser.name', width: "25%" },
            { data: 'applicationUser.email', width: "15%" },
            { data: 'applicationUser.phoneNumber', width: "20%" },
            {
                data: 'role',
                width: "15%",
                render: function (data) {
                    return `<span class="badge bg-secondary">${data}</span>`;
                }
            },
            {
                data: 'applicationUser.id',
                width: "25%",
                render: function (data, type, row) {

                    const icon = row.isLocked ? "bi-unlock-fill" : "bi-lock-fill";
                    const text = row.isLocked ? "Unlock" : "Lock";
                    const btnClass = row.isLocked
                        ? "btn-outline-success"
                        : "btn-outline-danger";

                    return `
                        <div class="d-flex gap-2 justify-content-end">

                            <a href="/admin/user/LockAndUnLockUser?id=${data}" class="btn btn-sm ${btnClass}">
                                <i class="bi ${icon}"></i> ${text}
                            </a>

                            <a href="/admin/user/RoleManagement?id=${data}" class="btn btn-sm btn-outline-primary">
                                <i class="bi bi-person-gear"></i> Role
                            </a>

                            <a href="/admin/user/ChangePassword?id=${data}" class="btn btn-sm btn-outline-secondary">
                                <i class="bi bi-key"></i> Password
                            </a>

                        </div>`;
                }
            }
        ]
    });
});