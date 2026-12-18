pipeline {
    agent any
    environment {
        APP01 = 'ssh -n -i C:/jenkins-ssh/id_ed25519 -o UserKnownHostsFile=C:/jenkins-ssh/known_hosts -o BatchMode=yes itm-app01@192.168.122.128'
    }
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
        stage('Uitrol naar test') {
            steps {
                bat "${env.APP01} \"cd ~/EasyDevOps && git fetch -q && git checkout -q -f ${env.GIT_COMMIT} && cd ansible && ansible-playbook -i inventory.ini deploy.yml --limit test -e versie=${env.BUILD_NUMBER}\""
            }
        }
        stage('Goedkeuring') {
            when { not { changelog '.*\\[standaard\\].*' } }
            steps {
                timeout(time: 30, unit: 'MINUTES') {
                    input message: "Versie ${env.BUILD_NUMBER} naar productie?", ok: 'Goedkeuren'
                }
            }
        }
        stage('Uitrol naar productie') {
            steps {
                bat "${env.APP01} \"cd ~/EasyDevOps && git fetch -q && git checkout -q -f ${env.GIT_COMMIT} && cd ansible && ansible-playbook -i inventory.ini deploy.yml --limit productie -e versie=${env.BUILD_NUMBER}\""
            }
        }
    }
    post {
        success { echo 'Pipeline geslaagd' }
        failure { echo 'Pipeline mislukt' }
    }
}
