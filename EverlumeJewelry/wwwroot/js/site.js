// Shopping Cart - Simple Working Version
let cart = {
    items: [],

    init: function () {
        this.load();
    },

    load: function () {
        const saved = localStorage.getItem('cart');
        if (saved) {
            this.items = JSON.parse(saved);
            this.updateCount();
        }
    },

    save: function () {
        localStorage.setItem('cart', JSON.stringify(this.items));
        this.updateCount();
    },

    add: function (productId, name, price, quantity = 1) {
        const existing = this.items.find(item => item.productId == productId);

        if (existing) {
            existing.quantity += quantity;
        } else {
            this.items.push({
                productId: productId,
                name: name,
                price: parseFloat(price),
                quantity: quantity,
                addedAt: new Date().toISOString()
            });
        }

        this.save();
        this.showNotification(`${name} added to cart (Total: ${this.getTotalItems()} items)`);
    },

    remove: function (productId) {
        this.items = this.items.filter(item => item.productId != productId);
        this.save();
    },

    updateCount: function () {
        const count = this.getTotalItems();
        const element = document.getElementById('cartCount');
        if (element) {
            element.textContent = count;
            element.style.display = count > 0 ? 'inline' : 'none';
        }
    },

    getTotalItems: function () {
        return this.items.reduce((total, item) => total + item.quantity, 0);
    },

    getTotalPrice: function () {
        return this.items.reduce((total, item) => total + (item.price * item.quantity), 0);
    },

    clear: function () {
        this.items = [];
        this.save();
        this.showNotification('Cart cleared');
    },

    showNotification: function (message) {
        // Simple notification
        alert(message);
    },

    showModal: function () {
        const items = this.items;
        const totalItems = this.getTotalItems();
        const totalPrice = this.getTotalPrice();

        if (items.length === 0) {
            alert('Your cart is empty');
            return;
        }

        let modalHTML = `
            <div class="modal fade show" id="cartModal" tabindex="-1" style="display: block; background: rgba(0,0,0,0.5);">
                <div class="modal-dialog modal-lg">
                    <div class="modal-content">
                        <div class="modal-header">
                            <h5 class="modal-title">Your Cart (${totalItems} items)</h5>
                            <button type="button" class="btn-close" onclick="cart.hideModal()"></button>
                        </div>
                        <div class="modal-body">
        `;

        items.forEach(item => {
            modalHTML += `
                <div class="cart-item border-bottom pb-3 mb-3">
                    <div class="d-flex justify-content-between">
                        <div>
                            <h6>${item.name}</h6>
                            <p>$${item.price.toFixed(2)} × ${item.quantity} = $${(item.price * item.quantity).toFixed(2)}</p>
                        </div>
                        <button class="btn btn-danger btn-sm" onclick="cart.remove(${item.productId}); cart.showModal();">Remove</button>
                    </div>
                </div>
            `;
        });

        modalHTML += `
                        </div>
                        <div class="modal-footer">
                            <h5>Total: $${totalPrice.toFixed(2)}</h5>
                            <button class="btn btn-secondary" onclick="cart.hideModal()">Continue Shopping</button>
                            <button class="btn btn-primary" onclick="alert('Checkout would go here')">Checkout</button>
                        </div>
                    </div>
                </div>
            </div>
        `;

        // Remove existing modal
        const existing = document.getElementById('cartModal');
        if (existing) existing.remove();

        // Add to body
        document.body.insertAdjacentHTML('beforeend', modalHTML);
    },

    hideModal: function () {
        const modal = document.getElementById('cartModal');
        if (modal) modal.remove();
    }
};

// Initialize cart
document.addEventListener('DOMContentLoaded', function () {
    cart.init();

    // Handle add to cart buttons
    document.addEventListener('click', function (e) {
        const button = e.target.closest('.add-to-cart-btn');
        if (button) {
            e.preventDefault();

            const productId = button.dataset.productId;
            const productName = button.dataset.productName;
            const productPrice = button.dataset.productPrice;

            if (productId && productName && productPrice) {
                cart.add(productId, productName, productPrice);
            } else {
                console.error('Missing data attributes on button:', button);
            }
        }

        // Handle cart link
        if (e.target.closest('#cartLink') || e.target.id === 'cartLink') {
            e.preventDefault();
            cart.showModal();
        }
    });
});

// Make cart available globally
window.cart = cart;

// Test function
window.testAddToCart = function () {
    cart.add(1, 'Test Product', 99.99);
    console.log('Test item added to cart');
};