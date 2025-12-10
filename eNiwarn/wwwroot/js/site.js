// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
jQuery(document).ready(function ($) {
    $(".tbl-blank-cell td").each(function () {
      //  $(".tbl-blank-cell").css("border", "1px solid #d3d3d3");
        let thisTd = $(this);
        thisTd.parents(".tbl-blank-cell").css("border", "1px solid #d3d3d3");
        if (thisTd.text() == "" || thisTd.text() == " ") {
            thisTd.addClass("border-none");
        }
    });
    //remove links from pp
   // $("ul#progressbar li a").removeAttr("href");
    // $("ul#progressbar li a").attr("href", "#");
    //remove links from pp
    setInterval(() => { $(".si").toggleClass("bxs-bell-ring") }, 1000);
    $(".btn-toggle").click(function () {
        var zClass = $(this).find("i").hasClass("bx-plus");
        if (zClass) {
            $(this).find("i").removeClass("bx-plus");
            $(this).find("i").addClass("bx-minus");
        } else {
            $(this).find("i").addClass("bx-plus");
            $(this).find("i").removeClass("bx-minus");
        }
    });
    //$("#password,#Password,#ConfirmPassword").after('<i class="bx bx-show text-dark eyePass"></i>');
    //$(".eyePass").click(function () {
    //    $(this).toggleClass("bxs-low-vision");
    //    let typeV = $(this).siblings('input');
    //    if (typeV.attr("type") === "password") { 
    //        typeV.attr("type", "text");
    //    } else {
    //        typeV.attr("type", "password");
    //    }
    //});
    $(".btntoggle").click(function () {
        $(this).parents(".col-md-8").siblings(".col-md-4").find(".btn-toggle").click();
    });
    //$("#LocationDetailsDiv, .LocationDetailsDiv").hide();
    //  code here
});


//function clickme() {
//    $.ajax({
//        url: '/Login/RandomNoGenrate',    
//        dataType: "json",
//        type: "POST",
//        contentType: "application/json; charset=utf-8",
//        async: true,
//        success: function (response) {
//            var result = response
//              $("#CaptureCode").empty();
//            //console.log(resultresult);
//            if (result !== null) {
//                $("#CaptureCode").html(result);
//                let str = $("#CaptureCode").text();
//                $("#CaptureCode").html(null);
//                // console.log(str);
//                for (const item of str) {
//                    $("#CaptureCode").append(`<span>${item}</span>`);
//                }
//            }
            
//            //for (var i = 0; i < str.length; i++) {
//            //    // console.log(str[i]);
//            //    $("#CaptureCode").append(`<span>${str[i]}</span>`);
//            //   // document.getElementById("CaptureCode").innerHTML += `<span>${str[i]}</span>`;
//            //}

//        },
//        error: function (errormessage) {
//            result = errormessage;
//        }
//    });
//}



//captcha sign up code random Number

function runTimer(seconds) {
    document.getElementById("SecondsPlay").innerHTML = seconds + "s";
    var interval = setInterval(function () {
        seconds--;
        document.getElementById("SecondsPlay").innerHTML = seconds + "s";
        if (seconds === 0) {
            clearInterval(interval);
            document.getElementById("SecondsPlay").style.display = "none";
            $("#GetOTP").removeAttr("disabled");
        }
    }, 1000);
}
//runTimer(6);
$("#GetOTP").click(function () {
    document.getElementById("SecondsPlay").style.display = "block";
    runTimer(30);
    $(this).attr("disabled", "disabled");
});
$("#PasswordField").hide();
$("#VerifyOTP").click(function () {
    $("#PasswordField").show();
});