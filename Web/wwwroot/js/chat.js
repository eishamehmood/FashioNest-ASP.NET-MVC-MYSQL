
"use strict";

var connection = new signalR.HubConnectionBuilder().withUrl("/ChatHub").build();//in connection string this is the chathub that is mapped in the program.cs
//this is creating a link to the chthum so when the page is load we instantly connect as client 

//Disable the send button until connection is established.
document.getElementById("sendButton").disabled = true;

//connection.on("ReceiveMessage", function () {//this function is called in the member function SendMessage in the ChatHub class

//    //here we tell the client side UI how to respond
//    var li = document.createElement("li");
//    document.getElementById("messagesList").appendChild(li);
//    // We can assign user-supplied strings to an element's textContent because it
//    // is not interpreted as markup. If you're assigning in any other way, you 
//    // should be aware of possible script injection concerns.
//    //li.textContent = `${user} says ${message}`;
//});
connection.on("ReceiveMessage", function () {
    // Create the modal for the sale notification
    var modalDiv = document.createElement("div");
    modalDiv.classList.add("modal", "fade");
    modalDiv.setAttribute("id", "saleModal");
    modalDiv.setAttribute("tabindex", "-1");
    modalDiv.setAttribute("role", "dialog");
    modalDiv.setAttribute("aria-labelledby", "saleModalLabel");
    modalDiv.setAttribute("aria-hidden", "true");

    // Modal content
    modalDiv.innerHTML = `
        <div class="modal-dialog" role="document">
            <div class="modal-content">
                <div class="modal-header">
                    <h5 class="modal-title" id="saleModalLabel">End of Sale!</h5>
                    <button type="button" class="btn-close" data-bs-dismiss="modal" aria-label="Close"></button>
                </div>
                <div class="modal-body">
                    <p>30% OFF on all products. Don't miss out!</p>
                </div>
                <div class="modal-footer">
                    <button type="button" class="btn btn-secondary" data-bs-dismiss="modal">Close</button>
                </div>
            </div>
        </div>
    `;

    // Append the modal to the body so it's accessible on any page
    document.body.appendChild(modalDiv);

    // Show the modal programmatically
    var saleModal = new bootstrap.Modal(document.getElementById('saleModal'));
    saleModal.show();

    // Optional: Automatically hide the modal after a certain time
    setTimeout(function () {
        saleModal.hide();
        modalDiv.remove(); // Remove the modal after hiding it
    }, 5000);  // Adjust the time to hide (5000ms = 5 seconds)
});


//this is actually the code to establish the connection
connection.start().then(function () {
    document.getElementById("sendButton").disabled = false;
}).catch(function (err) {
    return console.error(err.toString());
});


//this code is used to wireup the sendbutton so when the button is clicked this SendMessage Function is called present in the class
document.getElementById("sendButton").addEventListener("click", function (event) {
    //var user = document.getElementById("userInput").value;
    //var message = document.getElementById("messageInput").value;

    //Invoke message will ask which method to invoked in ChatHub class
    connection.invoke("SendMessage").catch(function (err) {//SendMessage is invoked  which then call the ReceiveMessage in the function body in ChatHub class
        return console.error(err.toString());
    });
    event.preventDefault();
});
