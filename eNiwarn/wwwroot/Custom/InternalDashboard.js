jQuery(document).ready(function ($) {
    // $("#btnGoBack a").hide();
    $("#iframe_a").css("height", "0");

    $(".tbl-blank-cell td").each(function () {
        //  $(".tbl-blank-cell").css("border", "1px solid #d3d3d3");
        let thisTd = $(this);
        thisTd.parents(".tbl-blank-cell").css("border", "1px solid #d3d3d3");
        if (thisTd.text() == "" || thisTd.text() == " ") {
            thisTd.addClass("border-none");
        }
    });

    //$("a.pdfFileLink").click(function () {
    //    //     alert("pdf");
    //    //   $(".btn11").show();
    //    //    $(this).attr("src","https://localhost:7017/UsersDocuments/7/2023/104_19_10_2023_14_52_53__171FFA84-0184-4D1E-A0F3-9651D9901408.pdf")
    //    $("#btnGoBack a").show();
    //    $(".processingIndex").hide();
    //    $("#iframe_a").show();
    //    $("#iframe_a").css("height", "100%");
    //});
    $("#btnGoBack a").click(function () {
        //  alert("btn");
        // $(".btn11").show();
        $(".processingIndex").show();
        $(this).hide();
        $("#iframe_a").hide();
        $("#iframe_a").css("height", "0");
    });

    $(".tgc").click(function () {
        $(".col-lg-6").removeClass("col-full");
        $(".col-lg-6").removeClass("col-less");
        //$(this).parents(".col-lg-6").siblings(".col-lg-6").removeClass("col-full");
        //$(this).parents(".col-lg-6").siblings(".col-lg-6").removeClass("col-less");
    });
  
   
  //  $(".tgl, .tgr").click(function () {
      //  let thisParents = $(this).parents(".col-lg-6");
        //$(this).find("i").toggleClass("bxs-left-arrow-circle");
        //$(this).find("i").toggleClass("bxs-right-arrow-circle");
      
        //thisParents.addClass("col-full");
        //thisParents.siblings(".col-lg-6").addClass("col-less");

        //thisParents.siblings(".col-lg-6").removeClass("col-full");
        //thisParents.removeClass("col-less");


        //if ($(this).find("i").hasClass("bxs-left-arrow-circle")) {
        //    thisParents.addClass("col-full");
        //    thisParents.siblings(".col-lg-6").addClass("col-less");

        //    thisParents.siblings(".col-lg-6").removeClass("col-full");
        //    thisParents.removeClass("col-less");
           
        //}
        //if ($(this).find("i").hasClass("bxs-right-arrow-circle")) {
        //    thisParents.addClass("col-less");
        //    thisParents.siblings(".col-lg-6").addClass("col-full");

        //    thisParents.siblings(".col-lg-6").removeClass("col-less");
        //    thisParents.removeClass("col-full");
        //}
  //  });
    $(".tgl").click(function () {
        $(".showL").addClass("col-less");
        $(".showR").addClass("col-full");

        $(".showL").removeClass("col-full");
        $(".showR").removeClass("col-less");
    });
    $(".tgr").click(function () {
        $(".showL").addClass("col-full");
        $(".showR").addClass("col-less");

        $(".showL").removeClass("col-less");
        $(".showR").removeClass("col-full");
    });

});
