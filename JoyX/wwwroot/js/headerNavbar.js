document.addEventListener('DOMContentLoaded', function () {
    const boxes = document.querySelectorAll('.sidebar-left_item');

    boxes.forEach(function (box) {
        box.addEventListener('click', function () {
            // Reset the color for all boxes
            boxes.forEach(function (resetBox) {
                resetBox.style.opacity = 1;
            });

            // Change the color of the clicked box
            box.style.opacity = 0.6;
        });
    });
});
//toggle infor user
function ToggleInforUser() {
    const infoUserUL = document.querySelector('.InfoUser');
   
    // Hiển thị/ẩn ul khi click vào thẻ a
    if (infoUserUL.classList.contains('d-none')) {
        infoUserUL.classList.remove('d-none');
    } else {
        infoUserUL.classList.add('d-none');
    }
}
//toggle infor user update

function ToggleInforUserUpdate() {

    const infoUserUpdate = document.querySelector('.infoUser-update');
    const infoUser = document.querySelector('.InfoUser');

    if (!infoUserUpdate.classList.contains('d-none')) {
        infoUserUpdate.classList.add('d-none');
    } else {
        infoUserUpdate.classList.remove('d-none');
        infoUser.classList.add('d-none');
    }    
}
//lắng nghe sự kiện cập nhật thông tin user
/*
Mã JavaScript này sẽ lắng nghe sự kiện khi tệp được chọn trong thẻ input có id là "UrlAnhBia". 
Khi người dùng chọn một tệp, nó sẽ đọc nội dung của tệp và hiển thị nó trong thẻ <img> có id là "#inforUser-update_anhbia".
*/
$(document).ready(function () {
    // Lắng nghe sự kiện khi tệp được chọn
    $('#UrlAnhBia').change(function (e) {
        var file = e.target.files[0];
        if (file) {
            var reader = new FileReader();

            reader.onload = function (e) {
                // Hiển thị ảnh trong thẻ img
                $('#inforUser-update_anhbia').attr('src', e.target.result);
            }

            // Đọc dữ liệu của tệp
            reader.readAsDataURL(file);
        }
    });
});
//
$(document).ready(function () {
    // Lắng nghe sự kiện khi tệp được chọn
    $('#UrlAnhDaiDien').change(function (e) {
        var file = e.target.files[0];
        if (file) {
            var reader = new FileReader();

            reader.onload = function (e) {
                // Hiển thị ảnh trong thẻ img
                $('#inforUser-update_anhdaidien').attr('src', e.target.result);
            }

            // Đọc dữ liệu của tệp
            reader.readAsDataURL(file);
        }
    });
});






