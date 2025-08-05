var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").withAutomaticReconnect().build();
async function StartConnection() {
    try {
        await connection.start();
        var connectionId = connection.connectionId;
        localStorage.setItem("connectionId", connectionId)
        console.log("SignalR Connected.");
    } catch (err) {
        console.log(err);
        setTimeout(StartConnection, 1000);
    }
};
connection.onclose(async () => {
    await StartConnection();
});

// Start the connection.
StartConnection();

// Cuộn thanh cuộn đến cuối cùng
var element = document.getElementsByClassName("message-container"); // Thay thế "yourElementId" bằng ID của phần tử bạn muốn cuộn
// Cuộn thanh cuộn đến cuối cùng
var elements = document.getElementsByClassName("message-container"); // Lấy danh sách các phần tử có lớp "message-container"

// Kiểm tra xem danh sách có phần tử hay không
if (elements.length > 0) {
    var element = elements[0]; // Lấy phần tử đầu tiên trong danh sách (hoặc phần tử bạn muốn cuộn)

    // Cuộn thanh cuộn đến cuối cùng
    element.scrollTop = element.scrollHeight;
}
connection.on("ReceiverUserOffline", (userId) => {
    alert(userId)
    //var statusOnline = document.querySelector(`#statusOnline[data-userId="${userId}"]`);
    //if (statusOnline != null) {
    //    statusOnline.innerHTML = "Online";
    //}
})
connection.on("ReceiverRemoveMessage", (messageId) => {
    alert("xoa message")
    var message = document.querySelector(`#message-receive[data-messageId="${messageId}"]`);
    if (message != null) {
        message.remove();
    }
})
connection.on("ReceiveRemoveCommentById", (result, commentId) => {
    var modalCommentItem = document.querySelector(`#modal-post-comment-item[data-commentId="${commentId}"]`);
    modalCommentItem.remove();
})
connection.on("ReceiveRemoveCommentReplyById", (commentReplyId) => {
    var modalCommentItem = document.querySelector(`#modal-post-comment-item[data-commentReplyId="${commentReplyId}"]`);
    modalCommentItem.remove();
})
//
connection.on("ReceiverViewReel", (result, reel) => {
    // Sử dụng cú pháp chính xác cho thuộc tính data-reelId
    var resultViewReel = document.querySelector(`#result-view-reel[data-reelId="${reel?.id}"]`);

    if (resultViewReel) {
        resultViewReel.innerHTML = `${reel?.viewerIds?.length} lượt xem`;
    } else {
        console.log('Không tìm thấy phần tử div.');
    }
});
connection.on("ReceiverRecallMessage", (result, senderId, messageId) => {
    if (result == 0) {
        var divElement = document.querySelector('#chat-message-content[data-messageId="' + messageId + '"]');
        var divElementIcon = document.querySelector('.chat-message-content-item[data-messageId="' + messageId + '"]');
        // Kiểm tra xem phần tử có tồn tại hay không
        if (divElement) {

            divElementIcon.innerHTML = "";
            divElement.innerHTML = "Tin nhắn đã thu hồi!";
        }
    }
})
//
connection.on("ReceiveAddFriendNotifyUser", (invitation, receiverId, user) => {

    var html = `<div id="notify-icon-danhba-value">${invitation.length}</div>`
    var iconNotifyDanhBa = document.querySelector(`#icon-notify-danhba[data-userId="${receiverId}"]`);
    if (invitation.length > 0) {
        iconNotifyDanhBa.innerHTML = html;
    }
    // thông báo lời mời kết bạn đến người nhận
    var notifyPostUserComment = document.querySelector(`#notify-user-action[data-userId="${receiverId}"]`);
    // Kiểm tra xem phần tử có tồn tại không
    if (notifyPostUserComment) {
        // Thêm nội dung vào phần tử
        var html = `
        <a class="d-flex align-items-center" id="notify-post-user-like" data-postId="@postOfUser?.Id">
                                    <div class="avatar-mess">
                    ${user?.urlAnhDaiDien == null
                ? `<img src="/images/default.jpg" width="100%" height="100%" />`
                : `<img src="/UpLoadFile/${user?.urlAnhDaiDien}" width="100%" height="100%" />`}
                </div>
                                    <div class="px-3 row w-100">
                                        <div class="col-9 float-start d-flex align-items-center float-start">
                                            <span class="fw-bold fs-5 text-dark m-1">${user?.hoTen}</span> Vừa gửi lời mời kết bạn đến bạn!
                                        </div>
                                        <div class="col-3">
                                            <div class="list-mess-time">
                                                <div class="album-date">Hôm nay</div>
                                            </div>
                                        </div>
                                    </div>
                                </a>
    `
        notifyPostUserComment.insertAdjacentHTML('afterbegin', html);
    } else {
        console.log(`Không tìm thấy phần tử có ID là "notify-user-action" và data-userId="${authorId}"`);
    }
})
connection.on("ReceiveAddFriend", (invitation, receiverId, user) => {
    var btnProfileAddFriend = document.querySelector(`#profile-btn-add-friend[data-id="${receiverId}"]`);
    var btnAddFriend = document.querySelector(`#btn-add-friend[data-id="${receiverId}"]`);
    var profileBtnRemoveRequest = `<button id="profile-btn-remove-request-friend" class="btn btn-warning mx-2" onclick="RemoveRequestFriend(this.getAttribute('data-id'))" data-id="${receiverId}">Thu lời mời</button>`;
    //
    var htmlBtnRemoveRequest = `
        <button id="btn-addfriend" onclick="RemoveRequestFriend(this.getAttribute('data-id'))" data-id="${receiverId}" type="button" class="btn btn-warning btn-sm p-2">Thu lời mời</button>
    `;
    if (btnProfileAddFriend) {
        btnProfileAddFriend.innerHTML = profileBtnRemoveRequest;
    }
    if (btnAddFriend) {

        btnAddFriend.innerHTML = htmlBtnRemoveRequest;
    }
    //
})
connection.on("ReceiveLikePostNotifyUser", (user, authorId, post) => {
    // Sử dụng document.querySelector thay vì document.getElementById
    var notifyPostUserComment = document.querySelector(`#notify-user-action[data-userId="${authorId}"]`);
    // Kiểm tra xem phần tử có tồn tại không
    if (notifyPostUserComment && post.authorId != user.id) {
        // Thêm nội dung vào phần tử
        var html = `
        <a class="d-flex align-items-center" id="notify-post-user-like" data-postId="@postOfUser?.Id">
                                    <div class="avatar-mess">
                    ${user.urlAnhDaiDien == null
                ? `<img src="/images/default.jpg" width="100%" height="100%" />`
                : `<img src="/UpLoadFile/${user.urlAnhDaiDien}" width="100%" height="100%" />`}
                </div>
                                    <div class="px-3 row w-100">
                                        <div class="col-9 float-start d-flex align-items-center float-start">
                                            <span class="fw-bold fs-5 text-dark m-1">${user?.hoTen}</span> Vừa like bài viết của bạn!
                                        </div>
                                        <div class="col-3">
                                            <div class="list-mess-time">
                                                <div class="album-date">Hôm nay</div>
                                            </div>
                                        </div>
                                    </div>
                                </a>
    `
        notifyPostUserComment.insertAdjacentHTML('afterbegin', html);
    } else {
        console.log(`Không tìm thấy phần tử có ID là "notify-user-action" và data-userId="${authorId}"`);
    }
});
connection.on("ReceiveLikePost", (result, postId, post, user, authorId) => {
    var btnLikePosts = document.querySelectorAll(".btn-likepost");

    for (var btnLikePost of btnLikePosts) {
        if (btnLikePost.getAttribute("data-postId") == postId) {
            var resultCountLike = btnLikePost.querySelector("div");
            var svgIcon = btnLikePost.querySelector("svg");
            var countLike = parseInt(resultCountLike.innerHTML, 10);
            if (result == 0) {
                svgIcon.setAttribute("stroke", "red");
                countLike = post.likes.length;
                resultCountLike.innerHTML = countLike;
            }
            if (result == 1) {
                svgIcon.setAttribute("stroke", "currentColor");
                countLike = post.likes.length;
                resultCountLike.innerHTML = countLike;
            }

        }
    }
})
//
connection.on("ReceivePostCommentReply", (user, message, result, post, comment, comment2, commentReplyId) => {
    var html = `<div id="modal-post-comment-item" class="d-flex p-3" data-commentReplyId="${result?.id}">
    <div class="avatar-mess">
        ${user.urlAnhDaiDien == null
            ? `<img src="/images/default.jpg" width="100%" height="100%" />`
            : `<img src="/UpLoadFile/${user.urlAnhDaiDien}" width="100%" height="100%" />`}
    </div>
    <div class="mx-3 w-100">
        <div id="modal-post-comment-user-name" class="fw-bold">${user?.hoTen}</div>
        <div class="d-flex flex-column">
            ${comment2 != null ?
            `<div>
                Trả lời <strong>${comment2?.user?.hoTen}</strong> <span>${comment2?.content}</span>
            </div>` :
            `<div>
                Trả lời <strong>${comment?.user?.hoTen}</strong> <span>${comment?.content}</span>
            </div>`
        }   
            <div>
                ${message} <span>Vừa xong</span>
            </div>
        </div>
        <div class="d-flex my-1">
            <div class="">Thích</div>
            <div class="mx-1">Ẩn</div>
            <div id="modal-post-comment-btn-phanhoi" class="d-flex flex-column w-100">
                <div onclick="OpenFormReplyCommentHub(this.getAttribute('data-commentId'))" data-commentId="${comment2?.id}">Phản hồi</div>
                <div id="post-comment-form-input" data-commentId="${comment2?.id}" class="p-2 w-100 rounded-3 d-none" >
                    <div>Trả lời: <span class="text-danger">${user?.hoTen}</span></div>
                    <textarea id="input-post-comment-reply" placeholder="Viết bình luận..." class="w-100 text-dark" name="Comments"></textarea>
                    <div class="float-end py-2">
                        <button class="btn btn-danger" onclick="CloseFormReplyCommentHub(this.getAttribute('data-commentId'))" data-commentId="${comment2?.id}">Hủy</button>
                        <button onclick="CreatePostCommentReply(this.getAttribute('data-postId'), this.getAttribute('data-commentId'), this.getAttribute('data-commentReplyId'))" data-commentReplyId="${result?.id}" data-commentId="${comment?.id}" data-postId="${post?.id}" class="btn btn-primary">Đăng</button>
                    </div>
                </div>
            </div>
        </div>
    </div>
     <div class="modal-message-tool px-3">
                                    ${(result?.user?.id == user?.id || result?.user?.id == user?.id)
            ?
            `<div class="dropdown">
                                            <a class="btn btn-secondary bg-transparent border-0" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                                <i class="fa-solid fa-ellipsis"></i>
                                            </a>

                                            <ul class="dropdown-menu">
                                                <li><a class="dropdown-item text-danger" href="#" onclick="SendRemoveCommentReplyById(this.getAttribute('data-postId'), this.getAttribute('data-commentId'),this.getAttribute('data-commentReplyId'))" data-commentId="${comment2?.id || comment?.id}" data-postId="${post?.id}" data-commentReplyId="${result?.id}">Xóa</a></li>
                                            </ul>
                                        </div>`
            : null}
                                </div>
</div>`;
    ;

    var resultCountComment = document.querySelector(`#result-count-comment[data-postId="${post?.id}"]`);
    if (result) {
        resultCountComment.innerHTML = post.comments.length;
        var div = document.createElement("div");
        document.querySelector(`#modal-post-comment-item-reply[data-commentId="${comment?.id}"]`).appendChild(div);
        div.innerHTML = html;
    }
    // Cuộn thanh cuộn đến cuối cùng
    var elements = document.getElementsByClassName("custom-modal-content"); // Lấy danh sách các phần tử có lớp "message-container"

    // Kiểm tra xem danh sách có phần tử hay không
    if (elements.length > 0) {
        var element = elements[0]; // Lấy phần tử đầu tiên trong danh sách (hoặc phần tử bạn muốn cuộn)

        // Cuộn thanh cuộn đến cuối cùng
        element.scrollTop = element.scrollHeight;
    }
    //

})
//Disable the send button until connection is established.
connection.on("ReceiveCommentPostNotifyUser", (user, authorId) => {
    // Sử dụng document.querySelector thay vì document.getElementById
    var notifyPostUserComment = document.querySelector(`#notify-user-action[data-userId="${authorId}"]`);
    // Kiểm tra xem phần tử có tồn tại không
    if (notifyPostUserComment) {
        // Thêm nội dung vào phần tử
        var html = `
        <a class="d-flex align-items-center" id="notify-post-user-like" data-postId="@postOfUser?.Id">
                                    <div class="avatar-mess">
                    ${user.urlAnhDaiDien == null
                ? `<img src="/images/default.jpg" width="100%" height="100%" />`
                : `<img src="/UpLoadFile/${user.urlAnhDaiDien}" width="100%" height="100%" />`}
                </div>
                                    <div class="px-3 row w-100">
                                        <div class="col-9 float-start d-flex align-items-center float-start text-dark">
                                            <span class="fw-bold fs-5 text-dark m-1">${user?.hoTen}</span> Vừa bình luận bài viết của bạn!
                                        </div>
                                        <div class="col-3">
                                            <div class="list-mess-time">
                                                <div class="album-date">Hôm nay</div>
                                            </div>
                                        </div>
                                    </div>
                                </a>
    `
        notifyPostUserComment.insertAdjacentHTML('afterbegin', html);
    } else {
        console.log(`Không tìm thấy phần tử có ID là "notify-user-action" và data-userId="${authorId}"`);
    }
});
connection.on("ReceivePostComment", (user, message, result, post, comment) => {
    var html = `<div id="modal-post-comment-item" class="d-flex p-3" data-commentId=${comment.id}>
                                <div class="avatar-mess">
                                    ${user.urlAnhDaiDien == null
            ? `<img src="/images/default.jpg" width="100%" height="100%" />`
            : `<img src="/UpLoadFile/${user.urlAnhDaiDien}" width="100%" height="100%" />`}
                                </div>
                                <div class="mx-3 w-100">
                                    <div id="modal-post-comment-user-name" class="fw-bold">${user?.hoTen}</div>
                                    <div class="d-flex">
                                        <div> ${message}</div>
                                        <div class="mx-2">Vừa xong</div>
                                    </div>
                                    <div class="d-flex my-1">
                                        <div class="">Thích</div>
                                        <div class="mx-1 ">Ẩn</div>
                                        <div id="modal-post-comment-btn-phanhoi" class="d-flex flex-column w-100">
                                            <div  onclick="OpenFormReplyCommentHub(this.getAttribute('data-commentId'))" data-commentId="${comment?.id}">Phản hồi</div>
                                            <div id="post-comment-form-input" class="p-2 w-100 rounded-3 d-none" data-commentId="${comment?.id}">
                                                <div>Trả lời: <span class="text-danger">${user?.hoTen}</span></div>
                                                <textarea id="input-post-comment-reply" placeholder="Viết bình luận..." class="w-100 text-dark" name="Comments"></textarea>
                                                <div class="float-end py-2">
                                                    <button onclick="CloseFormReplyCommentHub(this.getAttribute('data-commentId'))" data-commentId="${comment?.id}" class="btn btn-danger">Hủy</button>
                                                    <button onclick="CreatePostCommentReply(this.getAttribute('data-postId'), this.getAttribute('data-commentId'))" data-commentId="${comment?.id}" data-postId="${post?.id}" class="btn btn-primary">Đăng</button>
                                                </div>
                                            </div>
                                        </div>
                                    </div>
                                    <div id="modal-post-comment-item-reply" data-commentId="${comment?.id}">
                                    </div>
                                </div>
                                <div class="modal-message-tool px-3">
                                    ${(comment?.user?.id == user?.id || post?.authorId == user?.id)
            ?
            `<div class="dropdown">
                                            <a class="btn btn-secondary bg-transparent border-0" href="#" role="button" data-bs-toggle="dropdown" aria-expanded="false">
                                                <i class="fa-solid fa-ellipsis"></i>
                                            </a>

                                            <ul class="dropdown-menu">
                                                <li><a class="dropdown-item text-danger" href="#" onclick="SendRemoveCommentById(this.getAttribute('data-commentId'))" data-commentId="${comment?.id}">Xóa</a></li>
                                            </ul>
                                        </div>`
            : null}
                                </div>
                            </div>
                            </div>`;

    var resultCountComment = document.querySelector(`#result-count-comment[data-postId="${post?.id}"]`);
    if (result == 0) {
        resultCountComment.innerHTML = post.comments.length;
        var div = document.createElement("div");
        var modalPostComment = document.getElementById("modal-post-comment");
        if (modalPostComment != null) {
            modalPostComment.appendChild(div);
            div.innerHTML = html;
        } else {
            console.log("modalPostComment is null");
        }
    }
    // Cuộn thanh cuộn đến cuối cùng
    var elements = document.getElementsByClassName("custom-modal-content"); // Lấy danh sách các phần tử có lớp "message-container"

    // Kiểm tra xem danh sách có phần tử hay không
    if (elements.length > 0) {
        var element = elements[0]; // Lấy phần tử đầu tiên trong danh sách (hoặc phần tử bạn muốn cuộn)

        // Cuộn thanh cuộn đến cuối cùng
        element.scrollTop = element.scrollHeight;
    }
    //
})
//
connection.on("ReceiverMessageListGroup", (group, message, roomId, countMessageNoRead) => {
    var html = `<div id="notify-icon-message-value">${countMessageNoRead}</div>`
    var iconNotifyTinNhan = document.querySelector("#notify-icon-tinnhan");
    if (countMessageNoRead > 0) {
        iconNotifyTinNhan.innerHTML = html;
    }
    //
    var messageHtml = `<a data-roomId="${roomId}" href="/Chat/Chat?idReceiver=${group?.id}" class="list-message_desciption d-flex align-items-center py-2 w-100 px-3 d-block">
         <div class="avatar-mess ">
           <img src="${group?.urlAvatarGroup == null ? `/images/group-default.jpg` : `/UpLoadFile/${group?.urlAvatarGroup}`}" width="100%" height="100%" />
        </div>
        <div class="px-3 d-flex align-items-center justify-content-between w-100">
            <div>
                <h6 class="fw-bold">${group?.groupName}</h6>
                <span class="">${message}</span>
            </div>
            <div>
                <div class="list-mess-time">
                    vừa xong
                </div>
                <div class="list-mess-icon" onclick="toggleContextMenu()">
                    <i class="fa-solid fa-ellipsis"></i>
                    <div class="list-mess_context_menu">
                        <ul>
                            <li>Bỏ ghim hội thoại</li>
                            <li>Chuyển sang mục khác</li>
                            <li>Tắt thông báo</li>
                            <li>Ẩn trò chuyện</li>
                            <li class="text-danger">Xóa hội thoại 1</li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </a>`;

    var messageDescriptions = document.querySelectorAll(".list-message_desciption");
    var isExist = false;

    messageDescriptions.forEach((messageDescription) => {
        if (messageDescription.getAttribute('data-roomId') == roomId) {
            messageDescription.querySelector("span").innerHTML = message;
            return isExist = true;
        } else {
            return isExist = false;
        }
    });
    if (isExist === false) {
        var div = document.createElement("div"); // Fix the 'createElement' function
        document.querySelector("#message-list-user").appendChild(div);
        div.innerHTML = messageHtml;
    }
})
//
connection.on("ReceiverMessageList", (user, receiver, message, roomId, countMessageNoRead) => {
    var html = `<div id="notify-icon-message-value">${countMessageNoRead}</div>`
    var iconNotifyTinNhan = document.querySelector("#notify-icon-tinnhan");
    if (countMessageNoRead > 0) {
        iconNotifyTinNhan.innerHTML = html;
    }
    //
    var messageHtml = `<a data-roomId="${roomId}" href="/Chat/Chat?idReceiver=${user?.id}" class="list-message_desciption d-flex align-items-center py-2 w-100 px-3 d-block">
         <div class="avatar-mess ">
           <img src="${user?.urlAnhDaiDien == null ? `/images/user-default.jpg` : `/UpLoadFile/${user?.urlAnhDaiDien}`}" width="100%" height="100%" />
        </div>
        <div class="px-3 d-flex align-items-center justify-content-between w-100">
            <div>
                <h6 class="fw-bold">${user?.hoTen}</h6>
                <span class="">${message}</span>
            </div>
            <div>
                <div class="list-mess-time">
                    vừa xong
                </div>
                <div class="list-mess-icon" onclick="toggleContextMenu()">
                    <i class="fa-solid fa-ellipsis"></i>
                    <div class="list-mess_context_menu">
                        <ul>
                            <li>Bỏ ghim hội thoại</li>
                            <li>Chuyển sang mục khác</li>
                            <li>Tắt thông báo</li>
                            <li>Ẩn trò chuyện</li>
                            <li class="text-danger">Xóa hội thoại 1</li>
                        </ul>
                    </div>
                </div>
            </div>
        </div>
    </a>`;

    var messageDescriptions = document.querySelectorAll(".list-message_desciption");
    var isExist = false;

    messageDescriptions.forEach((messageDescription) => {
        if (messageDescription.getAttribute('data-roomId') == roomId) {
            messageDescription.querySelector("span").innerHTML = message;
            return isExist = true;
        } else {
            return isExist = false;
        }
    });
    if (isExist === false) {
        var div = document.createElement("div"); // Fix the 'createElement' function
        document.querySelector("#message-list-user").appendChild(div);
        div.innerHTML = messageHtml;
    }
    //

})
connection.on("SendMessageToFriend", (user, receiver, message, roomId, MessageImgFileName, messageCreated) => {
    var currentDate = new Date();
    // Lấy giờ hiện tại
    var currentHour = currentDate.getHours();
    // Lấy phút hiện tại
    var currentMinute = currentDate.getMinutes();
    var messageReceiver = `
    <div  id="message-receive" class="messsage-send d-flex justify-content-start p-1" data-messageId="${messageCreated?.id}">
        <div class="d-flex h-100">
            <div class="avatar-mess">
               <img src="${user?.urlAnhDaiDien == null ? `/images/default.jpg` : `/UpLoadFile/${user?.urlAnhDaiDien}`}" width="100%" height="100%" />
            </div>
            <div class="mx-3 h-100 bg-light rounded-3 w-75">
                ${MessageImgFileName != null
            ? `<div class="text-black p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">
                            <img src="/UpLoadFile/${MessageImgFileName}" width="200px" height="200px"/>
                       </div>`
            : `<div class="text-black p-2 text-wrap text-break" id="chat-message-content" id="chat-message-content" data-messageId="${messageCreated?.id}">${message}</div>`
        }
                <div class="px-2">${currentHour}:${currentMinute}</div>
            </div>
       </div>
        <div class="chat-message-content-item" data-messageId="${messageCreated?.id}">
            <ul class="d-flex">
                <li class="mx-2">
                        <a class="" title="xóa tin nhắn" onclick="RemoveMessageById(this.getAttribute('data-messageId'), this.getAttribute('data-roomId'))" data-messageId="${messageCreated?.id}"  data-roomId="${messageCreated?.conversationId}"><i class="fa-solid fa-trash"></i></a>
                    </li>
            </ul>
        </div>
     </div>
    `;

    // Now 'messageReceiver' contains the dynamically generated HTML based on your conditions.

    var messageSender = `
    <div  id="message-receive" class="message-receive d-flex justify-content-end p-1" data-messageId="${messageCreated?.id}">
        <div class="chat-message-content-item" data-messageId ="${messageCreated?.id}">
            <ul class="d-flex">
                <li>
                <a title="Thu hồi tin nhắn" onclick="RecallMessage(this.getAttribute('data-messageId'), this.getAttribute('data-roomId'), this.getAttribute('data-senderId') )" data-messageId="${messageCreated?.id}" data-roomId="${messageCreated?.conversationId}" data-senderId="${messageCreated?.sender?.id}"><i class="fa-solid fa-rotate-right"></i></a>
                </li>
                 <li class="mx-2">
                        <a class="" title="xóa tin nhắn" onclick="RemoveMessageById(this.getAttribute('data-messageId'), this.getAttribute('data-roomId'))" data-messageId="${messageCreated?.id}"  data-roomId="${messageCreated?.conversationId}"><i class="fa-solid fa-trash"></i></a>
                  </li>
            </ul>
        </div>
        <div class="">
            <div class="mx-3 bg-dark p-3 rounded-3">
                 ${MessageImgFileName != null
            ?
            `<div class="text-black p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">
                     <img src="/UpLoadFile/${MessageImgFileName}" width="200px" height="200px"/>
                </div>`
            :
            `<div class="text-white p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">${message}</div>`
        }
                <div class="pt-3">${currentHour}:${currentMinute}</div>
            </div>
            ${messageCreated?.viewerIds.length > 0 && messageCreated?.viewerIds != null
            ?
            `<div class="float-end p-3">Đã Xem </div>`
            :
            `<div class="float-end p-3">Đã Gửi </div>`
        }
        </div >
    </div >
    `;
    // lấy ra connectId đã lưu bên trong local storage để so sánh với connectId trong database để phân biệt tin nhắn từ ai gửi
    var connectionId = localStorage.getItem("connectionId")
    var div = document.createElement("div");
    document.getElementById("messagesList").appendChild(div);
    if (connectionId == user.connectId) {
        div.innerHTML = messageSender;
    } else {
        div.innerHTML = messageReceiver;
    }
    // Cuộn thanh cuộn đến cuối cùng
    var element = document.getElementsByClassName("message-container"); // Thay thế "yourElementId" bằng ID của phần tử bạn muốn cuộn
    // Cuộn thanh cuộn đến cuối cùng
    var elements = document.getElementsByClassName("message-container"); // Lấy danh sách các phần tử có lớp "message-container"

    // Kiểm tra xem danh sách có phần tử hay không
    if (elements.length > 0) {
        var element = elements[0]; // Lấy phần tử đầu tiên trong danh sách (hoặc phần tử bạn muốn cuộn)

        // Cuộn thanh cuộn đến cuối cùng
        element.scrollTop = element.scrollHeight;
    }
    //hiển thị tin nhắn ra messaga list description
    var messageDescriptions = document.querySelectorAll(".list-message_desciption");
    var isExist = false;
    messageDescriptions.forEach((messageDescription) => {
        if (messageDescription.getAttribute('data-roomId') == roomId) {
            messageDescription.querySelector("span").innerHTML = message;
            return isExist = true;
        } else {
            return isExist = false;
        }
    })
    //

})
//
connection.on("SendMessageToGroup", (user, message, roomId, MessageImgFileName, messageCreated, receiverId) => {
    var currentDate = new Date();
    // Lấy giờ hiện tại
    var currentHour = currentDate.getHours();
    // Lấy phút hiện tại
    var currentMinute = currentDate.getMinutes();
    var messageReceiver = `
    <div id="message-receive" class="messsage-send d-flex justify-content-start p-1" data-messageId="${messageCreated?.id}">
        <div class="d-flex h-100">
            <div class="avatar-mess">
                  <img src="${user?.urlAnhDaiDien == null ? `/images/group-default.jpg` : `/UpLoadFile/${user?.urlAnhDaiDien}`}" width="100%" height="100%" />
            </div>
            <div class="mx-3 h-100 bg-light rounded-3 w-75">
                ${MessageImgFileName != null
            ? `<div class="text-black p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">
                            <img src="/UpLoadFile/${MessageImgFileName}" width="200px" height="200px"/>
                       </div>`
            : `<div class="text-black p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">${message}</div>`
        }
                <div class="px-2">${currentHour}:${currentMinute}</div>
            </div>
       </div>
       <div class="chat-message-content-item" data-messageId="${messageCreated?.id}">
            <ul class="d-flex">
                 <li class="mx-2">
                        <a class="" title="xóa tin nhắn" onclick="RemoveMessageById(this.getAttribute('data-messageId'), this.getAttribute('data-roomId'))" data-messageId="${messageCreated?.id}" data-roomId="${messageCreated?.conversationId}"><i class="fa-solid fa-trash"></i></a>
                    </li>
            </ul>
        </div>
     </div >
    `;
    var messageSender = `
    <div id="message-receive" class="message-receive d-flex justify-content-end p-1" data-messageId="${messageCreated?.id}">
        <div class="chat-message-content-item" data-messageId="${messageCreated?.id}">
            <ul class="d-flex">
               
                <li>
                    <a onclick="RecallMessage(this.getAttribute('data-messageId'), this.getAttribute('data-roomId'), this.getAttribute('data-senderId') )" data-messageId="${messageCreated?.id}" data-roomId="${roomId}" data-senderId="${receiverId}"><i class="fa-solid fa-rotate-right"></i></a>
                </li>
                <li class="mx-2">
                        <a class="" title="xóa tin nhắn" onclick="RemoveMessageById(this.getAttribute('data-messageId'), this.getAttribute('data-roomId'))" data-messageId="${messageCreated?.id}" data-roomId="${messageCreated?.conversationId}"><i class="fa-solid fa-trash"></i></a>
                </li>
            </ul>
        </div>
        <div class="d-flex">
            <div class="mx-3 bg-dark p-3 rounded-3">
                 ${MessageImgFileName != null
            ? `<div class="text-black p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">
                            <img src="/UpLoadFile/${MessageImgFileName}" width="200px" height="200px"/>
                       </div>`
            : `<div class="text-white p-2 text-wrap text-break" id="chat-message-content" data-messageId="${messageCreated?.id}">${message}</div>`
        }
                <div class="pt-3">${currentHour}:${currentMinute}</div>
            </div>
        </div>
    </div >
    `;
    // lấy ra connectId đã lưu bên trong local storage để so sánh với connectId trong database để phân biệt tin nhắn từ ai gửi
    var connectionId = localStorage.getItem("connectionId")
    var div = document.createElement("div");
    document.getElementById("messagesList").appendChild(div);
    if (connectionId == user.connectId) {
        div.innerHTML = messageSender;
    } else {
        div.innerHTML = messageReceiver;
    }
    // Cuộn thanh cuộn đến cuối cùng
    var element = document.getElementsByClassName("message-container"); // Thay thế "yourElementId" bằng ID của phần tử bạn muốn cuộn
    // Cuộn thanh cuộn đến cuối cùng
    var elements = document.getElementsByClassName("message-container"); // Lấy danh sách các phần tử có lớp "message-container"

    // Kiểm tra xem danh sách có phần tử hay không
    if (elements.length > 0) {
        var element = elements[0]; // Lấy phần tử đầu tiên trong danh sách (hoặc phần tử bạn muốn cuộn)

        // Cuộn thanh cuộn đến cuối cùng
        element.scrollTop = element.scrollHeight;
    }
    //hiển thị tin nhắn ra messaga list description
    var messageDescriptions = document.querySelectorAll(".list-message_desciption");
    messageDescriptions.forEach((messageDescription) => {
        if (messageDescription.getAttribute('data-roomId') == roomId) {
            messageDescription.querySelector("span").innerHTML = message;
        }
    })
})
//
function SendRequestAddFriend(receiverId) {
    connection.invoke("SendRequestAddFriend", receiverId).catch(function (err) {
        console.error(err.toString());
    });
}
function SendMessageToFriend(receiverId) {
    var message = document.getElementById("messageInput").value;
    document.getElementById("messageInput").value = "";
    //
    var input = document.getElementById('message-url-file');
    var files = input.files;

    // Kiểm tra xem có tệp được chọn hay không
    if (files.length > 0) {
        var selectedFile = files[0];

        // Tạo một đối tượng FormData mới
        var formData = new FormData();

        // Thêm tệp đã chọn vào đối tượng FormData
        formData.append('file', selectedFile);

        // Gửi đối tượng FormData đến máy chủ
        fetch('/Message/SaveImgMessageToFolder', {
            method: 'POST',
            body: formData
        })
            .then(response => response.json())
            .then(data => {
                connection.invoke("SendMessageToFriend", receiverId, message, selectedFile.name).catch(function (err) {
                    console.error(err.toString());
                });
            })
            .catch(error => {
                console.error(error);
            });
    }
    if (message.length > 0 && message != "") {
        connection.invoke("SendMessageToFriend", receiverId, message, null).catch(function (err) {
            console.error(err.toString());
        });
    }
}
function HandleSendMessageToFriendByKey(idReceiver, event) {
    if (event.key === "Enter") {
        SendMessageToFriend(idReceiver);
    }
}
function SendMessageToGroup(receiverId) {
    var message = document.getElementById("messageInput").value;
    document.getElementById("messageInput").value = "";

    var input = document.getElementById('message-url-file');
    var files = input.files;

    // Kiểm tra xem có tệp được chọn hay không
    if (files.length > 0) {
        var selectedFile = files[0];

        // Tạo một đối tượng FormData mới
        var formData = new FormData();

        // Thêm tệp đã chọn vào đối tượng FormData
        formData.append('file', selectedFile);

        // Gửi đối tượng FormData đến máy chủ
        fetch('/Message/SaveImgMessageToFolder', {
            method: 'POST',
            body: formData
        })
            .then(response => response.json())
            .then(data => {
                connection.invoke("SendMessageToGroup", receiverId, message, selectedFile.name).catch(function (err) {
                    console.error(err.toString());
                });
            })
            .catch(error => {
                console.error(error);
            });
    }
    else if (message.length > 0) {
        connection.invoke("SendMessageToGroup", receiverId, message, null).catch(function (err) {
            console.error(err.toString());
        });
    }

}
function HandleSendMessageToGroupByKey(idReceiver, event) {
    if (event.key === "Enter") {
        SendMessageToGroup(idReceiver);
    }
}
//
function CreatePostComment(postId) {
    var message = document.getElementById("input-post-comment").value;
    document.getElementById("input-post-comment").value = "";
    if (connection.state === signalR.HubConnectionState.Connected && message != "") {
        connection.invoke("CreatePostComment", postId, message).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
//
function CreatePostCommentReply(postId, commentId, commentReplyId) {
    var button = event.target; // Đảm bảo bạn có tham chiếu đúng đến nút được nhấp vào
    var textarea = button.closest('#modal-post-comment-item').querySelector("#input-post-comment-reply");
    var message = textarea.value;

    if (connection.state === signalR.HubConnectionState.Connected && message.length > 0) {
        connection.invoke("CreatePostCommentReply", postId, commentId, commentReplyId, message).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
//Like Post
function CreatePostLike(postId) {
    if (connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("CreatePostLike", postId).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
//
function RecallMessage(messageId, roomId, senderId) {
    if (connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("RecallMessage", messageId, roomId, senderId).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
function RemoveMessageById(messageId, roomId) {
    if (connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("RemoveMessageById", messageId, roomId).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
//
function SendViewReel(reelId, viewerId) {
    if (connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("SendViewReel", reelId, viewerId).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
//
function SendRemoveCommentById(commentId) {
    if (connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("SendRemoveCommentById", commentId).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}
function SendRemoveCommentReplyById(postId, commentId, commentReplyId) {
    if (connection.state === signalR.HubConnectionState.Connected) {
        connection.invoke("SendRemoveCommentReplyById", postId, commentId, commentReplyId).catch(function (err) {
            console.error(err.toString());
        });
    } else {
        console.error("Connection is not in a connected state");
    }
}