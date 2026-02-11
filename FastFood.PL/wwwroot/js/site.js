document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.add-to-cart-form').forEach(form => {
        form.addEventListener('submit', function (e) {
            e.preventDefault(); 

            const formData = new FormData(this);

            fetch(this.action, {
                method: 'POST',
                body: formData
            })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        const toast = document.createElement('div');
                        toast.textContent = data.message;
                        toast.style.cssText = `
                        position: fixed;
                        bottom: 20px;
                        right: 20px;
                        background-color: #28a745;
                        color: white;
                        padding: 10px 20px;
                        border-radius: 5px;
                        z-index: 9999;
                    `;
                        document.body.appendChild(toast);

                        setTimeout(() => toast.remove(), 2000);
                    } else {
                        alert("Failed: " + data.message);
                    }
                })
                .catch(err => console.log(err));
        });
    });
});
