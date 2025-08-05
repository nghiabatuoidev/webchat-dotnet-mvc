$(document).ready(function () {
    // Lắng nghe sự kiện khi tệp được chọn
    $('#modal-create-reel-input-img').change(function (e) {
        var files = e.target.files;
        if (files && files.length > 0) {
            var imageContainer = $('#modal-create-reel-imgUpload');
            imageContainer.html("");
            // Duyệt qua từng tệp và tạo thẻ img cho mỗi tệp
            for (var i = 0; i < files.length; i++) {
                var file = files[i];
                if (file) {
                    var reader = new FileReader();
                    reader.onload = function (e) {
                        // Tạo một thẻ img mới
                        var img = document.createElement('img');
                        img.src = e.target.result;
                        img.alt = 'Image ' + (i + 1); // Tùy chỉnh alt cho từng ảnh
                        img.style.width = '100%';
                        img.style.height = '100%';
                        img.style.objectFit = 'contain';
                        // Thêm thẻ img vào phần tử container
                        imageContainer.append(img);
                    }

                    // Đọc dữ liệu của tệp
                    reader.readAsDataURL(file);
                }
            }
        }
    });
})
