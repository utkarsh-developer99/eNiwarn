
jQuery(document).ready(function ($) {
    $(".container").addClass("container-fluid").removeClass("container");
    $(".container-xxl").addClass("container-fluid").removeClass("container-xxl");
    $(".logOutWeb").click(function () {
        sessionStorage.removeItem("QueryName");
        sessionStorage.removeItem("apptcode");
        sessionStorage.removeItem("tgShow");
    })
    $("span#tt").click(function () {
        $(".app-brand.demo").toggle();
        $(".layout-page").parents(".layout-container").toggleClass("tgFull");
        // $(".layout-container aside").toggleClass("tgMiner");
    })


    if ($("table").parents().hasClass("table-responsive") == false) {
        $("table").parent().addClass("table-responsive");
    }
    let newLineMsg = $(".newLineMsg").text();
    newLineMsg = newLineMsg.split("/n");
    $(".newLineMsg").html("");
    for (const item of newLineMsg) {
        $(".newLineMsg").append(`<span>${item}</span>`)
    }
    // $('#xyz').val(0);
    let i = 0;
    //$("#tt").click(function () {
    //    i += 1;
    //    console.log(i);
    //    if (i % 2 != 0) {
    //        $(".app-brand.demo").hide();
    //        //$(this).find("i").removeClass("bx-menu");
    //        //$(this).find("i").addClass("bx-x");
    //        $(".layout-page").css({
    //            "margin-left": "0px",
    //            "width": "100%",
    //        });
    //        $("#layout-menu").css({
    //            "margin-left": "0px",
    //            "width": "0",
    //        });
    //        $(".layout-page").toggleClass("tgFull");
    //    } else {
    //        $(".app-brand.demo").show();
    //        //$(this).find("i").addClass("bx-menu");
    //        //$(this).find("i").removeClass("bx-x");
    //        $(".layout-page").css({
    //            "margin-left": "18%",
    //            "width": "82%",
    //        });
    //        $("#layout-menu").css({
    //            "margin-left": "0px",
    //            "width": "18%",
    //        });
    //        $(".layout-page").toggleClass("tgFull");
    //    }
    //});


    // $('#xyz').val(0);
    let item = 1;
    const ulLength = $("#progressbar li").length;
    // console.log(ulLength);
    let widths = 96.5 / ulLength;
    const wConst = 96.5 / ulLength;
    let widths100 = 100 / ulLength;
    const wConst100 = 100 / ulLength;
    $("#progressbarId .progress-bar").css("width", `${widths100}%`);
    // console.log(widths);
    $(".partialView .partialItem").hide();
    $(`.partialView .partialItem:nth-child(1)`).show();

    $(".btn-next").click(function () {
        //if (item == 1) {
        //   // appBasicDetails();
        //    //SaveNBCDetail();
        //}
        if ($('#xyz').val() == 1) {
            if (item > 0 && item < ulLength) {
                $(`#progressbar li:nth-child(${item + 1})`).addClass("active");
                $(`.partialView .partialItem:nth-child(${item})`).hide();
                $(`.partialView .partialItem:nth-child(${item + 1})`).show();
                item = item + 1;

                $('#idIndex').val(0);
                $('#xyz').val(0);
                $('#xyzdraft').val(0);
            }
            if (widths > 0 && widths < 99 - wConst) {
                $(".imgbelowline2").css({
                    width: `${widths + wConst}%`
                });
                $("#progressbarId .progress-bar").css("width", `${widths100 + wConst100}%`);
                widths = widths + wConst;
                widths100 = widths100 + wConst100;

            }
        }


        // console.log(`${item}, ${widths}`);
    });
    $(".btn-prev").click(function () {
        if (item > 1 && item < ulLength + 1) {
            $(`#progressbar li:nth-child(${item})`).removeClass("active");
            $(`.partialView .partialItem:nth-child(${item})`).hide();
            $(`.partialView .partialItem:nth-child(${item - 1})`).show();
            item = item - 1;
        }
        if (widths > wConst + 1 && widths < 98) {
            $(".imgbelowline2").css({
                width: `${widths - wConst}%`
            });
            $("#progressbarId .progress-bar").css("width", `${widths100 - wConst100}%`);
            widths = widths - wConst;
            widths100 = widths100 - wConst100;
        }
        //  console.log(`${item}, ${widths}`);
    });
    //  active class for top menu list in external
    let pageUrl1 = window.location.pathname;
    pageUrl1 = pageUrl1.split("/");
    //let pageDataItem = $("input#pageLink").val();
    //$(document).ready(function () {
    $("#progressbar li").each(function (index) {
        let dataMenu_Link = $(this).attr("data-menu");
        if ($(this).hasClass("firstOnlyBar")) {
            //  alert("s");
        }
        if (pageUrl1[pageUrl1.length - 1] == dataMenu_Link) {
            $("#progressbar li").removeAttr("id");
            $("#progressbar li").removeClass("current");
            $(this).attr("id", "account");
            $(this).addClass("current");
            //let itemx = $(this).index();

            //if (ulLength > 0) {
            //    $("div#greenBar").css("width", `${wConst100 * (itemx + 1)}%`);
            //} else {
            //    $("div#greenBar").css("width", `${wConst100 * (1)}%`);
            //}

        }
    });


    // });
    //  active class for top menu list in external
    let lElemItem = $("ul#progressbar li").length;
    let currItem = $("ul#progressbar li#account").index();
    lElemItem = 100 / lElemItem;
    $("div#progressbarId #greenBar").css({ "width": `calc(${lElemItem}*${currItem + 1}%)` });
    let countNItem = 0;
    $('ul#progressbar li a').each(function () {
        ++countNItem;
    });
    let zzz = lElemItem * (currItem+ 1);
    zzz = (lElemItem * countNItem) - zzz;
    $("div#progressbarId #grayBar").css({ "width": `calc(${zzz}%)` });
    //console.log(countNItem);
    $("#accordionExample .accordion-collapse").attr("data-bs-parent", "#accordionExample");
   

});




