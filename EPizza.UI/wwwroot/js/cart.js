
let baseUrl = $("#baseUrl").val();


function AddToCart(ItemId, UnitPrice, Quantity) {
    $.ajax({
        type: "GET",
        url: baseUrl+"Cart/AddToCart/" + ItemId + "/" + UnitPrice + "/" + Quantity,
        success: function (response) {
            $("#cartCounter").text(response.count.result);
        },
        error: function (event) {
            alert("Something went wrong while adding items into cart. Please try again")
        }
    })
}


function updateQuantity(id, currentQuantity, updatedQuantity) {

}

function deleteItem(id) {
    if (id > 0) {
        if (confirm("This will delete this item from Cart. Shall we proceed ?")) {
            $.ajax({
                type: "DELETE",
                url: baseUrl+"/Cart/DeleteItem/" + id,
                success: function (response) {
                    alert("Item Deleleted");
                    location.reload();
                }
            })
        }
    }
}



$(document).ready(function () {
    $.ajax({
        type: "GET",
        url: baseUrl+"Cart/GetCartCount",
        success: function (response) {
            $("#cartCounter").text(response.count.result);
        },
        error: function (event) {
            alert("Something went wrong while adding items into cart. Please try again")
        }

    })
})