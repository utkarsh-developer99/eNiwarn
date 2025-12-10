let pageUrl = window.location.pathname;
pageUrl = pageUrl.split("/");





$(document).ready(function () {
    let pageUrlN = window.location.href;
    pageUrlN = pageUrlN.split("?");

    let InvestorSWSIdNText = null;
    let InvestorSWSIdN = null;
    let InvestorRequestIdNText = null;
    let InvestorRequestIdN = null;
    let ApprovalIdsNText = null;
    let ApprovalIdsN = null;
    if (pageUrlN[1] != null) {
        InvestorSWSIdNText = pageUrlN[1].split("=")[0];
        InvestorSWSIdN = pageUrlN[1].split("=")[1];
    }
    if (pageUrlN[2] != null) {
        InvestorRequestIdNText = pageUrlN[2].split("=")[0];
        InvestorRequestIdN = pageUrlN[2].split("=")[1];
    }
    if (pageUrlN[3] != null) {
        ApprovalIdsNText = pageUrlN[3].split("=")[0];
        ApprovalIdsN = pageUrlN[3].split("=")[1];
    }
    if (pageUrlN[4] != null) {
        ApprovalIdsNText = pageUrlN[3].split("=")[0];
        ApprovalIdsN = pageUrlN[3].split("=")[1];
    }
    let appCodeApplication = $("#ApplicationCode").val();
    if (InvestorSWSIdNText == "InvestorSWSId" && InvestorRequestIdNText == "InvestorRequestId" && ApprovalIdsNText == "ApprovalId") {
        if (ApprovalIdsN != null) {
            $(".dashboardApi").show();
            $(".dashboardnorms").hide();
        } else {
            $(".dashboardApi").hide();
            $(".dashboardnorms").show();
        }
        apiLeftMenu(InvestorSWSIdN, InvestorRequestIdN, ApprovalIdsN);
        // $("#ApiDash").attr("href", `../ProfileDashboard/NocapUser?${InvestorSWSIdNText}=${InvestorSWSIdN}?${InvestorRequestIdNText}=${InvestorRequestIdN}?${ApprovalIdsNText}=${ApprovalIdsN}`);
    } else if (appCodeApplication != undefined) {
        EBindAppDetail(appCodeApplication);
    }



    $(".menu-inner li").each(function (index) {
        let dataItemAtt = $(this).attr("data-menu-item");
        if (pageUrl[pageUrl.length - 1] == dataItemAtt) {
            $(".menu-inner li").removeClass("active");
            $(this).addClass("active");
        }
    });
    let menuItem = $(".menu-item .menu-sub li.active");
    if (menuItem.hasClass("active") == true) {
        menuItem.parents(".menu-item").addClass("active open");
    }
});
function EBindAppDetail(appCodeApplication) {
    // alert(appCode);

    if (appCodeApplication > 0) {
     /*   $(".loadingText").show();*/
        // $("#appBasicDetailsDiv").parents(".partialItem").append(dProgress);

        $.ajax({
            url: '../../AppBasicDetails/EditApplicationBasicDetail',
            // url: '@Url.Action("EditApplicationBasicDetail", "AppBasicDetails")',
            type: 'POST',
            dataType: "json",
            data: { AppCode: appCodeApplication },
            success: function (response) {
                // console.log("ss", response);
             /*   $(".loadingText").hide();*/
                if (response.objUserNswsM.approvalId != null) {
                    $("body").append(`<input type='hidden' value='${response.objUserNswsM.investorSwsId}' id='investorSWSIdCode' />
                    <input type='hidden' value='${response.objUserNswsM.investorReqId}' id='investorRequestIdCode' />
                    <input type='hidden' value='${response.objUserNswsM.approvalId}' id='approvalIdCode' />
                     <input type='hidden' value='${response.objUserNswsM.projectId}' id='investorProjectId' />
                    `);
                    apiLeftMenu(response.objUserNswsM.investorSwsId, response.objUserNswsM.investorReqId, response.objUserNswsM.approvalId);

                    $(".dashboardApi").show();
                    $(".dashboardnorms").hide();
                } else {
                    $(".dashboardApi").hide();
                    $(".dashboardnorms").show();
                }
            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }
}
function apiLeftMenu(investorSwsId, investorReqId, approvalId) {
    $(".dashboardApi a").each(function () {
        let hrefLnk = $(this).attr("href");
        $(this).attr("href", `${hrefLnk}?InvestorSWSId=${investorSwsId}?InvestorRequestId=${investorReqId}?ApprovalId=${approvalId}`);
    })
}