function stepsFun(id) {
    $(`#${id}`).removeClass("btn-primary").addClass("btn-success");
    $(`#${id}`).parents(".container-xxl").find(".btntoggle").removeClass("btn-primary").addClass("btn-success");
    $(`#${id}`).parents(".container-xxl").find(".btn-toggle").removeClass("btn-primary").addClass("btn-success");
    $(`#${id}`).parents(".container-xxl").find(".btntoggle").after('<i class="bx bx-check-circle mb-1 text-theme3"></i>');
    let idCollapse = $(`#${id}`).parents(".container-xxl").next().next().find(".btntoggle").attr("aria-controls");
    $(`#${id}`).parents(".container-xxl").next().next().find(".card-dissable").removeClass("card-dissable");
    let next = $(`#${id}`).parents(".container-xxl").next().next();
    next.find(".collapse").attr("id", idCollapse);
    const ids = id;
    setTimeout(() => {
        //  $(`#${id}`).parents(".container-xxl").find(".btn-toggle").click();
        $(`#${id}`).parents(".container-xxl").find(".btn-toggle").trigger('click');
    }, 1000)
}


function ValidateIntegerValue(e) {
    // Allow: backspace, delete, tab, escape, enter and .
    if ($.inArray(e.keyCode, [46, 8, 9, 27, 13, 110,190]) !== -1 ||
        // Allow: Ctrl+A, Command+A
        (e.keyCode == 65 && (e.ctrlKey === true || e.metaKey === true)) ||
        // Allow: home, end, left, right, down, up
        (e.keyCode >= 35 && e.keyCode <= 40)) {
        // let it happen, don't do anything
        return;
    }
    // Ensure that it is a number and stop the keypress
    if ((e.shiftKey || (e.keyCode < 48 || e.keyCode > 57)) && (e.keyCode < 96 || e.keyCode > 105)) {
        e.preventDefault();
    }
}




//let summ = 0;
//setTimeout(() => {
//    for (let i = 1; $("#BreakupofWaterRequirementBody1 tr").length - 1; i++) {
//        summ += $(`tbody#BreakupofWaterRequirementBody1 tr:nth-child(${i}) td:nth-child(2) input`).val();
//    }
//    console.log(summ);
//}, 2200)





function showLoader() {
    $('.loaderGif').show(); // Add loading class to body
    $('#overlay').show();
    $('.content_wrapper').addClass('faded-content'); // Remove loading class from body
}

function hideLoader() {
    $('.loaderGif').hide(); // Add loading class to body
    $('#overlay').hide();
    $('.content_wrapper').removeClass('faded-content'); // Remove loading class from body
}

 