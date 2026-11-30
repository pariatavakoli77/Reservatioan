
workspace "Reservation Architecture" "C4 Model for Reservation Doctor Appointment Platform" {

    model {
        patient = person "Patient" "A patient who searches for doctors and books appointments."
        doctor = person "Doctor" "A doctor who manages availability and appointments."
        admin = person "Admin" "An administrator who manages users and verifies doctors."

        smsProvider = softwareSystem "SMS Provider" "Sends OTP codes and notification messages." {
            tags "External"
        }

        paymentGateway = softwareSystem "Payment Gateway" "Processes online payments." {
            tags "External"
        }

        reservation = softwareSystem "Reservation" "A platform for managing doctor appointments." {

            webApp = container "Web Application" "Provides the user interface for patients, doctors and administrators." "Next.js" {
                tags "Frontend"
            }

            backend = container "Backend API" "Provides business logic and REST API endpoints." "ASP.NET Core Web API" {

                authController = component "Auth Controller" "Handles authentication and registration requests." "ASP.NET Core"

                patientController = component "Patient Controller" "Handles patient-related HTTP requests." "ASP.NET Core"

                doctorController = component "Doctor Controller" "Handles doctor-related HTTP requests." "ASP.NET Core"

                appointmentController = component "Appointment Controller" "Handles appointment-related HTTP requests." "ASP.NET Core"

                paymentController = component "Payment Controller" "Handles payment-related HTTP requests." "ASP.NET Core"

                reviewController = component "Review Controller" "Handles reviews and ratings HTTP requests." "ASP.NET Core"

                adminController = component "Admin Controller" "Handles administrative HTTP requests." "ASP.NET Core"

                authService = component "Auth Service" "Implements authentication, OTP verification and registration workflows." "Application"

                patientService = component "Patient Service" "Implements patient-related use cases." "Application"

                doctorService = component "Doctor Service" "Implements doctor-related use cases and verification workflows." "Application"

                appointmentService = component "Appointment Service" "Implements appointment booking, cancellation and approval rules." "Application"

                paymentService = component "Payment Service" "Coordinates payment operations." "Application"

                reviewService = component "Review Service" "Implements review and rating use cases." "Application"

                adminService = component "Admin Service" "Implements administrative use cases." "Application"

                applicationContracts = component "Application Contracts" "Defines repository and external service interfaces used by application services." "Application"

                domainModel = component "Domain Model" "Contains entities, value objects, enums and core business rules." "Domain"

                userRepository = component "User Repository" "Persists and retrieves user data." "Infrastructure"

                patientRepository = component "Patient Repository" "Persists and retrieves patient data." "Infrastructure"

                doctorRepository = component "Doctor Repository" "Persists and retrieves doctor data." "Infrastructure"

                appointmentRepository = component "Appointment Repository" "Persists and retrieves appointment data." "Infrastructure"

                paymentRepository = component "Payment Repository" "Persists and retrieves payment data." "Infrastructure"

                reviewRepository = component "Review Repository" "Persists and retrieves review data." "Infrastructure"

                otpAdapter = component "OTP Adapter" "Sends OTP messages through the SMS provider." "Infrastructure"

                tokenProvider = component "Token Provider" "Creates and validates authentication tokens." "Infrastructure"

                registrationTicketStore = component "Registration Ticket Store" "Stores and validates temporary registration tickets." "Infrastructure"

                paymentGatewayAdapter = component "Payment Gateway Adapter" "Communicates with the external payment gateway." "Infrastructure"

                notificationService = component "Notification Service" "Sends appointment-related notifications." "Infrastructure"
            }

            database = container "Reservation Database" "Stores users, doctors, patients, appointments, payments and reviews." "SQL Server" {
                tags "Database"
            }
        }

        patient -> reservation "Uses"
        doctor -> reservation "Uses"
        admin -> reservation "Uses"

        patient -> webApp "Uses"
        doctor -> webApp "Uses"
        admin -> webApp "Uses"

        webApp -> backend "Sends HTTP requests using REST/JSON"
        backend -> database "Reads from and writes to" "Entity Framework Core"
        backend -> smsProvider "Uses"
        backend -> paymentGateway "Uses"

        authController -> authService "Calls"
        patientController -> patientService "Calls"
        doctorController -> doctorService "Calls"
        appointmentController -> appointmentService "Calls"
        paymentController -> paymentService "Calls"
        reviewController -> reviewService "Calls"
        adminController -> adminService "Calls"

        authService -> applicationContracts "Uses"
        patientService -> applicationContracts "Uses"
        doctorService -> applicationContracts "Uses"
        appointmentService -> applicationContracts "Uses"
        paymentService -> applicationContracts "Uses"
        reviewService -> applicationContracts "Uses"
        adminService -> applicationContracts "Uses"

        authService -> domainModel "Uses"
        patientService -> domainModel "Uses"
        doctorService -> domainModel "Uses"
        appointmentService -> domainModel "Uses"
        paymentService -> domainModel "Uses"
        reviewService -> domainModel "Uses"
        adminService -> domainModel "Uses"

        userRepository -> applicationContracts "Implements repository contracts"
        patientRepository -> applicationContracts "Implements repository contracts"
        doctorRepository -> applicationContracts "Implements repository contracts"
        appointmentRepository -> applicationContracts "Implements repository contracts"
        paymentRepository -> applicationContracts "Implements repository contracts"
        reviewRepository -> applicationContracts "Implements repository contracts"

        otpAdapter -> applicationContracts "Implements OTP service contract"
        tokenProvider -> applicationContracts "Implements token service contract"
        registrationTicketStore -> applicationContracts "Implements registration ticket contract"
        paymentGatewayAdapter -> applicationContracts "Implements payment gateway contract"
        notificationService -> applicationContracts "Implements notification contract"

        userRepository -> database "Reads and writes user data"
        patientRepository -> database "Reads and writes patient data"
        doctorRepository -> database "Reads and writes doctor data"
        appointmentRepository -> database "Reads and writes appointment data"
        paymentRepository -> database "Reads and writes payment data"
        reviewRepository -> database "Reads and writes review data"

        otpAdapter -> smsProvider "Sends OTP messages"
        notificationService -> smsProvider "Sends notification messages"
        paymentGatewayAdapter -> paymentGateway "Processes payments"
    }

    views {
        systemContext reservation "SystemContext" {
            include *
            autoLayout lr
        }

        container reservation "Containers" {
            include *
            autoLayout lr
        }

        component backend "BackendComponents" {
            include *
            autoLayout lr
        }

        styles {
            element "Person" {
                shape Person
                background #08427B
                color #FFFFFF
            }

            element "Software System" {
                background #1168BD
                color #FFFFFF
            }

            element "Container" {
                background #438DD5
                color #FFFFFF
            }

            element "Component" {
                background #85BBF0
                color #000000
            }

            element "Frontend" {
                background #2D8659
                color #FFFFFF
            }

            element "Database" {
                shape Cylinder
                background #444444
                color #FFFFFF
            }

            element "External" {
                background #999999
                color #FFFFFF
            }
        }
    }
}
