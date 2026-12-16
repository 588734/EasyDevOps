pipeline {
    agent any
    stages {
        stage('Info') {
            steps {
                echo "Build ${env.BUILD_NUMBER} van EasyDevOps op ${env.NODE_NAME}"
                bat 'git --version'
                bat 'dotnet --version'
            }
        }
        stage('Build frontend') {
            steps {
                bat 'dotnet restore frontend\\EasyDevOps\\EasyDevOps.csproj'
                bat 'dotnet build frontend\\EasyDevOps\\EasyDevOps.csproj -c Release --no-restore'
            }
        }
    }
    post {
        success { echo 'Pipeline geslaagd' }
        failure { echo 'Pipeline mislukt' }
    }
}
