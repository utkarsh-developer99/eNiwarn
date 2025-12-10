
jQuery(document).ready(function ($) {

    //company Profile fields
    const arr = {
        companyName: 1,
        companyPhoneNo: 1,
        companyGSTNo: 1,
        companyPANNo: 1,
        companyEmail: 1,
        postalAddress: 1,
        state: 1,
        district: 1,
        pinCode: 1
    }



    //#region Company Details Used Input Filed
    const companyName = `<div class="mb-3 col-md-6">
                            <label for="FirstName" class="form-label">Company Name</label><span class="text-danger">*</span>
                            <input class="form-control" type="text" id="CompanyName" name="CompanyName"  placeholder="Enter Project Name " autofocus required />
                        </div>`;
    const companyPhoneNo = `<div class="mb-3 col-md-6">
                                <label class="form-label" for="phoneNumber">Company Phone Number</label><span class="text-danger">*</span>
                                <div class="input-group input-group-merge">
                                    <span class="input-group-text">IND (+91)</span>
                                    <input type="text" id="CompanyMobileNo" name="CompanyMobileNo" maxlength="10" onkeydown="ValidateIntegerValue(event);" minlength="10" pattern="[1-9]{1}[0-9]{9}" class="form-control" placeholder="Enter Company Phone Number" required />
                                    <p hide-id="CompanyMobileNo"></p>
                                </div>
                            </div>`;
    const companyGSTNo = `<div class="mb-3 col-md-6">
                                <label for="CompanyGSTNo" class="form-label">Company GST No</label>
                                <input class="form-control" type="text" minlength="15" oninput="convertToUppercase(event)" maxlength="15" id="CompanyGSTNo" name="CompanyGSTNo" autofocus  />
                                <p hide-id="CompanyGSTNo"></p>
                            </div>`;
    const companyPANNo = `<div class="mb-3 col-md-6">
                                <label for="CompanyPANCardNo" class="form-label">Company PAN Card No</label><span class="text-danger">*</span>
                                <input class="form-control" type="text" maxlength="10" oninput="convertToUppercase(event)" name="CompanyPANCardNo" id="CompanyPANCardNo" placeholder="Enter Company PAN Number" required />
                                <p hide-id="CompanyPANCardNo" ></p>
                            </div>`;
    const companyEmail = `<div class="mb-3 col-md-6">
                            <label for="Email" class="form-label">E-mail</label><span class="text-danger">*</span>
                            <input class="form-control" type="email" id="CompanyEmail" name="CompanyEmail" placeholder="Enter Company Email Address" required />
                        </div>`;
    const postalAddress = `<div class="mb-3 col-md-6">
                            <label for="AddressLine1" class="form-label">Postal Address</label><span class="text-danger">*</span>
                            <input type="text" class="form-control" id="PostalAddress" name="PostalAddress" placeholder="Enter Postal Address" required />
                        </div>`;
    const state = `<div class="col-md-6 mb-3"><label class="form-label" for="StateCode">State</label><span class="text-danger">*</span>
                            <select id="StateCode" name="StateCode" class="select2 form-select" required>
                                <option value="">-- Select state --</option>
                            </select></div>`;
    const district = `<div class="col-md-6 mb-3"><label for="DistrictCode" class="form-label">District</label><span class="text-danger">*</span>
                            <select id="DistrictCode" name="DistrictCode" class="select2 form-select" required>
                                <option value="">-- Select District --</option>
                            </select></div>`;
    const pinCode = `<div class="mb-3 col-md-6">
                            <label for="PinCode" class="form-label">Pin Code</label>
                            <input type="text" class="form-control" onkeydown="ValidateIntegerValue(event);" id="PinCode" name="PinCode" placeholder="Enter Pin Code" maxlength="6" required />
                        </div>`;
    //#endregion

  

    let marr = [];
    for (const key in arr) {
        if (arr.hasOwnProperty(key)) {
            const value = arr[key];
            if (value === 1) {
                //  marr = [...key]
                marr.push(`${key}`);
            }
        }
    }
    for (const item of marr) {
        if (item === 'companyName') {
            $("#InputFieldsData").append(companyName);
        }
        if (item === 'companyPhoneNo') {
            $("#InputFieldsData").append(companyPhoneNo);
        }
        if (item === 'companyGSTNo') {
            $("#InputFieldsData").append(companyGSTNo);
        }
        if (item === 'companyPANNo') {
            $("#InputFieldsData").append(companyPANNo);
        }
        if (item === 'companyEmail') {
            $("#InputFieldsData").append(companyEmail);
        }
        if (item === 'postalAddress') {
            $("#InputFieldsData").append(postalAddress);
        }
        if (item === 'state') {
            $("#InputFieldsData").append(state);
        }
        if (item === 'district') {
            $("#InputFieldsData").append(district);
        }
        if (item === 'pinCode') {
            $("#InputFieldsData").append(pinCode);
        }

    }

   
  
    //code here



    State();


    $("#StateCode").change(function () {
        $('#DistrictCode').empty()
            .append('<option  value="">-- Select District --</option>')
        $('#SubDistrict').empty()
            .append('<option  value="">-- Select Sub District --</option>')
        let stateCode = $("#StateCode").val();
        let Query = "All";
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
});

