window.authHelper = {
    postJson: async function (url, data) {
        const response = await fetch(url, {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },
            credentials: 'same-origin',
            body: JSON.stringify(data)
        });

        const text = await response.text();
        return text ? JSON.parse(text) : { success: response.ok };
    },

    logout: async function (url) {
        const response = await fetch(url, {
            method: 'POST',
            credentials: 'same-origin'
        });
        return response.ok;
    }
};
