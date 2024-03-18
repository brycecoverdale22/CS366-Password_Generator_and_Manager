// Please see documentation at https://docs.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.
$(".toggle-password").on("click", function () {
    var passwordAsterisks = $(this).parent().find('.asterisks');
    var passwordText = $(this).parent().find('.password-text');
    if (passwordText.hasClass('d-none')) {
        passwordAsterisks.addClass('d-none');
        passwordText.removeClass('d-none');
    } else {
        passwordAsterisks.removeClass('d-none');
        passwordText.addClass('d-none');
    }
})
$(".toggle-password").on("click", function () {
    var passwordInput = $(this).siblings('input.password-input-box');
    if (passwordInput.attr('type') === 'password') {
        passwordInput.attr('type', 'text');
    } else {
        passwordInput.attr('type', 'password');
    }
})
$(".toggle-sidebar").on("click", function () {
    var sidebar = $("div.sidebar");
    var button = $(".toggle-sidebar");
    var sidebarNav = $(".sidebar-nav");
    if (sidebar.is(":visible")) {
        sidebarNav.animate({ opacity: 0 }, 200, function () {
            sidebar.hide(300);
            button.css("margin-left", "0");
            button.text("Show");
        })


    } else {
        sidebar.show(300, function () {
            sidebarNav.animate({ opacity: 1 }, 20)
            button.css("margin-left", "15%");
            button.text("Hide");
        });
    }
})