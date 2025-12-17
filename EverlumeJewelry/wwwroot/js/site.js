// wwwroot/js/site.js

// Shopping Cart Class
class ShoppingCart {
    constructor() {
        this.items = [];
        this.loadFromLocalStorage();
    }

    addItem(productId, name, price, quantity = 1, imageUrl = '') {
        const existingItem = this.items.find(item => item.productId === productId);

        if (existingItem) {
            existingItem.quantity += quantity;
        } else {
            this.items.push({
                productId: productId,
                name: name,
                price: parseFloat(price),
                quantity: quantity,
                imageUrl: imageUrl,
                addedAt: new Date().toISOString()
            });
        }

        this.saveToLocalStorage();
        this.updateCartCount();

        return this.items;
    }

    removeItem(productId) {
        this.items = this.items.filter(item => item.productId !== productId);
        this.saveToLocalStorage();
        this.updateCartCount();
    }

    updateQuantity(productId, quantity) {
        const item = this.items.find(item => item.productId === productId);
        if (item) {
            item.quantity = parseInt(quantity);
            if (item.quantity <= 0) {
                this.removeItem(productId);
            } else {
                this.saveToLocalStorage();
                this.updateCartCount();
            }
        }
    }

    getTotalItems() {
        return this.items.reduce((sum, item) => sum + item.quantity, 0);
    }

    getTotalPrice() {
        return this.items.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    }

    clear() {
        this.items = [];
        this.saveToLocalStorage();
        this.updateCartCount();
    }

    updateCartCount() {
        const totalItems = this.getTotalItems();
        const cartElement = document.getElementById('cartCount');
        if (cartElement) {
            cartElement.textContent = totalItems;
            cartElement.style.display = totalItems > 0 ? 'inline-block' : 'none';
        }
    }

    saveToLocalStorage() {
        localStorage.setItem('lumiere_cart', JSON.stringify(this.items));
    }

    loadFromLocalStorage() {
        const savedCart = localStorage.getItem('lumiere_cart');
        if (savedCart) {
            try {
                this.items = JSON.parse(savedCart);
                this.updateCartCount();
            } catch (e) {
                console.error('Error loading cart from localStorage:', e);
                this.items = [];
            }
        }
    }

    getItems() {
        return this.items;
    }
}

// Initialize cart
let cart = null;

// Initialize when DOM is loaded
document.addEventListener('DOMContentLoaded', function () {
    // Initialize shopping cart
    cart = new ShoppingCart();

    // Setup add to cart buttons
    setupAddToCartButtons();

    // Setup cart link
    const cartLink = document.getElementById('cartLink');
    if (cartLink) {
        cartLink.addEventListener('click', function (e) {
            e.preventDefault();
            showCartModal();
        });
    }

    // Image lazy loading
    setupLazyLoading();

    // Smooth scrolling
    setupSmoothScrolling();
});

// Setup add to cart buttons
function setupAddToCartButtons() {
    // Handle buttons with data attributes
    document.addEventListener('click', function (e) {
        if (e.target.classList.contains('add-to-cart-btn') ||
            e.target.closest('.add-to-cart-btn')) {
            const button = e.target.classList.contains('add-to-cart-btn') ?
                e.target : e.target.closest('.add-to-cart-btn');

            const productId = button.dataset.productId;
            const productName = button.dataset.productName;
            const productPrice = button.dataset.productPrice;

            if (productId && productName && productPrice) {
                addToCart(productId, productName, productPrice);
            }
        }
    });
}

// Add to cart function
function addToCart(productId, productName, productPrice, quantity = 1) {
    if (!cart) cart = new ShoppingCart();

    cart.addItem(productId, productName, productPrice, quantity);

    // Show notification
    showNotification(`${productName} added to cart`, 'success');

    // Optional: Send to server (for registered users)
    sendToServerCart(productId, quantity);
}

