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
        stage('Security test') {
            steps {
                powershell '''
                    $out = dotnet list frontend\\EasyDevOps\\EasyDevOps.csproj package --vulnerable --include-transitive 2>&1 | Out-String
                    Write-Output $out
                    if ($out -match 'has the following vulnerable packages') {
                        Write-Error 'Kwetsbare packages gevonden - build gestopt'
                        exit 1
                    }
                    Write-Output 'Security test geslaagd: geen kwetsbare packages'
                '''
            }
        }
    }
    post {
        success { echo 'Pipeline geslaagd' }
        failure { echo 'Pipeline mislukt' }
    }
}
