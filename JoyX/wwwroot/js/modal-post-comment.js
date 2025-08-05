var modalPostCommentItem = document.querySelectorAll("#modal-post-comment-item");

modalPostCommentItem.forEach((item) => {
    var postCommentFormInput = item.querySelector("#post-comment-form-input");
    var btnCloseCommentReply = item.querySelector("#btn-close-comment-reply");
    var btnPhanHoi = item.querySelector("#modal-post-comment-btn-phanhoi");
    var nameUser = item.querySelector("#modal-post-comment-user-name");
    btnPhanHoi.addEventListener('click', (e) => {
        postCommentFormInput.classList.remove("d-none");
    });

    btnCloseCommentReply.addEventListener('click', (e) => {
        e.stopPropagation(); // Stop the click event from propagating to the parent element
        postCommentFormInput.classList.add("d-none");
    });
});


function OpenFormReplyComment(button) {
    var postCommentFormInput = button.querySelector("#post-comment-form-input");    
    postCommentFormInput.classList.remove("d-none");
}
function CloseFormReplyComment(button) {
    var postCommentFormInput = button.querySelector("#post-comment-form-input");
    postCommentFormInput.classList.add("d-none");
}


function CloseFormReplyCommentHub(commentId) {
    var postCommentFormInput = document.querySelector(`#post-comment-form-input[data-commentId="${commentId}"]`);
    postCommentFormInput.classList.add("d-none");
}
function OpenFormReplyCommentHub(commentId) {
    var postCommentFormInput = document.querySelector(`#post-comment-form-input[data-commentId="${commentId}"]`);
    postCommentFormInput.classList.remove("d-none");
}