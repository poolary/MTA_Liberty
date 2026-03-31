function show(){
    var inputPassword = document.getElementById("password");
    var btnShow = document.getElementById("togglePassword");

    if(inputPassword.type === "password"){
        inputPassword.setAttribute("type", "text");
        btnShow.setAttribute("src", "../Images/eye-slash-fill.svg");
    }else{
        inputPassword.setAttribute("type", "password");
        btnShow.setAttribute("src", "../Images/eye-fill.svg");
    }
}

document.getElementById("register-form").addEventListener("submit", register);
async function register(event) {
    event.preventDefault(); 
    var name = document.getElementById("name").value;
    var email = document.getElementById("email").value;
    var password = document.getElementById("password").value;   

    const response = await fetch('https://127.0.0.1:7129/api/Mta/Register', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ 
            Name: name, 
            Email: email, 
            Password: password })
    });

    if (response.ok) {
        alert("Registration successful!");
        window.location.href = 'http://127.0.0.1:5500/LoginPart/index.html';
    } else {
        const error = await response.json();
        alert(error.message);
    }
}