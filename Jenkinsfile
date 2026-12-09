pipeline {
    agent any
    stages {
        stage('Info') {
            steps {
                echo "Build ${env.BUILD_NUMBER} van EasyDevOps op ${env.NODE_NAME}"
                bat 'git --version'
                bat 'java -version'
            }
        }
        stage('Repo-inhoud') {
            steps {
                bat 'dir /b'
            }
        }
    }
    post {
        success { echo 'Pipeline geslaagd' }
        failure { echo 'Pipeline mislukt' }
    }
}
