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

document.getElementById("login-form").addEventListener("submit", login);
async function login(event) {
    event.preventDefault(); 
    var email = document.getElementById("email").value;
    var password = document.getElementById("password").value;
    var rememberMe = document.getElementById("rememberMe").checked;

    const response = await fetch('https://localhost:7129/api/mta/Login', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ 
            Email: email, 
            Password: password,
            Remember: rememberMe
            //Remember: document.getElementById("remember").checked 
            })
    }); 
    const data = await response.json();
     if (response.ok) {
        localStorage.setItem("token", data.token);
        alert("Login feito!");
        window.location.href = "../Register/index.html";
    } else {
        alert(data.mensagem);
    }
}   

document.addEventListener("DOMContentLoaded", () => {
    console.log("AUTOLOGIN DISPAROU");
    autoLogin();
});
async function autoLogin() {
    const token = localStorage.getItem("token");
    if (token) {
        const response = await fetch('https://localhost:7129/api/mta/AutoLogin', {
            method: 'POST',
            headers: {
                'Authorization': `Bearer ${token}`
            }
        });
        const data = await response.json();
        if (response.ok) {
            alert("Auto-login successful! Redirecting...");
            window.location.href = "https://www.youtube.com/watch?v=ZaI2IlHwmgQ&list=RDZaI2IlHwmgQ&start_radio=1&t=12s";
        } else {
            alert("Auto-login failed. Please log in manually.");
            localStorage.removeItem("token");
        }
    }

}

console.log("TOKEN:", token);