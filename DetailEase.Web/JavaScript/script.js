document.addEventListener("DOMContentLoaded", function () {

    // ==========================================
    // API CONFIGURATION
    // ==========================================

    const API_BASE = "http://localhost:5000/api";

    // ==========================================
    // HELPER FUNCTIONS
    // ==========================================

    async function readApiResponse(response) {
        const responseText = await response.text();

        try {
            return responseText ? JSON.parse(responseText) : {};
        } catch {
            return { message: responseText };
        }
    }

    function getErrorMessage(result, fallback) {
        if (typeof result === "string") return result;
        if (result?.message) return result.message;
        if (result?.title) return result.title;

        if (result?.errors) {
            return Object.values(result.errors).flat().join("\n");
        }

        return fallback;
    }

    // ==========================================
    // HOMEPAGE: INTERACTIVE PORSCHE SHOWROOM
    // ==========================================

    const heroCar = document.getElementById("heroCar");
    const exploreButton = document.getElementById("exploreVehicle");

    const carViews = [
        {
            image: "../../Assets/porsche-front.png",
            name: "Black Porsche Front View"
        },
        {
            image: "../../Assets/porsche-side.png",
            name: "Black Porsche Side View"
        },
        {
            image: "../../Assets/porsche-rear.png",
            name: "Black Porsche Rear View"
        }
    ];

    let currentCarView = 0;
    let isChangingView = false;

    carViews.forEach(function (view) {
        const image = new Image();
        image.src = view.image;
    });

    function activatePorscheSpotlight() {
        document.body.classList.add("porsche-spotlight");
    }

    if (heroCar) {
        heroCar.style.cursor = "pointer";

        heroCar.addEventListener("click", function () {
            document.body.classList.toggle("porsche-spotlight");
        });
    }

    async function exploreCar() {
        if (!heroCar || isChangingView) return;

        isChangingView = true;
        activatePorscheSpotlight();
        heroCar.classList.add("car-changing");

        await new Promise(function (resolve) {
            setTimeout(resolve, 350);
        });

        const nextView = (currentCarView + 1) % carViews.length;

        const nextImage = new Image();
        nextImage.src = carViews[nextView].image;

        try {
            await nextImage.decode();
        } catch (error) {
            console.warn("Could not preload Porsche image:", error);
        }

        currentCarView = nextView;

        heroCar.src = carViews[currentCarView].image;
        heroCar.alt = carViews[currentCarView].name;

        heroCar.classList.toggle(
            "car-explored",
            currentCarView !== 0
        );

        requestAnimationFrame(function () {
            heroCar.classList.remove("car-changing");
        });

        setTimeout(function () {
            isChangingView = false;
        }, 650);
    }

    if (exploreButton) {
        exploreButton.addEventListener("click", exploreCar);
    }

    // ==========================================
    // SERVICES: CUSTOM PACKAGE BUILDER
    // ==========================================

    const customPackageForm =
        document.getElementById("customPackageForm");

    const packageResult =
        document.getElementById("packageResult");

    const bookCustomPackage =
        document.getElementById("bookCustomPackage");

    const servicePrices = {
        "PPF": 25000,
        "Ceramic Coating": 15000,
        "Exterior Detailing": 5000,
        "Interior Deep Cleaning": 6000,
        "Paint Correction": 12000,
        "Car Polishing": 4000,
        "Premium Car Wash": 2000,
        "Engine Bay Cleaning": 3500,
        "Headlight Restoration": 2500,
        "Rim & Alloy Detailing": 3000,
        "Window Tinting": 8000,
        "Leather Conditioning": 3500,
        "Scratch Treatment": 4000,
        "Glass Treatment": 2500,
        "Tyre Cleaning & Dressing": 1500
    };

    let selectedPackage = [];
    let packageTotal = 0;

    if (customPackageForm) {
        customPackageForm.addEventListener("submit", function (event) {
            event.preventDefault();

            const checkedServices = document.querySelectorAll(
                'input[name="customService"]:checked'
            );

            selectedPackage = [];
            packageTotal = 0;

            checkedServices.forEach(function (checkbox) {
                selectedPackage.push(checkbox.value);
                packageTotal += servicePrices[checkbox.value] || 0;
            });

            if (selectedPackage.length === 0) {
                if (packageResult) {
                    packageResult.textContent =
                        "Please select at least one service.";
                }

                if (bookCustomPackage) {
                    bookCustomPackage.hidden = true;
                }

                return;
            }

            if (packageResult) {
                packageResult.innerHTML =
                    "<h3>Your Selected Package</h3>" +
                    "<p>" + selectedPackage.join(", ") + "</p>" +
                    "<p><strong>Estimated Total: PKR " +
                    packageTotal.toLocaleString("en-PK") +
                    "</strong></p>";
            }

            if (bookCustomPackage) {
                bookCustomPackage.hidden = false;
            }
        });
    }

    if (bookCustomPackage) {
        bookCustomPackage.addEventListener("click", function () {
            if (selectedPackage.length === 0) {
                alert("Please generate your package first.");
                return;
            }

            sessionStorage.setItem(
                "detailEasePackage",
                JSON.stringify(selectedPackage)
            );

            sessionStorage.setItem(
                "detailEasePackagePrice",
                String(packageTotal)
            );

            window.location.href = "booking.html";
        });
    }

    // ==========================================
    // BOOKING: PICKUP DETAILS
    // ==========================================

    const bookingMethods = document.querySelectorAll(
        'input[name="bookingMethod"]'
    );

    const pickupDetails =
        document.getElementById("pickupDetails");

    const pickupAddress =
        document.getElementById("pickupAddress");

    const returnAddress =
        document.getElementById("returnAddress");

    const pickupInstructions =
        document.getElementById("pickupInstructions");

    function updatePickupDetails() {
        if (!pickupDetails) return;

        const selectedMethod = document.querySelector(
            'input[name="bookingMethod"]:checked'
        );

        const needsPickup =
            selectedMethod &&
            selectedMethod.value === "Home Pickup and Delivery";

        pickupDetails.hidden = !needsPickup;

        if (pickupAddress) {
            pickupAddress.required = Boolean(needsPickup);
        }

        if (returnAddress) {
            returnAddress.required = Boolean(needsPickup);
        }
    }

    bookingMethods.forEach(function (method) {
        method.addEventListener("change", updatePickupDetails);
    });

    updatePickupDetails();

    // ==========================================
    // BOOKING: MINIMUM DATE
    // ==========================================

    const bookingDate =
        document.getElementById("bookingDate");

    if (bookingDate) {
        const today = new Date();

        const localDate = new Date(
            today.getTime() -
            today.getTimezoneOffset() * 60000
        ).toISOString().split("T")[0];

        bookingDate.min = localDate;
    }

    // ==========================================
    // BOOKING: LOAD SERVICES FROM DATABASE
    // ==========================================

    const bookingService =
        document.getElementById("bookingService");

    const bookingTime =
        document.getElementById("bookingTime");

    let availableServices = [];

    async function loadBookingServices() {
        if (!bookingService) return;

        try {
            const response = await fetch(
                `${API_BASE}/Booking/services`
            );

            const result = await readApiResponse(response);

            if (!response.ok) {
                throw new Error(
                    getErrorMessage(result, "Could not load services.")
                );
            }

            availableServices = Array.isArray(result)
                ? result
                : result.services || [];

            bookingService.innerHTML =
                '<option value="">Select a service</option>';

            availableServices.forEach(function (service) {
                const option = document.createElement("option");

                option.value = service.serviceId;

                option.textContent =
                    `${service.serviceName} - PKR ${Number(
                        service.price
                    ).toLocaleString("en-PK")}`;

                bookingService.appendChild(option);
            });

            const customOption = document.createElement("option");

            customOption.value = "Custom Package";
            customOption.textContent = "Custom Package";

            bookingService.appendChild(customOption);

            loadSavedPackage();

        } catch (error) {
            console.error("Service loading error:", error);

            bookingService.innerHTML =
                '<option value="">Could not load services</option>';

            alert(
                "Could not load services from the database. " +
                "Please make sure your backend is running."
            );
        }
    }

    // ==========================================
    // BOOKING: LOAD SAVED CUSTOM PACKAGE
    // ==========================================

    function loadSavedPackage() {
        if (!bookingService) return;

        const savedPackage =
            sessionStorage.getItem("detailEasePackage");

        if (!savedPackage) return;

        bookingService.value = "Custom Package";

        const existingInfo =
            document.getElementById("savedPackageInfo");

        if (existingInfo) {
            existingInfo.remove();
        }

        const packageInfo = document.createElement("p");

        packageInfo.id = "savedPackageInfo";
        packageInfo.className = "result-box";

        try {
            const services = JSON.parse(savedPackage);

            const total = Number(
                sessionStorage.getItem("detailEasePackagePrice") || 0
            );

            packageInfo.textContent =
                "Selected package: " +
                services.join(", ") +
                " | Estimated total: PKR " +
                total.toLocaleString("en-PK");

            bookingService.insertAdjacentElement(
                "afterend",
                packageInfo
            );

        } catch (error) {
            console.error("Could not load saved package.", error);
        }
    }

    // ==========================================
    // BOOKING: LOAD AVAILABLE TIME SLOTS
    // ==========================================

    async function loadAvailableSlots() {
        if (!bookingDate || !bookingTime) return;

        const selectedDate = bookingDate.value;

        bookingTime.innerHTML =
            '<option value="">Loading available times...</option>';

        if (!selectedDate) {
            bookingTime.innerHTML =
                '<option value="">Select a date first</option>';
            return;
        }

        try {
            const response = await fetch(
                `${API_BASE}/Booking/slots?date=${encodeURIComponent(
                    selectedDate
                )}`
            );

            const result = await readApiResponse(response);

            if (!response.ok) {
                throw new Error(
                    getErrorMessage(result, "Could not load time slots.")
                );
            }

            const slots = Array.isArray(result)
                ? result
                : result.slots || [];

            bookingTime.innerHTML =
                '<option value="">Select an available time</option>';

            slots.forEach(function (slot) {
                const option = document.createElement("option");

                option.value = slot.time;
                option.textContent = slot.time;

                bookingTime.appendChild(option);
            });

            if (slots.length === 0) {
                bookingTime.innerHTML =
                    '<option value="">No available slots for this date</option>';
            }

        } catch (error) {
            console.error("Time slot loading error:", error);

            bookingTime.innerHTML =
                '<option value="">Could not load time slots</option>';

            alert(
                "Could not load available time slots. " +
                "Please check your backend and database."
            );
        }
    }

    if (bookingDate) {
        bookingDate.addEventListener("change", loadAvailableSlots);
    }

    // ==========================================
    // BOOKING: PREFILL CUSTOMER INFORMATION
    // ==========================================

    function prefillCustomerInformation() {
        const savedUser =
            sessionStorage.getItem("detailEaseUser");

        if (!savedUser) return;

        try {
            const user = JSON.parse(savedUser);

            const nameField =
                document.getElementById("customerName");

            const emailField =
                document.getElementById("customerEmail");

            if (nameField && user.fullName) {
                nameField.value = user.fullName;
            }

            if (emailField && user.email) {
                emailField.value = user.email;
            }

        } catch (error) {
            console.error("Could not read customer information.", error);
        }
    }

    if (bookingService) {
        loadBookingServices();
        prefillCustomerInformation();
    }

    if (bookingDate && bookingDate.value) {
        loadAvailableSlots();
    }

    // ==========================================
    // BOOKING: REAL BACKEND FORM SUBMISSION
    // ==========================================

    const bookingForm =
        document.getElementById("bookingForm");

    if (bookingForm) {
        bookingForm.addEventListener("submit", async function (event) {
            event.preventDefault();

            const savedUser =
                sessionStorage.getItem("detailEaseUser");

            if (!savedUser) {
                alert("Please log in before making a booking.");
                window.location.href = "user.html";
                return;
            }

            let user;

            try {
                user = JSON.parse(savedUser);
            } catch {
                alert("Your login session is invalid. Please log in again.");
                return;
            }

            if (!user.userId) {
                alert("Customer account information is missing. Please log in again.");
                return;
            }

            if (!bookingService || !bookingService.value) {
                alert("Please select a service or custom package.");
                return;
            }

            if (!bookingDate || !bookingDate.value) {
                alert("Please select a booking date.");
                return;
            }

            if (!bookingTime || !bookingTime.value) {
                alert("Please select an available booking time.");
                return;
            }

            const selectedMethod = document.querySelector(
                'input[name="bookingMethod"]:checked'
            );

            const selectedServiceValue = bookingService.value;

            let serviceIds = [];

            if (selectedServiceValue === "Custom Package") {
                const savedPackage =
                    sessionStorage.getItem("detailEasePackage");

                if (!savedPackage) {
                    alert("Your custom package was not found. Please create it again.");
                    return;
                }

                let packageNames;

                try {
                    packageNames = JSON.parse(savedPackage);
                } catch {
                    alert("Your custom package information is invalid.");
                    return;
                }

                serviceIds = packageNames.map(function (packageName) {
                    const matchingService = availableServices.find(
                        function (service) {
                            return service.serviceName.trim().toLowerCase() ===
                                packageName.trim().toLowerCase();
                        }
                    );

                    return matchingService
                        ? Number(matchingService.serviceId)
                        : null;

                }).filter(function (id) {
                    return id !== null && Number.isFinite(id);
                });

                if (serviceIds.length !== packageNames.length) {
                    alert(
                        "One or more custom package services could not be matched " +
                        "with the database. Please check your service names."
                    );
                    return;
                }

            } else {
                const selectedId = Number(selectedServiceValue);

                if (!Number.isFinite(selectedId)) {
                    alert("Please select a valid service.");
                    return;
                }

                serviceIds = [selectedId];
            }

            let notes =
                document.getElementById("bookingNotes")?.value.trim() || "";

            if (selectedMethod) {
                notes +=
                    (notes ? "\n\n" : "") +
                    "Booking Method: " + selectedMethod.value;
            }

            if (
                selectedMethod &&
                selectedMethod.value === "Home Pickup and Delivery"
            ) {
                notes +=
                    "\nPickup Address: " +
                    (pickupAddress?.value.trim() || "");

                notes +=
                    "\nReturn Address: " +
                    (returnAddress?.value.trim() || "");

                notes +=
                    "\nPickup Instructions: " +
                    (pickupInstructions?.value.trim() || "");
            }

            const bookingData = {
                userId: Number(user.userId),

                carMake:
                    document.getElementById("carMake")?.value.trim() || "",

                carModel:
                    document.getElementById("carModel")?.value.trim() || "",

                plateNo:
                    document.getElementById("carRegistration")?.value.trim() || "",

                bookingDate: bookingDate.value + "T00:00:00",
                bookingTime: bookingTime.value,
                serviceIds: serviceIds,
                notes: notes
            };

            const submitButton =
                bookingForm.querySelector('button[type="submit"]');

            const originalButtonText = submitButton
                ? submitButton.textContent
                : "";

            try {
                if (submitButton) {
                    submitButton.disabled = true;
                    submitButton.textContent = "Submitting Booking...";
                }

                const response = await fetch(
                    `${API_BASE}/Booking`,
                    {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json"
                        },
                        body: JSON.stringify(bookingData)
                    }
                );

                const result = await readApiResponse(response);

                if (!response.ok) {
                    alert(
                        getErrorMessage(
                            result,
                            "Booking could not be completed."
                        )
                    );
                    return;
                }

                sessionStorage.setItem(
                    "detailEaseLastBooking",
                    JSON.stringify(result)
                );

                sessionStorage.removeItem("detailEasePackage");
                sessionStorage.removeItem("detailEasePackagePrice");

                const bookingId =
                    result.bookingId ?? result.id ?? "Submitted";

                const totalAmount =
                    result.totalAmount ?? result.total ?? null;

                const status = result.status || "Pending";

                alert(
                    "Your appointment has been booked successfully!\n\n" +
                    "Booking ID: " + bookingId + "\n" +
                    "Status: " + status +
                    (totalAmount !== null
                        ? "\nTotal Amount: PKR " +
                          Number(totalAmount).toLocaleString("en-PK")
                        : "")
                );

                window.location.href = "customer-dashboard.html";

            } catch (error) {
                console.error("Booking submission error:", error);

                alert(
                    "Could not connect to the booking backend. " +
                    "Please make sure your API is running."
                );

            } finally {
                if (submitButton) {
                    submitButton.disabled = false;
                    submitButton.textContent = originalButtonText;
                }
            }
        });
    }

    // ==========================================
    // USER: CUSTOMER REGISTRATION WITH OTP
    // ==========================================

    const registerForm =
        document.getElementById("registerForm");

    if (registerForm) {
        registerForm.addEventListener("submit", async function (event) {
            event.preventDefault();

            const customerData = {
                fullName:
                    document.getElementById("registerName").value.trim(),

                email:
                    document.getElementById("registerEmail").value.trim(),

                phone:
                    document.getElementById("registerPhone").value.trim(),

                password:
                    document.getElementById("registerPassword").value
            };

            const submitButton =
                registerForm.querySelector('button[type="submit"]');

            try {
                if (submitButton) {
                    submitButton.disabled = true;
                    submitButton.textContent = "Sending OTP...";
                }

                const response = await fetch(
                    `${API_BASE}/CustomerTest/register`,
                    {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json"
                        },
                        body: JSON.stringify(customerData)
                    }
                );

                const result = await readApiResponse(response);

                if (!response.ok) {
                    alert(getErrorMessage(result, "Registration failed."));
                    return;
                }

                sessionStorage.setItem(
                    "detailEasePendingEmail",
                    customerData.email
                );

                alert(
                    result.message ||
                    "OTP has been sent to your email. Please verify your account."
                );

                registerForm.reset();

                window.location.href = "verify-otp.html";

            } catch (error) {
                console.error("Registration error:", error);

                alert(
                    "Could not connect to the backend. " +
                    "Please make sure your API is running."
                );

            } finally {
                if (submitButton) {
                    submitButton.disabled = false;
                    submitButton.textContent = "Register";
                }
            }
        });
    }

    // ==========================================
    // USER: OTP VERIFICATION PAGE
    // ==========================================

    const otpForm = document.getElementById("otpForm");

    const resendOtpButton =
        document.getElementById("resendOtp");

    const otpMessage =
        document.getElementById("otpMessage");

    const otpEmailDisplay =
        document.getElementById("otpEmail");

    const otpInput =
        document.getElementById("otpInput");

    let resendTimer = null;

    const pendingEmail =
        sessionStorage.getItem("detailEasePendingEmail");

    if (otpForm) {

        if (!pendingEmail) {
            alert("Please register first.");
            window.location.href = "user.html";

        } else {

            if (otpEmailDisplay) {
                otpEmailDisplay.textContent =
                    "Verification email: " + pendingEmail;
            }

            function startResendCountdown() {
                clearInterval(resendTimer);

                let seconds = 60;

                resendOtpButton.disabled = true;
                resendOtpButton.textContent =
                    `Resend OTP (${seconds}s)`;

                resendTimer = setInterval(function () {
                    seconds--;

                    resendOtpButton.textContent =
                        `Resend OTP (${seconds}s)`;

                    if (seconds <= 0) {
                        clearInterval(resendTimer);

                        resendOtpButton.disabled = false;
                        resendOtpButton.textContent = "Resend OTP";
                    }
                }, 1000);
            }

            startResendCountdown();

            // VERIFY OTP

            otpForm.addEventListener("submit", async function (event) {
                event.preventDefault();

                const otp = otpInput.value.trim();

                if (!/^\d{6}$/.test(otp)) {
                    otpMessage.textContent =
                        "Please enter a valid six-digit OTP.";
                    return;
                }

                const verifyButton =
                    otpForm.querySelector('button[type="submit"]');

                try {
                    verifyButton.disabled = true;
                    verifyButton.textContent = "Verifying...";

                    const response = await fetch(
                        `${API_BASE}/CustomerTest/verify-otp`,
                        {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json"
                            },
                            body: JSON.stringify({
                                email: pendingEmail,
                                otp: otp
                            })
                        }
                    );

                    const result = await readApiResponse(response);

                    if (!response.ok) {
                        otpMessage.textContent =
                            getErrorMessage(
                                result,
                                "OTP verification failed."
                            );
                        return;
                    }

                    clearInterval(resendTimer);

                    sessionStorage.removeItem(
                        "detailEasePendingEmail"
                    );

                    alert(
                        result.message ||
                        "Your email has been verified and your account has been created!"
                    );

                    window.location.href = "user.html";

                } catch (error) {
                    console.error("OTP verification error:", error);

                    otpMessage.textContent =
                        "Could not connect to the backend.";

                } finally {
                    verifyButton.disabled = false;
                    verifyButton.textContent = "Verify OTP";
                }
            });

            // RESEND OTP

            resendOtpButton.addEventListener("click", async function () {
                try {
                    resendOtpButton.disabled = true;
                    resendOtpButton.textContent = "Sending...";

                    const response = await fetch(
                        `${API_BASE}/CustomerTest/resend-otp`,
                        {
                            method: "POST",
                            headers: {
                                "Content-Type": "application/json"
                            },
                            body: JSON.stringify({
                                email: pendingEmail
                            })
                        }
                    );

                    const result = await readApiResponse(response);

                    if (!response.ok) {
                        otpMessage.textContent =
                            getErrorMessage(
                                result,
                                "Could not resend OTP."
                            );

                        resendOtpButton.disabled = false;
                        resendOtpButton.textContent = "Resend OTP";
                        return;
                    }

                    otpMessage.textContent =
                        result.message ||
                        "A new OTP has been sent to your email.";

                    startResendCountdown();

                } catch (error) {
                    console.error("Resend OTP error:", error);

                    otpMessage.textContent =
                        "Could not connect to the backend.";

                    resendOtpButton.disabled = false;
                    resendOtpButton.textContent = "Resend OTP";
                }
            });
        }
    }

    // ==========================================
    // USER: CUSTOMER LOGIN + DASHBOARD
    // ==========================================

    const loginForm =
        document.getElementById("loginForm");

    if (loginForm) {
        loginForm.addEventListener("submit", async function (event) {
            event.preventDefault();

            const loginData = {
                email:
                    document.getElementById("loginEmail").value.trim(),

                password:
                    document.getElementById("loginPassword").value
            };

            try {
                const response = await fetch(
                    `${API_BASE}/CustomerTest/login`,
                    {
                        method: "POST",
                        headers: {
                            "Content-Type": "application/json"
                        },
                        body: JSON.stringify(loginData)
                    }
                );

                const result = await readApiResponse(response);

                if (!response.ok) {
                    alert(
                        getErrorMessage(
                            result,
                            "Invalid email or password."
                        )
                    );
                    return;
                }

                const customerInfo = {
                    userId: result.userId,
                    fullName: result.fullName,
                    email: result.email,
                    role: result.role
                };

                sessionStorage.setItem(
                    "detailEaseUser",
                    JSON.stringify(customerInfo)
                );

                sessionStorage.setItem(
                    "customerName",
                    result.fullName
                );

                sessionStorage.setItem(
                    "userId",
                    result.userId
                );

                sessionStorage.setItem(
                    "email",
                    result.email
                );

                sessionStorage.setItem(
                    "role",
                    result.role
                );

                window.location.href = "customer-dashboard.html";

            } catch (error) {
                console.error("Login error:", error);

                alert(
                    "Could not connect to the backend. " +
                    "Please make sure your API is running."
                );
            }
        });
    }

    // ==========================================
    // ADMIN: DEMO LOGIN
    // ==========================================

    const adminLoginForm =
        document.getElementById("adminLoginForm");

    if (adminLoginForm) {
        adminLoginForm.addEventListener("submit", function (event) {
            event.preventDefault();

            alert(
                "Admin login interface is ready for backend integration."
            );

            adminLoginForm.reset();
        });
    }

});