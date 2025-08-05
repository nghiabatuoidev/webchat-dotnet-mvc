//request search user by phone

$("#searchButton").click(function () {
    var numberPhone = $("#numberPhone").val();

    $.ajax({
        url: "/User/FindUserByPhone",
        type: "POST",
        data: { numberPhone: numberPhone },
        //không trả về gì hết vì dữ liệu ngầm định đã chuyển qua component
        success: function (data) {
            $("#list-user_search").html(data)
        }
    });
});

// api năng kết bạn
function AddFriend(idReceiver) {
    $.ajax({
        url: "/FriendShip/AddFriend",
        type: "POST",
        data: { idReceiver: idReceiver },
        success: function (data) {
            // Xử lý kết quả từ server
            if (data === true) {
                var button = $('#btn-addfriend');
                button.attr('onclick', 'RemoveRequestFriend(this.getAttribute("data-id"))');
                button.html('Thu lời mời');
            }
        }
    })
}
// api xóa bạn and xóa yêu cầu kết bạn
function RemoveRequestFriend(idReceiver) {
    $.ajax({
        url: "/FriendShip/RemoveFriend",
        type: "POST",
        data: { idReceiver: idReceiver },
        success: function (data) {
            // Xử lý kết quả từ server
            if (data === true) {
                var button = $('#btn-addfriend');
                button.attr('onclick', 'SendRequestAddFriend(this.getAttribute("data-id"))');
                button.html('Kết bạn');
                //
                var buttonProfile = $(`#profile-btn-remove-request-friend[data-id="${idReceiver}"]`);
                buttonProfile.attr('onclick', 'SendRequestAddFriend(this.getAttribute("data-id"))');
                buttonProfile.html('Kết bạn');
                if (buttonProfile.hasClass('btn-warning')) {
                    // Nếu có, xóa class 'btn-warning'
                    buttonProfile.removeClass('btn-warning');
                }

                // Thêm class 'btn-primary'
                buttonProfile.addClass('btn-primary');
                //button.addClass('text-primary');
            }
        }
    })
}
//api chấp nhận kết bạn
function AcceptFriend(idReceiver) {
    $.ajax({
        url: "/FriendShip/AcceptFriend",
        type: "POST",
        data: { idReceiver: idReceiver },
        success: function (data) {
            // Xử lý kết quả từ server
            if (data === true) {
                //
                window.location.href = `/chat/chat?idReceiver=${idReceiver}`;
            }
        }
    })
}

//api remove friend
function RemoveFriend(idReceiver) {
    $.ajax({
        url: "/FriendShip/RemoveFriend",
        type: "POST",
        data: { idReceiver: idReceiver },
        success: function (data) {
            // Xử lý kết quả từ server
            if (data === true) {
                location.reload();
            }
        }
    })
}
//api message user chat

//function OpenUserChatById(idReceiver) {
//    $.ajax({
//        url: "/Chat/Chat",
//        type: "GET",
//        data: { idReceiver: idReceiver },
//        success: function (data) {
//            // Xử lý kết quả từ server
//            if (data === true) {
//                $("#messageContainer").html(data);
//            }
//        }
//    })
//}

function CommentPost(postId, userId) {
    $.ajax({
        url: '/Post/LoadCommentPost', // Thay thế 'ControllerName' bằng tên của controller của bạn
        type: 'POST',
        data: { postId: postId, userId: userId },
        success: function (result) {
            $('#result-Modal-commentPost').html(result)
        },
        error: function (error) {
            console.error(error);
        }
    });
};
// remove post by id
function RemovePostById(postId) {
    $.ajax({
        url: '/Post/RemovePostById', // Thay thế 'ControllerName' bằng tên của controller của bạn
        type: 'POST',
        data: { postId: postId },
        success: function (result) {
            if (result) {
                location.reload();
            }
        },
        error: function (error) {
            console.error(error);
        }
    });
};


// 
var typingTimer;
var doneTypingInterval = 500; // Thời gian chờ sau khi ngừng nhập (miliseconds)

function searchFriends() {
    clearTimeout(typingTimer);
    typingTimer = setTimeout(doneTyping, doneTypingInterval);
}

function doneTyping() {
    var inputStringNameFriend = document.getElementById('friendNameInput').value;
    if (inputStringNameFriend.trim() !== "") {
        // Gửi yêu cầu tìm kiếm đến server
        $.ajax({
            url: '/FriendShip/FindListFriendByName', // Thay thế 'ControllerName' bằng tên của controller của bạn
            type: 'GET',
            data: { inputStringNameFriend: inputStringNameFriend },
            success: function (data) {
                // Xử lý kết quả tìm kiếm và hiển thị trong #searchResults
                var searchResultsDiv = document.getElementById('message-list-user');

                // Duyệt qua danh sách người dùng và tạo HTML cho mỗi người dùng
                var friendsHtmlArray = data.friends ? data.friends.map(friend => `
                <a href="/Chat/Chat/?idReceiver=${friend?.id}" class="list-message_desciption d-flex align-items-center py-2 w-100 px-3 d-block">
                <div class="avatar-mess ">
                ${friend?.urlAnhDaiDien ? `<img src="/UpLoadFile/${friend?.urlAnhDaiDien}" width="100%" height="100%" />` : `<img src="/images/default.jpg" width="100%" height="100%" />`}
                </div>
                <div class="px-3 d-flex align-items-center justify-content-between w-100">
                <div>
                    <h6 class="fw-bold">${friend?.hoTen}</h6>
                </div>
                </div>
                 </a>
                `) : [];

                // Duyệt qua danh sách nhóm và tạo HTML cho mỗi nhóm
                var groupsHtmlArray = data.groups ? data.groups.map(group => `
                <a href="/Chat/Chat/?idReceiver=${group?.id}" class="list-message_desciption d-flex align-items-center py-2 w-100 px-3 d-block">
                 <div class="avatar-mess ">
                ${group?.urlAvatar == null ? `<img src="/images/default.jpg" width="100%" height="100%" />` : `<img src="/UpLoadFile/${group?.urlAvatar}" width="100%" height="100%" />`}
                 </div>
                <div class="px-3 d-flex align-items-center justify-content-between w-100">
                <div>
                    <h6 class="fw-bold">${group?.groupName}</h6>
                </div>
                </div>
                </a>
                `) : [];

                // Kết hợp cả hai mảng HTML thành một mảng duy nhất
                var htmlArray = [...friendsHtmlArray, ...groupsHtmlArray];

                // Join mảng thành một chuỗi duy nhất và đặt nó làm nội dung HTML của container
                searchResultsDiv.innerHTML = htmlArray.join('');
            }

        })
    }
}