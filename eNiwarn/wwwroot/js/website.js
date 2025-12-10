
jQuery(document).ready(function ($) {
    checkPosition();

    $("#password,#Password,#ConfirmPassword").after('<i class="bx bx-show text-dark eyePass"></i>');
    $(".eyePass").click(function () {
        $(this).toggleClass("bxs-low-vision");
        let typeV = $(this).siblings('input');
        if (typeV.attr("type") === "password") {
            typeV.attr("type", "text");
        } else {
            typeV.attr("type", "password");
        }
    });

    $("a#contrast").click(function () {
        $(this).toggleClass("bg-white text-white");
        $("*").toggleClass("text-white");

        //alert("clicked");
    });
    $(".modalbtn").click(function () {
        // alert("hello");
        $(".canimation").toggleClass("cani");
    });


    //media query

    AllPublicNotice();
    LatestPublicNotice();
    OrderCircular();
    let hCardBody = $(".card.sightSideCard .card-body").height();
    // $("div#nav-tabContent").css({ "max-height": "1129.97px", "overflow-y": `${hCardBody - 10}px` });
    $("div#nav-tabContent").css(
        {
            "max-height": `${hCardBody - 38}px`,
            "overflow-y": "auto"
        }
    );

});

function checkPosition() {
    if (window.matchMedia('(max-width: 1179px) and (min-width:1024px)').matches) {
        $(".loginRightSidebar.px-0 form").removeClass("mx-4");
        $(".loginRightSidebar.px-0 form br").css("display", "none");
        $(".loginRightSidebar.px-0 form .form-outline").removeClass("mb-4").addClass("mb-2");
        $(".loginRightSidebar form .form-outline #CaptureCode").parents(".form-outline").addClass("mt-2");
        $(".loginRightSidebar.px-0 #btnSubmit").removeClass("btn-lg");
        $(".loginRightSidebar.px-0 .logreglink a").css("font-size", "12px");

    } else {
        //...
    }
    if (window.matchMedia('(max-width: 767px)').matches) {
        $("*").removeClass("px-0");
    }
}

let todos = [];
async function fetchData() {

    var compdate = new Date();
    compdate.setDate(compdate.getDate() - 30);

    //const response = await fetch('https://cgwa-noc.gov.in/cgwawebapi/api/latestapi');
    let response = GetFatchData('https://cgwa-noc.gov.in/cgwawebapi/api/latestapi', 'Get')


    todos = await response;
    // console.log(todos);
    var data = todos;
    if (data.length > 0) {
        var b = true;
        var dateMax = data.sort((a, b) => b.ConvertDateTimeFormet - a.ConvertDateTimeFormet);
        var dates = [];
        var int_OrderCircular = 0;

        for (var i = 0; i < data.length; i++) {
            var userDate = data[i].ConvertDateTimeFormet;

            from = data[i].ConvertDateTimeFormet.split("/");
            var f = new Date(from[2], from[1] - 1, from[0]);

            //var f = new Date(userDate);

            dates.push(new Date(f));

            const month = f.toLocaleString('default', { month: 'short' });
            const days = f.getDate();
            const years = f.getUTCFullYear();

            let newdate = days + "/" + month + "/" + years;
            if (data[i].ORAndPNFieldFormet == "PublicNotice" || data[i].ORAndPNFieldFormet == "Both") {
                $('#PublicNoticeData').append('<tr><td>' + (i + 1) + '</td><td>' + data[i].DocumentText + '</a></td><td style="color: Red;">' + newdate + '</td><td><a href="https://cgwa-noc.gov.in/cgwawebapi/api/LatestApi?hndID=' + data[i].DocumentCode + '" target="_blank"><img src="../Images/pdf.png" height="25px" width="25px" style="cursor: pointer; cursor: hand" /></a></td></tr>');
            }
            if (compdate <= f) {
                b = true
                $('#tbodyhome').append('<tr><td>' + (i + 1) + '</td><td>' + data[i].DocumentText + '</a></td><td style="color: Red;">' + newdate + '</td><td><a href="https://cgwa-noc.gov.in/cgwawebapi/api/LatestApi?hndID=' + data[i].DocumentCode + '" target="_blank"><img src="../Images/pdf.png" height="25px" width="25px" style="cursor: pointer; cursor: hand" /></a></td></tr>');
            }
            else {
                b = false
            }
            if (data[i].ORAndPNFieldFormet == "OrderCircular" || data[i].ORAndPNFieldFormet == "Both") {
                $('#CircularData').append('<tr><td>' + (int_OrderCircular + 1) + '</td><td>' + data[i].DocumentText + '</a></td><td style="color: Red;">' + newdate + '</td><td><a href="https://cgwa-noc.gov.in/cgwawebapi/api/LatestApi?hndID=' + data[i].DocumentCode + '" target="_blank"><img src="../Images/pdf.png" height="25px" width="25px" style="cursor: pointer; cursor: hand" /></a></td></tr>');
            }
        }
        var maximumDate = new Date(Math.max.apply(null, dates));
        //var minimumDate = new Date(Math.min.apply(null, dates));

        const maximumDatemonth = maximumDate.toLocaleString('default', { month: 'short' });
        const maximumDays = maximumDate.getDate();
        const maximumDateyears = maximumDate.getUTCFullYear();

        var MaxDateAndMonth = maximumDays + ' / ' + maximumDatemonth + ' / ' + maximumDateyears;
        $('#divMaximumDate').append('<p style="font-style:italic">Last Update Date: ' + MaxDateAndMonth + '</p>')

        if (b) { $('#NoData1').Show(); }
        else { $('#NoData1').hide(); }
    }


}