// Send cart update to server
function sendToServerCart(productId, quantity) {
    // Only send if user is authenticated (check if auth token exists)
    const isAuthenticated = document.body.classList.contains('authenticated') ||
        document.cookie.includes('.AspNetCore.Identity.Application');

    if (isAuthenticated) {
        fetch('/Cart/Add', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]')?.value
            },
            body: JSON.stringify({
                productId: productId,
                quantity: quantity
            })
        }).catch(error => console.error('Error syncing cart:', error));
    }
}

// Show cart modal
function showCartModal() {
    if (!cart) cart = new ShoppingCart();
    const items = cart.getItems();
    const totalPrice = cart.getTotalPrice();

    // Create modal HTML
    const modalHTML = `
        <div class="modal fade" id="cartModal" tabindex="-1">
            <div class="modal-dialog modal-lg">
                <div class="modal-content">
                    <div class="modal-header">
                        <h5 class="modal-title">Your Shopping Cart</h5>
                        <button type="button" class="btn-close" data-bs-dismiss="modal"></button>
                    </div>
                    <div class="modal-body">
                        ${items.length === 0 ?
            '<p class="text-center py-5">Your cart is empty</p>' :
            generateCartItemsHTML(items)}
                    </div>
                    ${items.length > 0 ? `
                    <div class="modal-footer">
                        <div class="w-100">
                            <div class="d-flex justify-content-between align-items-center mb-3">
                                <h5>Total: <span class="text-gold">$${totalPrice.toFixed(2)}</span></h5>
                                <button class="btn btn-outline-danger btn-sm" onclick="clearCart()">Clear Cart</button>
                            </div>
                            <a href="/Cart" class="btn btn-primary-custom w-100">Proceed to Checkout</a>
                        </div>
                    </div>
                    ` : ''}
                </div>
            </div>
        </div>
    `;

    // Remove existing modal if any
    const existingModal = document.getElementById('cartModal');
    if (existingModal) existingModal.remove();

    // Add modal to body
    document.body.insertAdjacentHTML('beforeend', modalHTML);

    // Show modal
    const modal = new bootstrap.Modal(document.getElementById('cartModal'));
    modal.show();
}

// Generate cart items HTML
function generateCartItemsHTML(items) {
    let html = '';

    items.forEach(item => {
        html += `
            <div class="cart-item d-flex align-items-center mb-3 pb-3 border-bottom">
                <img src="${item.imageUrl || 'https://images.unsplash.com/photo-1535632066927-ab7c9ab60908?w=150'}" 
                     alt="${item.name}" 
                     style="width: 80px; height: 80px; object-fit: cover; border-radius: 5px;">
                <div class="ms-3 flex-grow-1">
                    <h6 class="mb-1">${item.name}</h6>
                    <p class="mb-1 text-muted">$${item.price.toFixed(2)} each</p>
                </div>
                <div class="d-flex align-items-center">
                    <button class="btn btn-sm btn-outline-secondary" 
                            onclick="updateCartQuantity(${item.productId}, ${item.quantity - 1})">-</button>
                    <span class="mx-2">${item.quantity}</span>
                    <button class="btn btn-sm btn-outline-secondary" 
                            onclick="updateCartQuantity(${item.productId}, ${item.quantity + 1})">+</button>
                    <span class="ms-3" style="min-width: 80px; text-align: right;">
                        $${(item.price * item.quantity).toFixed(2)}
                    </span>
                    <button class="btn btn-link text-danger ms-2" 
                            onclick="removeFromCart(${item.productId})">
                        <i class="bi bi-trash"></i>
                    </button>
                </div>
            </div>
        `;
    });

    return html;
}

// Cart functions for modal
function updateCartQuantity(productId, newQuantity) {
    if (!cart) cart = new ShoppingCart();
    cart.updateQuantity(productId, newQuantity);

    // Update modal if open
    const modal = document.getElementById('cartModal');
    if (modal && modal.classList.contains('show')) {
        showCartModal(); // Refresh modal
    }
}

