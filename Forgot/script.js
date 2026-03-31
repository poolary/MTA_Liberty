let userEmail = "";

document.addEventListener("DOMContentLoaded", () => {
  const inputs = document.querySelectorAll('.code-inputs input');

  function focusInput(el) {
    el.focus();
    el.select();
  }
  inputs.forEach((input, index) => {
    input.addEventListener('focus', () => {
      input.select();
    });
    input.addEventListener('input', () => {
      if (input.value.length === 1 && index < inputs.length - 1) {
        focusInput(inputs[index + 1]);
      }
    });
    input.addEventListener('keydown', (event) => {
      if (event.key === 'Backspace' && input.value === '') {
        if (index > 0) {
          focusInput(inputs[index - 1]);
        }
      }
      else if (event.key === 'ArrowLeft') {
        if (index > 0) {
          focusInput(inputs[index - 1]);
        }
      }
      else if (event.key === 'ArrowRight') {
        if (index < inputs.length - 1) {
          focusInput(inputs[index + 1]);
        }
      }
    });
  });
});

document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("send-form").addEventListener("submit", sendCode);
});
async function sendCode(event) {
    event.preventDefault();
    var email = document.getElementById("email").value;
    userEmail = email; 
    const response = await fetch('https://localhost:7129/api/Mta/SendEmail', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ 
            Email: email, 
            })
    }); 


    let data = null;
    try{
        data = await response.json();
    }catch(error){
        console.error("Error parsing JSON:", error);
    }
    if(response.ok) {
        alert("Verified Code! Redirecting to password reset page...");
         document.getElementById("send-code-step").style.display = "none";
    document.getElementById("code-step").style.display = "block";
    } else {
        alert(data.message || "Error verifying code. Please try again.");
    }};



    document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("code-form").addEventListener("submit", verifyCode);
});
async function verifyCode(event) {
    event.preventDefault();
    var code = Array.from(document.querySelectorAll('.code-inputs input')).map(input => input.value).join('');
    

    const response = await fetch('https://localhost:7129/api/Mta/VerifyCode', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify({ 
              Code: code,
              Email: userEmail
         })
    });

 let data = null;
    try{
        data = await response.json();
    }catch(error){
        console.error("Error parsing JSON:", error);
    }
    if(response.ok) {
        localStorage.setItem("token", data.token);
        alert("Verified Code! Redirecting to password reset page...");
          document.getElementById("code-step").style.display = "none";
          document.getElementById("newpass-step").style.display = "block";
    } else {
        alert(data.message || "Error verifying code. Please try again.");
    }};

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


document.addEventListener("DOMContentLoaded", () => {
    document.getElementById("newpass-form").addEventListener("submit", login);
});
async function login(event) {
    event.preventDefault(); 
    var newpassword = document.getElementById("pass").value;
    var password = document.getElementById("password").value;

    const token = localStorage.getItem("token");
    const response = await fetch('https://localhost:7129/api/mta/UpdateSenha', {
        method: 'PATCH',
        headers: {
            'Content-Type': 'application/json',
            'Authorization': `Bearer ${token}`
        },
        body: JSON.stringify({
            NewPassword: newpassword,
            ConfirmPassword: password
            })
    }); 
    const data = await response.json();
      if (response.ok) {
        localStorage.removeItem("token", data.token);
        alert("Password updated successfully! Redirecting to login page...");
        window.location.href = "../LoginPart/index.html";
    } else {
        alert(data.message || "Error updating password. Please try again.");
    }
}