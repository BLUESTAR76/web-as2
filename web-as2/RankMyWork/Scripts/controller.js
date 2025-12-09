const API_BASE = "/Works/";
let currentSort = "comprehensive";
let currentFilter = "all";
let currentPage = 1;
const pageSize = 6;
const baseUrl = window.location.origin || window.location.protocol + "//" + window.location.host;

$(function () {
    
    const fullscreenDom = `
        <div class="img-fullscreen-mask">
            <div class="img-fullscreen-container">
                <span class="img-fullscreen-close">&times;</span>
                <img class="img-fullscreen" src="" alt="Fullscreen Image">
            </div>
        </div>
    `;
    $("body").append(fullscreenDom);

   
    $(".img-fullscreen-close").click(hideImageFullscreen);
    $(".img-fullscreen-mask").click(function (e) {
       
        if (e.target === this) hideImageFullscreen();
    });

    if (window.location.pathname.includes("Ranking")) {
        initRankingPage();
    } else {
        initHomePage();
    }
});


function initHomePage() {
    $.ajax({
        url: "/Works/GetWorks",
        type: "GET",
        data: { sortType: "comprehensive", filterType: "all", page: 1, pageSize: 6 },
        success: function (res) {
            if (res.Success) {
                renderWorks(res.Works, "hot-works-container");
            }
        },
        error: function (err) {
            console.error("Failed to get popular works：", err);
        }
    });

    $("#search-btn").click(handleSearch);
    $("#search-input").keyup(function (e) {
        if (e.key === "Enter") handleSearch();
    });
}


function initRankingPage() {
    loadRankedWorks();

    $(".sort-btn").click(function () {
        $(".sort-btn").removeClass("active");
        $(this).addClass("active");
        currentSort = $(this).data("sort");
        currentPage = 1;
        loadRankedWorks();
    });

    $(".filter-btn").click(function () {
        $(".filter-btn").removeClass("active");
        $(this).addClass("active");
        currentFilter = $(this).data("type");
        currentPage = 1;
        loadRankedWorks();
    });
}


function loadRankedWorks() {
    $.ajax({
        url: API_BASE + "GetWorks",
        type: "GET",
        data: {
            sortType: currentSort,
            filterType: currentFilter,
            page: currentPage,
            pageSize: pageSize
        },
        success: function (res) {
            if (res.Success) {
                renderWorks(res.Works, "ranking-works-container");
                renderPagination(res.TotalPages);
            }
        },
        error: function (err) {
            console.error("Failed to get chart rankings：", err);
        }
    });
}

/**
 * 
 * @param {Array} works 
 * @param {String} containerId 
 */
function renderWorks(works, containerId) {
    const $container = $("#" + containerId);
    $container.empty();

    if (works.length === 0) {
        $container.html('<p style="text-align: center; padding: 2rem;">No works</p>');
        return;
    }

    works.forEach(function (work) {
        let mediaUrl = work.Url;
        if (mediaUrl.startsWith("~/")) {
            const relativePath = mediaUrl.substring(2);
            mediaUrl = baseUrl + "/" + relativePath;
            mediaUrl = mediaUrl.replace(/\/\/+/g, "/");
        }

        let mediaContent = "";
        if (work.Type === "image") {
           
            mediaContent = `<img src="${mediaUrl}" alt="${work.Title}" 
                                data-workid="${work.Id}"
                                data-img-url="${mediaUrl}"  
                                class="work-media-img"
                                onerror="this.src='${baseUrl}/Content/Images/R.jpg'">`;
        } else {
            mediaContent = `<div class="video-container" data-workid="${work.Id}" data-video-url="${mediaUrl}">
                                <iframe src="${mediaUrl}" frameborder="0" class="work-media-video"></iframe>
                             </div>`;
        }

        const likeBtnClass = work.IsLiked ? "like-btn liked" : "like-btn";
        const likeBtnText = work.IsLiked ? "liked" : "like";
        const likeBtnDisabled = work.IsLiked ? "disabled" : "";

        const workCard = `
            <div class="work-card" data-workid="${work.Id}">
                <div class="work-media">${mediaContent}</div>
                <div class="work-info">
                    <h3>${work.Title}</h3>
                    <p>Contributor：${work.Uploader}</p>
                    <div class="work-stats">
                        <span class="view-count">👁️ ${work.ViewCount}</span>
                        <span class="like-count">❤️ ${work.LikeCount}</span>
                    </div>
                    <button class="${likeBtnClass}" onclick="recordLike(${work.Id}, this)" ${likeBtnDisabled}>${likeBtnText}</button>
                </div>
            </div>
        `;
        $container.append(workCard);
    });

    
    $container.off("click", ".work-media-img").on("click", ".work-media-img", function () {
        const workId = $(this).data("workid");
        const imgUrl = $(this).data("img-url"); 
        
        recordView(workId, false);
        
        showImageFullscreen(imgUrl);
        
        $(this).off("click");
    });

    
    $container.off("click", ".video-container").on("click", ".video-container", function () {
        const workId = $(this).data("workid");
        const videoUrl = $(this).data("video-url");
        recordView(workId, true, videoUrl);
        $(this).off("click");
    });
}

