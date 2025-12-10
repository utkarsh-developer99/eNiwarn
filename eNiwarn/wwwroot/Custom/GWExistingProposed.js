jQuery(document).ready(function ($) {
    const ppDataArray = {

        //Groundwater Abstraction Structure Existing Fields

        TypeofStructure: 1,
        YearOfConstruction: 1,
        DepthMeter: 1,
        WhetherFittedWithWaterMeter: 1,

        //Groundwater Abstraction Structure Proposed Fields

        TypeOfStructureProposed: 1,

    }

    //#region Groundwater Abstraction Structure existing Fields

    //const NumberofExistingStructures = `<div class="col-lg-6 mb-3">
    //    <label class="form-label" for="NumberofExistingStructures">Number of Existing Structures <span class="text-danger">*</span></label>
    //    <input type="text" class="form-control" id="NumberofExistingStructures" name="NumberofExistingStructures" placeholder="Number of Existing Structures" value="0">
    //</div><div class="col-lg-6"></div>`;
    ///This Code Comment By Narendra Start
    const TypeofStructure = `<div class="col-lg-6 mb-3">
        <label for="TypeofStructure" class="form-label">Type of Structure <span class="text-danger">*</span></label>
        <select class="form-select" id="TypeofStructure" name="TypeofStructure" aria-label="Company Name">
            <option  value="">--Select--</option>
        </select>
    </div>`;
    const YearOfConstruction = `<div class="col-lg-6 mb-3">
        <label class="form-label" for="YearOfConstruction">Year of Construction </label>
        <input type="text" class="form-control ValidateDecimalValue" id="YearOfConstruction" name="YearOfConstruction" placeholder="Year of Construction" />
    </div>`;
    const DepthMeter = `<div class="col-lg-6 mb-3">
        <label class="form-label" for="DepthMeter">Depth (Meter) </label>
        <input type="text" class="form-control ValidateDecimalValue" id="DepthMeter" name="DepthMeter" placeholder="Depth (Meter)" />
    </div>`;

    const WhetherFittedWithWaterMeter = `<div class="col-lg-6 mb-3">
        <label for="WhetherFittedWithWaterMeter" class="form-label">Whether Fitted with Water Meter </label>
        <select class="form-select" id="WhetherFittedWithWaterMeter" name="WhetherFittedWithWaterMeter" aria-label="Whether Fitted with Water Meter">
            <option selected="selected" value="">--Select--</option>
            <option value="Y">Yes</option>
            <option value="N">No</option>
        </select>
    </div>`;

    ///This Code Comment By Narendra End
    //#endregion Groundwater Abstraction Structure existing Fields

    //#region Groundwater Abstraction Structure Proposed Fields
    //const NumberOfProposedStructures = `<div class="col-lg-6 mb-3">
    //    <label class="form-label" for="NumberOfProposedStructures">Number of Proposed Structures <span
    //            class="text-danger">*</span></label>
    //    <input type="text" class="form-control" id="NumberOfProposedStructures" name="NumberOfProposedStructures"
    //        placeholder="Number of Proposed Structures" value="0">
    //</div>`;
    const TypeOfStructureProposed = `<div class="col-lg-6 mb-3">
        <label for="TypeOfStructureProposed" class="form-label">Type of Structure <span
                class="text-danger">*</span></label>
        <select class="form-select" id="TypeOfStructureProposed" name="TypeOfStructureProposed" aria-label="Type of Structure">
            <option value="">--Select--</option>

        </select>
    </div>`;

    //#endregion Groundwater Abstraction Structure Proposed Fields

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



    for (const item of ppdata) {



        //Groundwater Abstraction Structure Existing

        //if (item === 'NumberofExistingStructures') {
        //    $("#GroundwaterAbstractionStructureExistingFields").append(NumberofExistingStructures);
        //}
        if (item === 'TypeofStructure') {
            $("#GroundwaterAbstractionStructureExistingFields").append(TypeofStructure);
        }
        if (item === 'YearOfConstruction') {
            $("#GroundwaterAbstractionStructureExistingFields").append(YearOfConstruction);
        }
        if (item === 'DepthMeter') {
            $("#GroundwaterAbstractionStructureExistingFields").append(DepthMeter);
        }

        if (item === 'WhetherFittedWithWaterMeter') {
            $("#GroundwaterAbstractionStructureExistingFields").append(WhetherFittedWithWaterMeter);
        }

        //Groundwater Abstraction Structure Proposed Fields
        //if (item === 'NumberOfProposedStructures') {
        //    $("#GroundwaterAbstractionStructureProposedFields").append(NumberOfProposedStructures);
        //}
        if (item === 'TypeOfStructureProposed') {
            $("#GroundwaterAbstractionStructureProposedFields").append(TypeOfStructureProposed);
        }



    }

    //code here
});

jQuery(document).ready(function ($) {

    TypeofStructure();
    GetAllLiftingDevice();
    TypeOfStructureProposed();
    ModeOfLiftProposed();


    function TypeofStructure() {
        $.ajax({
            url: '../../Common/GetAllTypeofStructure',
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
                        $('#TypeofStructure').append('<option value="' + state.typeOfAbstStructCode + '">' + state.typeOfAbstStructDesc + '</option>');
                        $('#DeWaterTypeOfStructure').append('<option value="' + state.typeOfAbstStructCode + '">' + state.typeOfAbstStructDesc + '</option>');
                        $('#DeWaterTypeOfStructureProposed').append('<option value="' + state.typeOfAbstStructCode + '">' + state.typeOfAbstStructDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }
    function TypeOfStructureProposed() {
        $.ajax({
            url: '../../Common/GetAllTypeofStructure',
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
                        $('#TypeOfStructureProposed').append('<option value="' + state.typeOfAbstStructCode + '">' + state.typeOfAbstStructDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }
    function GetAllLiftingDevice() {
        $.ajax({
            url: '../../Common/GetAllLiftingDevice',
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
                        $('#ModeofLift').append('<option value="' + state.liftingDeviceCode + '">' + state.liftingDeviceDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }
    function ModeOfLiftProposed() {
        $.ajax({
            url: '../../Common/GetAllLiftingDevice',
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
                        $('#ModeOfLiftProposed').append('<option value="' + state.liftingDeviceCode + '">' + state.liftingDeviceDesc + '</option>');
                    });
                }

            },
            error: function (errormessage) {
                result = errormessage;
            }
        });
    }

});