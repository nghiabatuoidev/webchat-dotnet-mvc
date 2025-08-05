
// Lắng nghe sự kiện khi modal add user được đóng
$('#AddUser').on('hidden.bs.modal', function (e) {
    location.reload();
});

//modal create group in navarsearch
function readURL(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            $('#imagePreview').css('background-image', 'url(' + e.target.result + ')');
            $('#imagePreview').hide();
            $('#imagePreview').fadeIn(650);
        }
        reader.readAsDataURL(input.files[0]);
    }
}
function groupUpdateImg(input) {
    if (input.files && input.files[0]) {
        var reader = new FileReader();
        reader.onload = function (e) {
            $('#group-update-imagePreview').css('background-image', 'url(' + e.target.result + ')');
            $('#group-update-imagePreview').hide();
            $('#group-update-imagePreview').fadeIn(650);
        }
        reader.readAsDataURL(input.files[0]);
    }
}
$("#imageUpload").change(function () {
    readURL(this);
});

$("#group-update-image").change(function () {
    alert(123)
    groupUpdateImg(this);
});
       