function removeFromCart(productId) {
    if (!cart) cart = new ShoppingCart();
    cart.removeItem(productId);

    // Update modal if open
    const modal = document.getElementById('cartModal');
    if (modal && modal.classList.contains('show')) {
        if (cart.getTotalItems() === 0) {
            bootstrap.Modal.getInstance(modal).hide();
        } else {
            showCartModal(); // Refresh modal
        }
    }
}

function clearCart() {
    if (!cart) cart = new ShoppingCart();
    cart.clear();

    // Close modal
    const modal = document.getElementById('cartModal');
    if (modal) {
        bootstrap.Modal.getInstance(modal).hide();
    }

    showNotification('Cart cleared', 'info');
}

// Notification system
function showNotification(message, type = 'info') {
    // Remove existing notifications
    document.querySelectorAll('.custom-notification').forEach(n => n.remove());

    const notification = document.createElement('div');
    notification.className = `custom-notification alert alert-${type} alert-dismissible fade show`;
    notification.style.cssText = `
        position: fixed;
        top: 20px;
        right: 20px;
        z-index: 9999;
        min-width: 300px;
        animation: slideInRight 0.3s ease;
        box-shadow: 0 4px 12px rgba(0,0,0,0.15);
    `;

    notification.innerHTML = `
        <div class="d-flex align-items-center">
            <i class="bi ${getNotificationIcon(type)} me-2"></i>
            <span>${message}</span>
            <button type="button" class="btn-close ms-auto" onclick="this.parentElement.parentElement.remove()"></button>
        </div>
    `;

    document.body.appendChild(notification);

    // Auto remove after 3 seconds
    setTimeout(() => {
        if (notification.parentElement) {
            notification.remove();
        }
    }, 3000);
}

function getNotificationIcon(type) {
    switch (type) {
        case 'success': return 'bi-check-circle-fill';
        case 'warning': return 'bi-exclamation-triangle-fill';
        case 'danger': return 'bi-x-circle-fill';
        default: return 'bi-info-circle-fill';
    }
}

// Lazy loading images
function setupLazyLoading() {
    const images = document.querySelectorAll('img[data-src]');

    if ('IntersectionObserver' in window) {
        const imageObserver = new IntersectionObserver((entries, observer) => {
            entries.forEach(entry => {
                if (entry.isIntersecting) {
                    const img = entry.target;
                    img.src = img.dataset.src;
                    img.removeAttribute('data-src');
                    observer.unobserve(img);
                }
            });
        });

        images.forEach(img => imageObserver.observe(img));
    } else {
        // Fallback for older browsers
        images.forEach(img => {
            img.src = img.dataset.src;
            img.removeAttribute('data-src');
        });
    }
}

// Smooth scrolling
function setupSmoothScrolling() {
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            const href = this.getAttribute('href');

            if (href === '#') return;

            const target = document.querySelector(href);
            if (target) {
                e.preventDefault();
                window.scrollTo({
                    top: target.offsetTop - 80,
                    behavior: 'smooth'
                });
            }
        });
    });
}

// Free shipping banner
function checkFreeShipping() {
    if (!cart) return;

    const total = cart.getTotalPrice();
    const freeShippingThreshold = 500;

    if (total >= freeShippingThreshold) {
        // Show free shipping message
        const banner = document.createElement('div');
        banner.className = 'alert alert-success text-center mb-0 rounded-0';
        banner.style.cssText = 'position: fixed; top: 76px; left: 0; right: 0; z-index: 1030;';
        banner.innerHTML = `
            <i class="bi bi-truck me-2"></i>
            Congratulations! You've qualified for free shipping.
        `;
        document.body.appendChild(banner);

        // Remove after 5 seconds
        setTimeout(() => banner.remove(), 5000);
    }
}

// Add CSS animations
const style = document.createElement('style');
style.textContent = `
    @keyframes slideInRight {
        from { transform: translateX(100%); opacity: 0; }
        to { transform: translateX(0); opacity: 1; }
    }
    
    .fade-in {
        animation: fadeIn 0.5s ease;
    }
    
    @keyframes fadeIn {
        from { opacity: 0; }
        to { opacity: 1; }
    }
`;
document.head.appendChild(style);