/**
 * 
 * @param {Number} workId 
 * @param {Boolean} isJump 
 * @param {String} jumpUrl 
 */
function recordView(workId, isJump = false, jumpUrl = "") {
    $.ajax({
        url: API_BASE + "RecordView",
        type: "POST",
        data: { workId: workId },
        dataType: "json",
        contentType: "application/x-www-form-urlencoded; charset=UTF-8",
        success: function (res) {
            if (res && res.Success) {
                $(`.work-card[data-workid="${workId}"] .view-count`).text(`👁️ ${res.NewViewCount}`);
                console.log(`Work${workId}Views updated to：${res.NewViewCount}`);

                if (isJump && jumpUrl) {
                    window.open(jumpUrl, "_blank");
                }
            } else {
                console.warn("Failed to record view count：", res?.Message || "Unknown error");
                if (isJump && jumpUrl) {
                    window.open(jumpUrl, "_blank");
                }
            }
        },
        error: function (xhr, status, error) {
            console.error("Failed to record views：", error, "Status code：", xhr.status);
            if (isJump && jumpUrl) {
                window.open(jumpUrl, "_blank");
            }
        }
    });
}

/**
 * 
 * @param {Number} workId 
 * @param {HTMLElement} btn 
 */
function recordLike(workId, btn) {
    $.ajax({
        url: API_BASE + "RecordLike",
        type: "POST",
        data: { workId: workId },
        dataType: "json",
        contentType: "application/x-www-form-urlencoded; charset=UTF-8",
        success: function (res) {
            if (res && res.Success) {
                $(`.work-card[data-workid="${workId}"] .like-count`).text(`❤️ ${res.NewLikeCount}`);
                $(btn).addClass("liked").prop("disabled", true).text("liked");
            } else {
                alert(res.Message);
            }
        },
        error: function (err) {
            console.error("Failed to record like：", err);
        }
    });
}

/**
 * 
 * @param {Number} totalPages 
 */
function renderPagination(totalPages) {
    const $container = $("#pagination-container");
    $container.empty();

    if (totalPages <= 1) return;

    const $prevBtn = $("<button>").addClass("page-btn").text("Previous page").prop("disabled", currentPage === 1);
    $prevBtn.click(function () {
        currentPage--;
        loadRankedWorks();
    });
    $container.append($prevBtn);

    for (let i = 1; i <= totalPages; i++) {
        const $pageBtn = $("<button>").addClass("page-btn").text(i).toggleClass("active", i === currentPage);
        $pageBtn.click(function () {
            currentPage = i;
            loadRankedWorks();
        });
        $container.append($pageBtn);
    }

    const $nextBtn = $("<button>").addClass("page-btn").text("Next page").prop("disabled", currentPage === totalPages);
    $nextBtn.click(function () {
        currentPage++;
        loadRankedWorks();
    });
    $container.append($nextBtn);
}

/**
 * 
 */
function handleSearch() {
    const keyword = $("#search-input").val().trim().toLowerCase();
    if (!keyword) {
        initHomePage();
        return;
    }

    $.ajax({
        url: API_BASE + "GetWorks",
        type: "GET",
        data: { sortType: "comprehensive", filterType: "all", page: 1, pageSize: 6 },
        success: function (res) {
            if (res.Success) {
                const filteredWorks = res.Works.filter(work =>
                    work.Title.toLowerCase().includes(keyword) ||
                    work.Uploader.toLowerCase().includes(keyword)
                );
                renderWorks(filteredWorks, "hot-works-container");
            }
        }
    });
}


/**
 * 
 * @param {String} imgUrl 
 */
function showImageFullscreen(imgUrl) {
  
    $(".img-fullscreen").attr("src", imgUrl);
    $(".img-fullscreen-mask").css("display", "flex");
    $("body").css("overflow", "hidden");
}

/**
 * 
 */
function hideImageFullscreen() {
   
    $(".img-fullscreen").attr("src", "");
    $(".img-fullscreen-mask").hide();
    $("body").css("overflow", "auto");
}