
    var parentDivs = document.querySelectorAll(".list-mess-icon");
    // Lặp qua từng thẻ cha và thêm lắng nghe sự kiện click
    parentDivs.forEach(function (parentDiv) {
        parentDiv.addEventListener("click", function () {
            var childDiv = this.querySelector(".list-mess_context_menu");
            if (childDiv.style.display === "none") {
                childDiv.style.display = "block"; // Hiển thị thẻ con khi click
            } else {
                childDiv.style.display = "none"; // Ẩn thẻ con khi click lại
            }
        });
    });
