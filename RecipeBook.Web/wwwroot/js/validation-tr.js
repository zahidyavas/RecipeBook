// Tarayıcıdaki doğrulamanın hazır İngilizce mesajlarının Türkçesi.
// Kendi yazdığımız mesajlar (RecipeFormViewModel içindekiler) buradan etkilenmez.
$.extend($.validator.messages, {
    required: "Bu alan zorunludur.",
    number: "Bu alana sayı yazınız.",
    step: "Bu alana tam sayı yazınız.",
    maxlength: $.validator.format("En fazla {0} karakter yazabilirsiniz.")
});