// Make cart globally available
window.cart = cart;
window.addToCart = addToCart;
window.showCartModal = showCartModal;
window.clearCart = clearCart;

// Add this function to site.js
function showLoginMessage() {
    event.preventDefault();
    showNotification('Login/Register will be available when backend is implemented', 'info');
}

// Compact newsletter subscription
document.addEventListener('DOMContentLoaded', function () {
    const subscribeBtn = document.getElementById('subscribeBtn');
    const newsletterEmail = document.getElementById('newsletterEmail');

    if (subscribeBtn) {
        subscribeBtn.addEventListener('click', function () {
            const email = newsletterEmail.value.trim();

            if (!email) {
                showNotification('Please enter your email', 'info');
                return;
            }

            if (!email.includes('@')) {
                showNotification('Please enter a valid email', 'info');
                return;
            }

            // Show success
            const originalText = subscribeBtn.textContent;
            subscribeBtn.textContent = 'Subscribed!';
            subscribeBtn.disabled = true;

            showNotification('Thank you for subscribing!', 'success');

            // Reset
            setTimeout(() => {
                newsletterEmail.value = '';
                subscribeBtn.textContent = originalText;
                subscribeBtn.disabled = false;
            }, 2000);
        });

        newsletterEmail.addEventListener('keypress', function (e) {
            if (e.key === 'Enter') subscribeBtn.click();
        });
    }
});

    // Email validation helper
    function isValidEmail(email) {
        const emailRegex = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;
        return emailRegex.test(email);
    }

    // Add animation to social icons on hover
    const socialIcons = document.querySelectorAll('.social-icon');
    socialIcons.forEach(icon => {
        icon.addEventListener('mouseenter', function () {
            this.style.transform = 'translateY(-3px) scale(1.1)';
        });

        icon.addEventListener('mouseleave', function () {
            this.style.transform = 'translateY(0) scale(1)';
        });
    });
});

// Modern Header Effects
document.addEventListener('DOMContentLoaded', function () {
    const navbar = document.querySelector('.navbar');

    // Header scroll effect
    window.addEventListener('scroll', function () {
        if (window.scrollY > 50) {
            navbar.classList.add('scrolled');
        } else {
            navbar.classList.remove('scrolled');
        }
    });

    // Active link highlighting
    const currentPage = window.location.pathname;
    const navLinks = document.querySelectorAll('.nav-link');

    navLinks.forEach(link => {
        if (link.getAttribute('href') === currentPage) {
            link.classList.add('active');
        }
    });

    // Smooth scroll for anchor links
    document.querySelectorAll('a[href^="#"]').forEach(anchor => {
        anchor.addEventListener('click', function (e) {
            e.preventDefault();
            const targetId = this.getAttribute('href');
            if (targetId === '#') return;

            const targetElement = document.querySelector(targetId);
            if (targetElement) {
                window.scrollTo({
                    top: targetElement.offsetTop - 80,
                    behavior: 'smooth'
                });
            }
        });
    });

    // Cart animation
    const cartLink = document.getElementById('cartLink');
    if (cartLink) {
        cartLink.addEventListener('click', function (e) {
            e.preventDefault();
            const bagIcon = this.querySelector('.bi-bag');
            bagIcon.style.transform = 'scale(1.3)';
            setTimeout(() => {
                bagIcon.style.transform = 'scale(1)';
            }, 300);
            showCartModal();
        });
    }
});

// Show cart modal (if you have this function)
function showCartModal() {
    if (!window.cart) window.cart = new ShoppingCart();
    const items = window.cart.getItems();

    if (items.length === 0) {
        showNotification('Your cart is empty', 'info');
        return;
    }

    // Your cart modal logic here
    showNotification(`${items.length} items in cart`, 'info');
}