async function LatestPublicNotice() {
    const response = await fetch('https://cgwa-noc.gov.in/cgwawebapi/api/latestapi/GetLatestOrderCircularList?NoticeType=1&DaysBefore=0');
    todos = await response.json();
    var data = todos;
    if (data.length > 0) {
        var b = true;
        for (var i = 0; i < 10; i++) {
            $('#tbodyhome').append('<tr><td>' + (i + 1) + '</td><td>' + data[i].DocumentText + '</td><td style="color: Red;">' + data[i].ConvertDateTimeFormet + '</td><td><a href="https://cgwa-noc.gov.in/cgwawebapi/api/LatestApi?hndID=' + data[i].DocumentCode + '" target="_blank"><img alt="pdf" src="../Images/pdf.png" height="25px" width="25px" style="cursor: pointer; cursor: hand" /></a></td></tr>');
        }
        if (b) { $('#NoData1').show(); }
        else { $('#NoData1').hide(); }
    }
}
async function OrderCircular() {

    const response = await fetch('https://cgwa-noc.gov.in/cgwawebapi/api/latestapi/GetLatestOrderCircularList?NoticeType=2&DaysBefore=0');
    todos = await response.json();
    var data = todos;
    if (data.length > 0) {
        var b = true;
        for (var i = 0; i < data.length; i++) {
            $('#CircularData').append('<tr><td>' + (i + 1) + '</td><td>' + data[i].DocumentText + '</td><td style="color: Red;">' + data[i].ConvertDateTimeFormet + '</td><td><a href="https://cgwa-noc.gov.in/cgwawebapi/api/LatestApi?hndID=' + data[i].DocumentCode + '" target="_blank"><img alt="pdf" src="../Images/pdf.png" height="25px" width="25px" style="cursor: pointer; cursor: hand" /></a></td></tr>');
        }
        if (b) { $('#NoData1').show(); }
        else { $('#NoData1').hide(); }
    }
}
async function AllPublicNotice() {

    const response = await fetch('https://cgwa-noc.gov.in/cgwawebapi/api/latestapi/GetLatestOrderCircularList?NoticeType=1&DaysBefore=0');
    todos = await response.json();
    var data = todos;
    if (data.length > 0) {
        var b = true;
        for (var i = 0; i < data.length; i++) {
            $('#PublicNoticeData').append('<tr><td>' + (i + 1) + '</td><td>' + data[i].DocumentText + '</td><td style="color: Red;">' + data[i].ConvertDateTimeFormet + '</td><td><a href="https://cgwa-noc.gov.in/cgwawebapi/api/LatestApi?hndID=' + data[i].DocumentCode + '" target="_blank"><img alt="pdf" src="../Images/pdf.png" height="25px" width="25px" style="cursor: pointer; cursor: hand" /></a></td></tr>');
        }
        if (b) { $('#NoData1').show(); }
        else { $('#NoData1').hide(); }
    }
}

