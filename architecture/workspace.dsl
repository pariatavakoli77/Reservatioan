
workspace "Reservation Architecture" "C4 architecture model for a doctor appointment booking platform." {

    model {

        patient = person "Patient" "Searches for doctors, books appointments and submits reviews."
        doctor = person "Doctor" "Manages professional information, working schedule and appointment requests."
        admin = person "Admin" "Manages users and verifies doctor qualifications."

        smsProvider = softwareSystem "SMS Provider" "External service for sending OTP codes and notification messages." {
            tags "External"
        }

        paymentGateway = softwareSystem "Payment Gateway" "External service for processing online payments." {
            tags "External"
        }

        reservation = softwareSystem "Reservation" "A platform that connects patients with doctors and manages appointment booking." {

            webApp = container "Web Application" "Provides the user interface for patients, doctors and administrators." "Next.js" {
                tags "Frontend"
            }

            backend = container "Backend API" "Provides REST API endpoints and coordinates the platform's business capabilities." "ASP.NET Core Web API" {

                identityManagement = component "Identity and Access Management" "Manages user identity, OTP authentication, account registration and access control." "ASP.NET Core"

                patientManagement = component "Patient Management" "Manages patient profiles and patient-specific information." "ASP.NET Core"

                doctorManagement = component "Doctor Management" "Manages doctor profiles, qualifications, specialties and working schedules." "ASP.NET Core"

                appointmentManagement = component "Appointment Management" "Manages appointment availability, temporary reservations, booking, approval, rejection and cancellation." "ASP.NET Core"

                paymentManagement = component "Payment Management" "Coordinates payment requests and tracks transaction results." "ASP.NET Core"

                reviewManagement = component "Review Management" "Manages patient reviews and ratings after completed appointments." "ASP.NET Core"

                notificationManagement = component "Notification Management" "Coordinates OTP, booking confirmation and other notification messages." "ASP.NET Core"
            }

            database = container "Reservation Database" "Stores accounts, patient and doctor profiles, schedules, appointments, payments and reviews." "SQL Server" {
                tags "Database"
            }
        }

        patient -> webApp "Searches for doctors, books appointments and submits reviews"
        doctor -> webApp "Manages profile, working schedule and appointment requests"
        admin -> webApp "Manages users and verifies doctor qualifications"

        webApp -> backend "Sends API requests using HTTPS and REST/JSON"
        backend -> database "Reads from and writes to" "Entity Framework Core"

        identityManagement -> database "Reads and writes account data"
        identityManagement -> notificationManagement "Requests OTP delivery"

        patientManagement -> database "Reads and writes patient data"

        doctorManagement -> database "Reads and writes doctor profiles and schedules"

        appointmentManagement -> database "Reads and writes appointment data"
        appointmentManagement -> doctorManagement "Retrieves doctor profiles and working schedules"
        appointmentManagement -> paymentManagement "Initiates payment for an appointment"
        appointmentManagement -> notificationManagement "Requests appointment notifications"

        paymentManagement -> database "Reads and writes payment records"
        paymentManagement -> paymentGateway "Processes payment transactions"

        reviewManagement -> database "Reads and writes reviews and ratings"
        reviewManagement -> appointmentManagement "Checks appointment completion and review eligibility"

        notificationManagement -> smsProvider "Sends OTP and notification messages"

        deploymentEnvironment "Production" {
            deploymentNode "Cloud Environment" "Production hosting environment" "Cloud Provider" {

                deploymentNode "Application Server" "Hosts the application containers" "Linux Server" {
                    containerInstance webApp
                    containerInstance backend
                }

                deploymentNode "Database Server" "Hosts the application database" "Database Server" {
                    containerInstance database
                }
            }

            deploymentNode "External Services" "Third-party services outside Reservation infrastructure" "External Infrastructure" {
                softwareSystemInstance paymentGateway
                softwareSystemInstance smsProvider
            }
        }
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

        deployment reservation "Production" {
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
