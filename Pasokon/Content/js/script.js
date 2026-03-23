// some scripts

// jquery ready start
$(document).ready(function() {
	// jQuery code

  // var html_download = '<a href="http://bootstrap-ecommerce.com/templates.html" class="btn btn-dark rounded-pill" style="font-size:13px; z-index:100; position: fixed; bottom:10px; right:10px;">Download theme</a>';
  //  $('body').prepend(html_download);
    

	//////////////////////// Prevent closing from click inside dropdown
    $(document).on('click', '.dropdown-menu', function (e) {
      e.stopPropagation();
    });


    

	//////////////////////// Bootstrap tooltip
	if($('[data-toggle="tooltip"]').length>0) {  // check if element exists
		$('[data-toggle="tooltip"]').tooltip()
	} // end if


    

    
}); 

$(document).on('click', '#button-plus', function (e) {
    e.preventDefault();
    // Tìm ô input nằm cùng hàng với nút vừa bấm
    var $input = $(this).closest('.input-spinner').find('.input-qty');
    var currentVal = parseInt($input.val());
    var max = parseInt($input.attr('max')) || 10;

    if (!isNaN(currentVal) && currentVal < max) {
        $input.val(currentVal + 1);
    }
});

// jquery end
