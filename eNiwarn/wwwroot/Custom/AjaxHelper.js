function Post(url, data) {
    var result;
    $.ajax({
        url: url,
        dataType: "json",
        data: JSON.stringify(data),
        type: "POST",
        async: false,
        contentType: "application/json; charset=utf-8",
        success: function (response) {
            result = response
        },
        error: function (errormessage) {
            result = errormessage;
        }
    });  
    return result;
}
function Get(url, data) {
    var result;
    $.ajax({
        url: url,
        dataType: "json",
        type: "Get",
        contentType: "application/json; charset=utf-8",
        async: false,
        success: function (response) {
            result = response
            
        },
        error: function (errormessage) {
            result = errormessage;
        }
    });
    return result;
}
function ValidateResponse(response) {
    return response != "" && response != undefined && response.statusCode == 200;
}

async function GetFatchData(url, data) {
    let result = await fetch(url);
    result = await result.json();    
    return result;
}
async function PostFatchData(url, data) {
    let result = await fetch(url,data);
    result = await result.json();
    return result;
}