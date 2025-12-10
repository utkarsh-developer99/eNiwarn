$('#Id_FormPost_CR').on('submit', function (e) {
	e.preventDefault(); // Prevent default form submission
	var Reason = $("#ReasonForCancel").val();
	if (Reason == "" || Reason == null) {
		swal('Error!', 'Please enter reason for cancel.', 'error');
		return false;
	}

	let Msg1 = "Are you sure you want to Cancel Meeting?";
	swal({
		text: Msg1,
		imageUrl: '../../images/question.png', // Replace with your own image URL
		imageWidth: 100,
		imageHeight: 100,
		showCancelButton: true,
		confirmButtonColor: '#DD6B55',
		confirmButtonText: 'Ok',
		cancelButtonText: "Cancel"
	}).then(function (isConfirm) {
		if (isConfirm.value === true) {
			var form = $('#Id_FormPost_CR');
			if (form.valid()) {
				showLoader();
				$('#Id_FormPost_CR').off('submit').submit();
			} else {
				hideLoader();
				return false;
			}

		} else {
			hideLoader();
			return false;
		}
	}).catch(function (reason) {
		hideLoader();
		return false;
	});

});