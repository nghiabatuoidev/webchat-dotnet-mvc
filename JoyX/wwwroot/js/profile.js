$(document).ready(function () {
    // Lắng nghe sự kiện khi tệp được chọn
    $('#post-create-UrlImage').change(function (e) {
        var files = e.target.files;
        if (files && files.length > 0) {
            var imageContainer = $('#profile-create-post_imgUpload');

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
                        // Thêm thẻ img vào phần tử container
                        imageContainer.append(img);
                    }

                    // Đọc dữ liệu của tệp
                    reader.readAsDataURL(file);
                }
            }
        }
    });
    $('#post-update-UrlImage').change(function (e) {
        var files = e.target.files;
        if (files && files.length > 0) {
            var imageContainer = $('#profile-update-post_imgUpload');
            imageContainer.html('');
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
                        // Thêm thẻ img vào phần tử container
                        imageContainer.append(img);
                    }

                    // Đọc dữ liệu của tệp
                    reader.readAsDataURL(file);
                }
            }
        }
    });
});

// upload anh noi bat profile

function UploadImage() {
    var input = document.getElementById('UrlAnhNoiBat');
    var file = input.files[0];
    var imgElement = document.getElementById('profile-anhNoiBat');
    if (file) {
        var reader = new FileReader();
        reader.onload = function (e) {
            imgElement.src = e.target.result;
        };

        reader.readAsDataURL(file);
        //
        var formData = new FormData();
        formData.append('file', file);

        var xhr = new XMLHttpRequest();
        xhr.open('POST', '/User/UpdateProfileUserInfo', true);

        xhr.onload = function () {
            if (xhr.status === 200) {
                console.log('Upload successful:', xhr.responseText);
                location.reload();
            } else {
                console.error('Error during upload:', xhr.status, xhr.statusText);
            }
        };

        xhr.send(formData);
    }
}
