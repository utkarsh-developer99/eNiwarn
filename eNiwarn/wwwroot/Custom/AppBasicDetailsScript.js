

jQuery(document).ready(function ($) {

    const ppDataArray = {
        //Basic Profile fields
        // appPurposeName: 1,
        GroundWaterUtilization: 1,
        AppTypeName: 1,
        appSubTypeName: 1,
        ApplTypeCategory: 1,
        QuantumData: 0,
        WaterQualityType: 1,
        /*  EC: 1,*/
        DateOfCommencementExistingNOC: 1,
        WheatherNOCObtainedForExistingUsageOfGroundwater: 1,


        OldNOC: 1,
        OldNOCAttatchment: 1,
        WhetherIndustryIsMSME: 1,
        MSMEType: 1,
        drinkingDomesticUse: 1,
        //ConstructionUse:1,
        //CommercialUse:1,
        //DewateringUse:1,
        //location details fields
        DropCompnayName: 0,
        ProjectName: 1,
        stateField: 1,
        districtField: 1,
        WhetherTheProjectFallsInWetlandArea: 1,
        SubDistrict: 1,
        Address: 1,
        Pincode: 1,
        Latitude: 1,
        Longitude: 1,

        GreenBeltArea: 1,


    }

    //#region Application basic fields

    //const DropCompnayName = `<div class="col-md-6 mb-3"><label class="form-label" for="CompanyNameCode">Project Name</label><span class="text-danger">*</span>
    //                        <select id="CompanyNameCode" name="CompanyNameCode" class="select2 form-select" required>
    //                            <option value="">-- Select --</option>
    //                        </select></div>`;
    const ProjectName = `<div class="col-md-6 mb-3"><label class="form-label" for="ProjectName">Project Name</label><span class="text-danger">*</span>
                         <input type="text" class="form-control" name="ProjectName" id="ProjectName" placeholder="ProjectName" maxlength="200" required/>
                            </div>`;
    const EC = `<div class="col-lg-6 mb-3">
    <label class="form-label" for="EC">Electrical Conductivity</label>
    <input type="number" class="form-control" name="EC" value="0" id="EC" placeholder="EC">
</div>`;
    const appPurposeName = `<div class="col-md-6 mb-3"><label class="form-label" for="ApplicationPurposeCode">Application Purpose</label><span class="text-danger">*</span>
                            <select id="ApplicationPurposeCode" name="ApplicationPurposeCode" class="select2 form-select" required>
                                <option value="">-- Select --</option>
                            </select></div>`;
    const appSubTypeName = `<div class="col-md-6 mb-3"><label class="form-label" for="AppSubTypeCode">Application Sub Type</label><span class="text-danger">*</span>
                            <select id="AppSubTypeCode" name="AppSubTypeCode" class="select2 form-select" required>
                                <option value="">-- Select --</option>
                            </select></div>`;
    const locationDetails = `<div class="col-lg-12 mb-3">
        <h5 class="mb-0">Project Location Details</h5>
    </div>`;
    const AppTypeName = `<div class="col-md-6 mb-3"><label class="form-label" for="ApplicationTypeCode">Application Type</label><span class="text-danger">*</span>
                            <select id="ApplicationTypeCode" name="ApplicationTypeCode" class="select2 form-select" required>
                                <option value="">-- Select --</option>
                            </select></div>`;
    const WaterQualityType = `<div class="col-md-6 mb-3"><label class="form-label" for="WaterQualityTypeCode">Water Quality Type</label><span class="text-danger">*</span>
                             <select id="WaterQualityTypeCode" name="WaterQualityTypeCode" class="select2 form-select" required>
                                <option value="">-- Select --</option>
                             </select></div>`;
    const ApplTypeCategory = `<div class="col-md-6 mb-3"><label class="form-label" for="ApplicationTypeCatCode">Project Type</label><span class="text-danger">*</span>
                            <select id="ApplicationTypeCatCode" name="ApplicationTypeCatCode" class="select2 form-select" required>
                                <option value="">-- Select --</option>
                            </select></div>`;
    const WhetherIndustryIsMSME = `<div class="col-lg-6 mb-3">
        <label for="WhetherIndustryIsMSME" class="form-label">Whether industry is MSME <span class="text-danger">*</span></label>
        <select class="form-select" name="WhetherIndustryIsMSME" id="WhetherIndustryIsMSME" aria-label="Whether industry is MSME" required>
            <option value="">--Select--</option>
            <option value="Y">YES</option>
            <option value="N">NO</option>
        </select>
    </div>`;
    //const QuantumData = `<div class="col-lg-6 mb-3">
    //    <label for="Quantum" class="form-label">Quantum <span class="text-danger">*</span></label>
    //    <select class="form-select" name="QuantumCode" id="QuantumCode" aria-label="Quantum">
    //        <option value="">--Select--</option>          
    //    </select>
    //</div>`;
    const WhetherTheProjectFallsInWetlandArea = `<div class="col-lg-6 mb-3">
        <label for="isWetLandArea" class="form-label"> PROJECTS FALL BEYOND 500M FROM THE PERIPHERY OF WETLAND AREAS <span class="text-danger">*</span></label>
        <select class="form-select" name="isWetLandArea" id="isWetLandArea" aria-label=" Whether the project falls in Wetland Area" required>
            <option value="">--Select--</option>
            <option value="Y">YES</option>
            <option value="N">NO</option>
        </select>
    </div>`;
    const MSMEType = `<div class="col-md-6 mb-3"><label class="form-label" for="MSMETypeCode">MSME Type</label><span class="text-danger">*</span>
                            <select id="MSMETypeCode" name="MSMETypeCode" class="form-select select2">
                                <option value="0">-- Select --</option>
                            </select></div>`;
    const GroundWaterUtilization = `<div class="col-md-6 mb-3"><label class="form-label" for="GWUtilizationPurposeCode">Proposed / Existing</label><span class="text-danger">*</span>
                            <select id="GWUtilizationPurposeCode" name="GWUtilizationPurposeCode" class="select2 form-select" required>
                                <option value="0">-- Select --</option>
                            </select></div>`;
    const OldNOC = `<div class="col-lg-6 mb-3">
        <label class="form-label" for="OldNOC">Old NOC No.<span class="text-danger">*</span></label>
        <input type="text" class="form-control" name="OldNOC" id="OldNOC" placeholder="Enter Old NOC No." >
    </div>`;
    const OldNOCAttatchment = `  <div class="col-lg-6">
        <div class="table-responshive">
            <table class="table">
                <tbody>
                    <tr id="OldNOCAttatchmentTr">
                        <td><label for="OldNOCAttatchment" class="form-label">Old NOC Attatchment <span class="text-danger">*</span></label></td>
                        <td>
                            <input class="form-control" type="file" id="OldNOCAttatchment" name="OldNOCAttatchment" >
                            <input type="hidden" id="oldPathOldNOCAttatchment" name="oldPathOldNOCAttatchment">
                            <div class="text-end">
                               <button type="button" id="btnUploadOldNOCAttatchment" onclick="btnUploadAffidavitFunBasicDetails('btnUploadOldNOCAttatchment',0)" class="d-none btn btn-success btn-sm"><i class="bx bx-upload"></i></button>
                            </div>
                            <p id="RequiredfileOldNOCAttatchment"></p>
                        </td>
                        <td class="tdOldNOCAttatchment d-none">
                            <div class="divImgas" id="ImageSourceOldNOCAttatchment">
                    
                            </div>
                        </td>
                    </tr>
                </tbody>
            </table>
        </div>
    </div>`;
    const WheatherNOCObtainedForExistingUsageOfGroundwater = `<div class="col-lg-6 mb-3">
        <label for="isExistingNOC" class="form-label"> Wheather NOC Obtained for Existing Usage of GW <span class="text-danger">*</span></label>
        <select class="form-select" name="isExistingNOC" id="isExistingNOC" aria-label=" Whether NOC Obtained for Existing Usage of Groundwater" required>
            <option value="0">--Select--</option>
            <option value="Y">YES</option>
            <option value="N">NO</option>
        </select>
    </div>`;
    let cdate = '';
    //let cdate = new Date().toJSON().slice(0, 10);
    const DateOfCommencementExistingNOC = `<div class="col-lg-6 mb-3">
        <label for="DateOfCommencementExistingNOC" class="form-label">Date of Commencement</label><span class="text-danger">*</span>
        <div class="col-md-12">

            <input class="form-control" type="date" name="DateOfCommencementExistingNOC" value="${cdate}" id="DateOfCommencementExistingNOC">

        </div>
    </div>`;
    //#endregion

    //#region location details fields 

    const Address = `<div class="col-lg-6 mb-3">
    <label class="form-label" for="Address">Address  <span class="text-danger">*</span></label>
    <input type="text" class="form-control" name="Address" id="Address" placeholder="Address" maxlength="200" required/>
</div>`;
    const GreenBeltArea = `<div class="col-lg-6 mb-3">
    <label class="form-label" for="GreenBeltArea">Green Belt Area (sq meter)  <span class="text-danger">*</span></label>
    <input type="number" class="form-control" name="GreenBeltArea" id="GreenBeltArea" placeholder="Green Belt Area" value="0" required />
</div>`;

    const stateField = `<div class="col-md-6 mb-3"><label class="form-label" for="StateCode">State</label><span class="text-danger">*</span>
                            <select id="StateCode" name="StateCode" class="select2 form-select" required>
                                <option value="">-- Select state --</option>
                            </select></div>`;
    const districtField = `<div class="col-md-6 mb-3"><label for="DistrictCode" class="form-label">District</label><span class="text-danger">*</span>
                            <select id="DistrictCode" name="DistrictCode" class="select2 form-select" required>
                                <option value="">-- Select District --</option>
                            </select></div>`;
    const SubDistrict = `<div class="col-lg-6 mb-3">
        <label for="SubDistrict" class="form-label">Assessment Unit (Block/Tehsil) <span class="text-danger">*</span></label>
        <select class="form-select" name="SubDistrict" id="SubDistrict" aria-label="SubDistrict" required>
            <option value="">--Select--</option>
        </select>
    </div>`;

    const Latitude = `<div class="col-lg-6 mb-3">
    <label class="form-label" for="Latitude">Latitude <span class="text-danger"></span></label>
    <input type="text" class="form-control" name="Latitude" value="0.0" id="Latitude" placeholder="Latitude" onkeydown="ValidateIntegerValue(event);"  required/>
</div>`;
    const Longitude = `<div class="col-lg-6 mb-3">
        <label class="form-label" for="Longitude">Longitude <span class="text-danger"></span></label>
        <input type="text" class="form-control" name="Longitude" value="0.0" id="Longitude" placeholder="Longitude" onkeydown="ValidateIntegerValue(event);" required/>
    </div>`;
    const Pincode = `<div class="col-lg-6 mb-3">
        <label class="form-label" for="pincode">Pincode <span class="text-danger">*</span></label>
        <input type="text" class="form-control" onkeydown="ValidateIntegerValue(event);" id="Pincode" name="Pincode" placeholder="Enter Pin Code" maxlength="6" required />
         
    </div>`;
    const drinkingDomesticUse = `<div class="col-lg-6 mb-3 px-0">
       <div class="form-check mt-3">
                            <input class="form-check-input" type="checkbox" value="0" id="drinkingDomesticUse" name="drinkingDomesticUse">
                            <label class="form-check-label text-dark" for="drinkingDomesticUse"> Drinking Domestic Use </label>
                          </div>
 <div class="form-check mt-0">
                            <input class="form-check-input" type="checkbox" value="0" id="ConstructionUse" name="ConstructionUse">
                            <label class="form-check-label text-dark" for="ConstructionUse"> Construction Use </label>
                          </div>
  <div class="form-check mt-0">
                            <input class="form-check-input" type="checkbox" value="0" id="CommercialUse" name="CommercialUse">
                            <label class="form-check-label text-dark" for="CommercialUse"> Commercial Use </label>
                          </div>
 <div class="form-check mt-0">
                            <input class="form-check-input" type="checkbox" value="0" id="DewateringUse" name="DewateringUse">
                            <label class="form-check-label text-dark" for="DewateringUse"> Dewatering Use </label>
                          </div>
                          <div class="form-check mt-0">
                          <p class="mb-0" id="checkboxMsg"> </p>
                          </div>
         
    </div>`;

    //#endregion location details fields


    let ppdata = [];
    for (const key in ppDataArray) {

        if (ppDataArray.hasOwnProperty(key)) {
            const value = ppDataArray[key];
            if (value === 1) {
                //  marr = [...key]
                ppdata.push(`${key}`);
            }
        }
    }

    //if (ppdata[0] !== 'DropCompnayName') {
    //    $("#appBasicDetailsFields").append(locationDetails);
    //}

    for (const item of ppdata) {

        if (item === 'DropCompnayName') {
            $("#appBasicDetailsFields").append(DropCompnayName);
        }
        //if (item === 'QuantumData') {
        //    $("#appBasicDetailsFields").append(QuantumData);
        //}

        if (item === 'EC') {
            $("#appBasicDetailsFields").append(EC);

        }
        //if (item === 'appPurposeName') {
        //    $("#appBasicDetailsFields").append(appPurposeName);
        //}
        if (item === 'appSubTypeName') {
            $("#appBasicDetailsFields").append(appSubTypeName);
        }

        if (item === 'AppTypeName') {
            $("#appBasicDetailsFields").append(AppTypeName);
        }

        if (item === 'WaterQualityType') {
            $("#appBasicDetailsFields").append(WaterQualityType);
        }
        if (item === 'ApplTypeCategory') {
            $("#appBasicDetailsFields").append(ApplTypeCategory);
        }
        if (item === 'WhetherIndustryIsMSME') {
            $("#appBasicDetailsFields").append(WhetherIndustryIsMSME);
        }
        if (item === 'WhetherTheProjectFallsInWetlandArea') {
            $("#appBasicDetailsFields").append(WhetherTheProjectFallsInWetlandArea);
        }
        if (item == 'ProjectName') {
            $("#appBasicDetailsFields").append(ProjectName)
        }
        if (item === 'MSMEType') {
            $("#appBasicDetailsFields").append(MSMEType);
            // $("#appBasicDetailsFields").append(locationDetails);
        }
        if (item === 'drinkingDomesticUse') {
            $("#appBasicDetailsFields").append(drinkingDomesticUse);
            $("#appBasicDetailsFields").append(locationDetails);
        }
        //if (item === 'ConstructionUse') {
        //    $("#appBasicDetailsFields").append(ConstructionUse);
        //}
        //if (item === 'CommercialUse') {
        //    $("#appBasicDetailsFields").append(CommercialUse);
        //}
        //if (item === 'DewateringUse') {
        //    $("#appBasicDetailsFields").append(DewateringUse);
        //}
        if (item === 'GroundWaterUtilization') {
            $("#appBasicDetailsFields").append(GroundWaterUtilization);
        }
        if (item === 'WheatherNOCObtainedForExistingUsageOfGroundwater') {
            $("#appBasicDetailsFields").append(WheatherNOCObtainedForExistingUsageOfGroundwater);
        }
        //  let oldHtml = $("#appBasicDetailsFields").html();
        if (item === 'OldNOC') {
            $("#appBasicDetailsFields").append(OldNOC);
        }
        if (item === 'OldNOCAttatchment') {
            $("#appBasicDetailsFields").append(OldNOCAttatchment);
        }



        //function setCurrentDate() {
        //    let now = new Date();
        //    let day = ("0" + now.getDate()).slice(-2);
        //    let month = ("0" + (now.getMonth() + 1)).slice(-2);
        //    let today = now.getFullYear() + "-" + (month) + "-" + (day);
        //    $('#DateOfCommencementExistingNOC').val(today);
        //}

        if (item === 'DateOfCommencementExistingNOC') {
            $("#appBasicDetailsFields").append(DateOfCommencementExistingNOC);
            //setCurrentDate();
        }
        //Location Details Toggle Fields

        if (item === 'GreenBeltArea') {
            $("#appBasicDetailsFields").append(GreenBeltArea);
        }

        if (item === 'Address') {
            $("#appBasicDetailsFields").append(Address);
        }
        if (item === 'stateField') {
            $("#appBasicDetailsFields").append(stateField);
        }
        if (item === 'districtField') {
            $("#appBasicDetailsFields").append(districtField);
        }
        if (item === 'SubDistrict') {
            $("#appBasicDetailsFields").append(SubDistrict);
        }

        if (item === 'Latitude') {
            $("#appBasicDetailsFields").append(Latitude);
        }
        if (item === 'Longitude') {
            $("#appBasicDetailsFields").append(Longitude);
        }
        if (item === 'Pincode') {
            $("#appBasicDetailsFields").append(Pincode);
        }

    }



    //code here


    //  alert("i am here");
    $("div#appBasicDetailsFields select").change(function () {
        $(this).css("border-color", "#d9dee3");
    });
    $('#WhetherIndustryIsMSME').on('change', function (e) {

        var optionSelected = $("option:selected", this);
        var valueSelected = this.value;
        if (valueSelected === "N" || valueSelected === "") {
            $("#MSMETypeCode").attr('disabled', "true").addClass("bggray");
            $("#MSMETypeCode").val(0);

        }
        else {
            $("#MSMETypeCode").removeAttr('disabled').removeClass("bggray");
            $("#MSMETypeCode").attr('required', 'yes');

        }


    });


});
jQuery(document).ready(function ($) {
    StateFun();
    CompanyNameFun();
    //appPurposeNameFun();
    appSubTypeNameFun();
    AppliationTypeCategoryFun();
    appTypeNameFun();
    WaterQualityTypeFun();
    MSMETypeFun();
    GroundWaterUtilizationFun();
    // GetAllQuantumListFun();

    $("#StateCode").change(function () {
        let Query = "GWRE";
        $('#DistrictCode').empty()
            .append('<option  value="">-- Select District --</option>')
        $('#SubDistrict').empty()
            .append('<option  value="">-- Select Sub District --</option>')
        let stateCode = $("#StateCode").val();
        $.ajax({
            url: '../Common/GetAllDistrict',
            type: 'POST',
            dataType: 'json',
            data: { stateCode: stateCode, Query: Query },
            success: function (response) {
                var data = response;
                if (data != null) {
                    $.each(data, function (i, district) {
                        $('#DistrictCode').append('<option value="' + district.districtCode + '">' + district.districtName + '</option>');
                    });
                }
            },
            error: function () {
                alert('Error!');
            }
        });
    });

    $("#ApplicationTypeCode").change(function () {

        let ApplicationTypeCode = $("#ApplicationTypeCode").val();

        if (ApplicationTypeCode != 0) {

            AppliationTypeCategoryFun(ApplicationTypeCode);
            appSubTypeNameFun(ApplicationTypeCode);

        }
    });

    $("#DistrictCode").change(function () {
        $('#SubDistrict').empty()
            .append('<option  value="">-- Select Sub District --</option>')
        let stateCode = $("#StateCode").val();
        let districtCode = $("#DistrictCode").val();
        $.ajax({
            url: '../Common/GetAllSubDistrictBlocks',
            type: 'POST',
            dataType: 'json',
            data: { stateCode: stateCode, districtCode: districtCode },
            success: function (response) {
                var data = response;
                if (data != null) {
                    $.each(data, function (i, district) {
                        $('#SubDistrict').append('<option value="' + district.blockCode + '">' + district.blockName + '</option>');
                    });
                }
            },
            error: function () {
                alert('Error!');
            }
        });
    });

    function AppliationTypeCategoryFun(applicationTypeCode) {
        $.ajax({
            url: '../../Common/GetAllApplicationTypeCategories',
            dataType: "json",
            type: "POST",
            data: { AppTypeCode: applicationTypeCode },
            // contentType: "application/json; charset=utf-8",
            //async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);
                $("#ApplicationTypeCatCode").empty();
                $("#ApplicationTypeCatCode").append($("<option></option>").val("0").html('- - Select - -'));
                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#ApplicationTypeCatCode').append('<option value="' + state.appTypeCatCode + '">' + state.appTypeCatDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    function StateFun() {
        let Query = "GWRE";
        $.ajax({
            url: '../../Common/GetAllState',
            dataType: "json",
            data: { Query: Query },
            type: "POST",
            
            success: function (response) {
                var result = response
                //  alert(response);
                //  console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#StateCode').append('<option value="' + state.stateCode + '">' + state.stateName + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    function CompanyNameFun() {
        $.ajax({
            url: '../Common/GetAllCompany',
            dataType: "json",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#CompanyNameCode').append('<option value="' + state.companyID + '">' + state.companyName + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    function appSubTypeNameFun(applicationTypeCode) {
        $.ajax({
            url: '../../Common/GetAllApplicationSubType',
            dataType: "json",
            type: "POST",
            data: { AppTypeCode: applicationTypeCode },
            // contentType: "application/json; charset=utf-8",
            //async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);
                $("#AppSubTypeCode").empty();
                $("#AppSubTypeCode").append($("<option></option>").val("0").html('- - Select - -'));
                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#AppSubTypeCode').append('<option value="' + state.appSubTypeCode + '">' + state.appSubTypeName + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    function appPurposeNameFun() {
        $.ajax({
            url: '../../Common/GetAllAppPurposeName',
            dataType: "json",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#ApplicationPurposeCode').append('<option value="' + state.appPurposeCode + '">' + state.appPurposeDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }
    function appTypeNameFun() {
        $.ajax({
            url: '../../Common/GetAllAppTypeName',
            dataType: "json",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#ApplicationTypeCode').append('<option value="' + state.appTypeCode + '">' + state.appTypeDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    function WaterQualityTypeFun() {
        $.ajax({
            url: '../../Common/GetAllWaterQuality',
            dataType: "json",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#WaterQualityTypeCode').append('<option value="' + state.waterQualityCode + '">' + state.waterQualityDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    function MSMETypeFun() {
        $.ajax({
            url: '../../Common/GetAllMSMEType',
            dataType: "json",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //  console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#MSMETypeCode').append('<option value="' + state.msmeTypeCode + '">' + state.msmeTypeDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }
    function GroundWaterUtilizationFun() {
        $.ajax({
            url: '../../Common/GetAllGroundWaterUtilization',
            dataType: "json",
            type: "POST",
            contentType: "application/json; charset=utf-8",
            async: true,
            success: function (response) {
                let result = response
                //  alert(response);
                //console.table(result);

                if (result != null) {
                    $.each(result, function (i, state) {
                        $('#GWUtilizationPurposeCode').append('<option value="' + state.weatherGWUtilizationCode + '">' + state.weatherGWUtilizationDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

    //function GetAllQuantumListFun() {
    //    $.ajax({
    //        url: '../../Common/GetAllQuantum',
    //        dataType: "json",
    //        type: "POST",
    //        contentType: "application/json; charset=utf-8",
    //        async: true,
    //        success: function (response) {
    //            let result = response
    //            if (result != null) {
    //                $.each(result, function (i, state) {
    //                    $('#QuantumCode').append('<option value="' + state.quantumCode + '">' + state.quantumName + '</option>');
    //                });
    //            }
    //        },
    //        error: function (errormessage) {
    //            result = errormessage;
    //        }
    //    });
    //}



});

