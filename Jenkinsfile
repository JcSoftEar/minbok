pipeline {
    agent any

    environment {
        IMAGE_NAME = 'minbok'
        IMAGE_TAG = "${env.BUILD_NUMBER}"
        CONTAINER_NAME = 'minbok'
        HOST_PORT = '417'
    }

    stages {
        stage('Checkout') {
            steps {
                git branch: 'master',
                    url: 'https://github.com/JcSoftEar/minbok.git',
                    credentialsId: 'github-token'
            }
        }

        stage('Build & Package') {
            steps {
                sh """
                    cd ${WORKSPACE}
                    tar cz --exclude=node_modules --exclude=.git \\
                        -f - . | docker build -f Dockerfile -t ${IMAGE_NAME}:${IMAGE_TAG} -
                """
            }
        }

        stage('Deploy') {
            steps {
                sh """
                    docker stop ${CONTAINER_NAME} || true
                    docker rm ${CONTAINER_NAME} || true
                    docker run -d \\
                        --name ${CONTAINER_NAME} \\
                        --restart unless-stopped \\
                        -p ${HOST_PORT}:80 \\
                        -v minbok-data:/app/Data \\
                        -v minbok-logs:/app/logs \\
                        -e ASPNETCORE_ENVIRONMENT=Production \\
                        -e ASPNETCORE_URLS=http://+:5000 \\
                        -e "ConnectionStrings__DefaultConnection=Data Source=Data/MinBok.db" \\
                        ${IMAGE_NAME}:${IMAGE_TAG}
                """
            }
        }

        stage('Cleanup') {
            steps {
                sh "docker image prune -f --filter 'dangling=true'"
            }
        }
    }

    post {
        failure {
            echo 'Deploy failed!'
        }
    }
}
