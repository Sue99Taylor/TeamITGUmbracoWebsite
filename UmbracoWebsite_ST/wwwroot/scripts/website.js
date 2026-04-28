$(document).ready(function () {
    $("#click-more-news-link").on("click", function () {
        var thisPage = $('#PageNumber')[0].value;
        var thisPageNumber = parseInt(thisPage);
        var pageData = { pageNumber: thisPageNumber + 1 };
        var antiForgeryToken = $('input[name="__RequestVerificationToken"]').val();
        $.ajax(
            {
                url: "/umbraco/surface/news/getnews",
                headers: {
                    RequestVerificationToken: antiForgeryToken
                },
                data: pageData,
                type: "POST",
                success: function (html) {
                    var pn = $('#PageNumber');
                    $(pn).remove();
                    $('#newslist').append(html);
                },
                error: function () {
                    console.log("Error getting next page");
                }
            });
        return false;
    });
});
